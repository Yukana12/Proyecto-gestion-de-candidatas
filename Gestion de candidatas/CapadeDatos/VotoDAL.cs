using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapadeEntidades;
using System.Data.SqlTypes;
using System.Data;
using System.Web;

namespace CapadeDatos
{

    public class VotoDAL
    {
        private ConexionDB conexion = new ConexionDB();

        ///-----------------------------------------------------------------------////
        ///               SECCION PARA LOS VOTOS                ////
        ///               

        public bool YaVotoDAL(string cedulaEstudiante, int dignidad)
        {
            using (SqlConnection conn = conexion.AbrirConexion())
            {
                string query = @"SELECT COUNT(1) FROM voto 
                                 WHERE cedula_estudiante = @cedula AND dignidad = @dignidad;";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.Add("@cedula", SqlDbType.VarChar, 10).Value = cedulaEstudiante;
                    cmd.Parameters.Add("@dignidad", SqlDbType.Int).Value = dignidad;

                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    return count > 0;
                }
            }
        }
        /// <summary>
        /// Registra voto. Devuelve true si insertó, false si ya existía.
        /// </summary>
        public bool RegistrarVotoDAL(Voto voto)
        {
            using (SqlConnection conn = conexion.AbrirConexion())
            using (SqlTransaction tx = conn.BeginTransaction())
            {
                try
                {
                    // 1) validar si ya votó esa dignidad
                    string qCheck = @"SELECT COUNT(1) FROM voto 
                                      WHERE cedula_estudiante = @cedula AND dignidad = @dignidad;";
                    using (SqlCommand cmdCheck = new SqlCommand(qCheck, conn, tx))
                    {
                        cmdCheck.Parameters.Add("@cedula", SqlDbType.VarChar, 10).Value = voto.CedulaAutorVoto;
                        cmdCheck.Parameters.Add("@dignidad", SqlDbType.Int).Value = voto.Dignidad;

                        int existe = Convert.ToInt32(cmdCheck.ExecuteScalar());
                        if (existe > 0)
                        {
                            tx.Commit();
                            return false; // ya votó
                        }
                    }

                    // 2) insertar
                    string qIns = @"INSERT INTO voto (id_candidata, cedula_estudiante, dignidad)
                                    VALUES (@idCandidata, @cedula, @dignidad);";
                    using (SqlCommand cmdIns = new SqlCommand(qIns, conn, tx))
                    {
                        cmdIns.Parameters.Add("@idCandidata", SqlDbType.Int).Value = voto.CandidataID;
                        cmdIns.Parameters.Add("@cedula", SqlDbType.VarChar, 10).Value = voto.CedulaAutorVoto;
                        cmdIns.Parameters.Add("@dignidad", SqlDbType.Int).Value = voto.Dignidad;

                        cmdIns.ExecuteNonQuery();
                    }

                    tx.Commit();
                    return true;
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }
        /// <summary>
        /// Elimina los votos asociados a las candidatas que estes registradas como reina
        /// </summary>
        /// <param name="candidataID"></param>
        /// <returns></returns>
        public int EliminarVotosReinaPorCandidataDAL(int candidataID)
        {
            // Con tabla única voto: eliminamos los votos de la dignidad Fotogenia (1) para esa candidata
            using (SqlConnection conectar = conexion.AbrirConexion())
            {
                string query = "DELETE FROM voto WHERE id_candidata = @id_candidata AND dignidad = @dignidad;";
                using (SqlCommand comando = new SqlCommand(query, conectar))
                {
                    comando.Parameters.Add("@id_candidata", SqlDbType.Int).Value = candidataID;
                    comando.Parameters.Add("@dignidad", SqlDbType.Int).Value = 1; // Fotogenia
                    return comando.ExecuteNonQuery();
                }
            }
        }
        /// <summary>
        /// Elimina los votos a las candidatas que estan registradas como fotogenia
        /// </summary>
        /// <param name="candidataID"></param>
        /// <returns></returns>
        public int EliminarVotosFotogeniaPorCandidataDAL(int candidataID)
        {
            // Con tabla única voto: eliminamos los votos de la dignidad Fotogenia (2) para esa candidata
            using (SqlConnection conectar = conexion.AbrirConexion())
            {
                string query = "DELETE FROM voto WHERE id_candidata = @id_candidata AND dignidad = @dignidad;";
                using (SqlCommand comando = new SqlCommand(query, conectar))
                {
                    comando.Parameters.Add("@id_candidata", SqlDbType.Int).Value = candidataID;
                    comando.Parameters.Add("@dignidad", SqlDbType.Int).Value = 2; // Fotogenia
                    return comando.ExecuteNonQuery();
                }
            }
        }
        /// <summary>
        /// Cuenta los votos totales registrados dentro del sistema
        /// </summary>
        /// <returns></returns>
        public int ContarVotosTotalesDAL()
        {
            // Con tabla única voto: contamos todos los votos (Reina + Fotogenia)
            using (SqlConnection conectar = conexion.AbrirConexion())
            {
                string query = "SELECT COUNT(*) FROM voto;";
                using (SqlCommand comando = new SqlCommand(query, conectar))
                {
                    object result = comando.ExecuteScalar();
                    return (result == null || result == DBNull.Value) ? 0 : Convert.ToInt32(result);
                }
            }
        }
        /// <summary>
        /// obtiene los resultados de votos filtrados por dignidad, Reina y fotogenia
        /// </summary>
        /// <param name="dignidad"></param>
        /// <returns></returns>
        public List<ResultadoDignidad> ObtenerResultadosPorDignidadDAL(int dignidad)
        {
            var lista = new List<ResultadoDignidad>();

            using (SqlConnection cn = conexion.AbrirConexion())
            {
                string query = @"
                ;WITH conteo AS (
                    SELECT id_candidata, COUNT(*) AS votos
                    FROM voto
                    WHERE dignidad = @dignidad
                    GROUP BY id_candidata
                ),
                total AS (
                    SELECT SUM(votos) AS total_votos FROM conteo
                )
                SELECT
                    c.id_candidata,
                    (c.nombres + ' ' + c.apellidos) AS nombreCompleto,
                    COALESCE(ct.votos, 0) AS votos,
                    COALESCE(
                        CAST(COALESCE(ct.votos, 0) * 100.0 / NULLIF((SELECT total_votos FROM total), 0) AS DECIMAL(10,2)),
                        0
                    ) AS porcentaje,
                    ISNULL(fp.ruta_archivo, '') AS RutaFoto
                FROM candidata c
                LEFT JOIN conteo ct ON ct.id_candidata = c.id_candidata
                OUTER APPLY (
                    SELECT TOP 1 f.ruta_archivo
                    FROM album a
                    INNER JOIN foto f ON f.id_album = a.id_album
                    WHERE a.id_candidata = c.id_candidata
                    ORDER BY f.fecha_de_subida ASC, f.id_foto ASC
                ) fp
                WHERE c.dignidad = @dignidad
                ORDER BY votos DESC, nombreCompleto ASC;";

                using (SqlCommand cmd = new SqlCommand(query, cn))
                {
                    cmd.Parameters.Add("@dignidad", SqlDbType.Int).Value = dignidad;

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new ResultadoDignidad
                            {
                                CandidataID = Convert.ToInt32(dr["id_candidata"]),
                                NombreCompleto = dr["nombreCompleto"].ToString(),
                                Votos = Convert.ToInt32(dr["votos"]),
                                Porcentaje = dr["porcentaje"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["porcentaje"]),
                                RutaFoto = dr["RutaFoto"] == DBNull.Value ? "" : dr["RutaFoto"].ToString()
                            });
                        }
                    }
                }
            }

            return lista;
        }
        /// <summary>
        /// devuele a la candidata ganadora por dignidad, sera quien obtenga una mayor cantidad de votos
        /// </summary>
        /// <param name="dignidad"></param>
        /// <returns></returns>
        public ResultadoDignidad ObtenerGanadoraPorDignidadDAL(int dignidad)
        {
            ResultadoDignidad ganadora = null;

            using (SqlConnection cn = conexion.AbrirConexion())
            {
                string query = @"
                WITH conteo AS (
                    SELECT id_candidata, COUNT(*) AS votos
                    FROM voto
                    WHERE dignidad = @dignidad
                    GROUP BY id_candidata
                ),
                total AS (
                    SELECT SUM(votos) AS total_votos FROM conteo
                )
                SELECT TOP 1
                    c.id_candidata,
                    (c.nombres + ' ' + c.apellidos) AS nombreCompleto,
                    ct.votos,
                    COALESCE(
                        CAST(ct.votos * 100.0 / NULLIF((SELECT total_votos FROM total), 0) AS DECIMAL(10,2)),
                        0
                    ) AS porcentaje,
                    ISNULL(fp.ruta_archivo, '') AS RutaFoto
                FROM conteo ct
                INNER JOIN candidata c ON c.id_candidata = ct.id_candidata
                OUTER APPLY (
                    SELECT TOP 1 f.ruta_archivo
                    FROM album a
                    INNER JOIN foto f ON f.id_album = a.id_album
                    WHERE a.id_candidata = c.id_candidata
                    ORDER BY f.fecha_de_subida ASC, f.id_foto ASC
                ) fp
                ORDER BY ct.votos DESC;";
                using (SqlCommand cmd = new SqlCommand(query, cn))
                {
                    cmd.Parameters.Add("@dignidad", SqlDbType.Int).Value = dignidad;

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            ganadora = new ResultadoDignidad
                            {
                                CandidataID = Convert.ToInt32(dr["id_candidata"]),
                                NombreCompleto = dr["nombreCompleto"].ToString(),
                                Votos = Convert.ToInt32(dr["votos"]),
                                Porcentaje = dr["porcentaje"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["porcentaje"]),
                                RutaFoto = dr["RutaFoto"] == DBNull.Value ? "" : dr["RutaFoto"].ToString()
                            };
                        }
                    }
                }
            }

            return ganadora;
        }

    }
}
