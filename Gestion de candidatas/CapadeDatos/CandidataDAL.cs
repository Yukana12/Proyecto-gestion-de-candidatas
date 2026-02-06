using CapadeEntidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using static CapadeEntidades.DignidadCandidata;

namespace CapadeDatos
{
    public class CandidataDAL
    {
        private ConexionDB conexion = new ConexionDB();

        /// <summary>
        /// insertar una nueva candidata que se incribe al certamen, esta puede ser reina o miss fotogenia
        /// Incluye el datos personales muy importantes
        /// </summary>
        /// <param name="candidata">Objeto candidata con datos completos.</param>
        /// <returns>
        /// ID generado al agregar una nueva candidata
        /// </returns>
        public int AgregarCandidataDAL(Candidata candidata)
        {
            using (SqlConnection conectar = conexion.AbrirConexion())
            {
                // en la base de dato esta con el nombre cedula en la tabla
                string query = "INSERT INTO candidata (nombres, apellidos, promedio, carrera, semestre_actual, pasatiempos, aspiraciones, habilidades, dignidad ) " +
                "OUTPUT INSERTED.id_candidata " +
                "VALUES (@nombres, @apellidos, @promedio, @carrera, @semestre_actual, @pasatiempos, @aspiraciones, @habilidades, @dignidad ) ";

                SqlCommand comando = new SqlCommand(query, conectar);
                comando.Parameters.Add("@nombres", SqlDbType.VarChar, 100).Value = candidata.Nombres;
                comando.Parameters.Add("@apellidos", SqlDbType.VarChar, 100).Value = candidata.Apellidos;
                comando.Parameters.Add("@promedio", SqlDbType.Decimal).Value = candidata.Promedio;
                comando.Parameters["@promedio"].Precision = 4;
                comando.Parameters["@promedio"].Scale = 2;
                comando.Parameters.Add("@carrera", SqlDbType.VarChar, 100).Value = candidata.Carrera;
                comando.Parameters.Add("@semestre_actual", SqlDbType.VarChar, 100).Value = candidata.SemestreActual;
                comando.Parameters.Add("@pasatiempos", SqlDbType.VarChar, 500).Value = candidata.Pasatiempos;
                comando.Parameters.Add("@aspiraciones", SqlDbType.VarChar, 500).Value = candidata.Aspiraciones;
                comando.Parameters.Add("@habilidades", SqlDbType.VarChar, 500).Value = candidata.Habilidades;
                comando.Parameters.Add("@dignidad", SqlDbType.Int).Value = (int)candidata.Dignidad;

                return Convert.ToInt32(comando.ExecuteScalar());
            }
        }

        /// <summary>
        /// modificar ua candidata si se ingreso un dato mal o se quiere cambiar algo como el semestre actual
        /// </summary>
        /// <param name="nombres">string de nombres para modificar.</param>
        /// <param name="apellidos">string de apellidos para modificar.</param>
        /// <param name="semestreActual">string de apellidos para modificar su semestre.</param>
        ///  <param name="candidataID"> referencia a la candidata que se le quiere modificar alguna información</param>
        /// <returns>
        /// devuelve 1 si se modifico una fila, 0 si no se modifico o no existe
        /// </returns>
        public int ActualizarCandidataDAL(Candidata candidata)
        {
            using (SqlConnection conectar = conexion.AbrirConexion())
            {
                string query = @"UPDATE candidata SET nombres = @nombres, apellidos = @apellidos, promedio = @promedio, 
                    carrera = @carrera, semestre_actual = @semestre_actual, pasatiempos = @pasatiempos, 
                    aspiraciones = @aspiraciones, habilidades = @habilidades, dignidad = @dignidad 
                    WHERE id_candidata = @id_candidata; ";

                SqlCommand comando = new SqlCommand(query, conectar);
                comando.Parameters.Add("@id_candidata", SqlDbType.Int).Value = candidata.CandidataID;
                comando.Parameters.Add("@nombres", SqlDbType.VarChar, 100).Value = candidata.Nombres ?? "";
                comando.Parameters.Add("@apellidos", SqlDbType.VarChar, 100).Value = candidata.Apellidos ?? "";
                comando.Parameters.Add("@habilidades", SqlDbType.VarChar, 255).Value = candidata.Habilidades ?? "";
                comando.Parameters.Add("@pasatiempos", SqlDbType.VarChar, 255).Value = candidata.Pasatiempos ?? "";
                comando.Parameters.Add("@aspiraciones", SqlDbType.VarChar, 255).Value = candidata.Aspiraciones ?? "";
                comando.Parameters.Add("@promedio", SqlDbType.Decimal).Value = candidata.Promedio;
                comando.Parameters.Add("@carrera", SqlDbType.VarChar, 100).Value = candidata.Carrera ?? "";
                comando.Parameters.Add("@semestre_actual", SqlDbType.VarChar, 50).Value = candidata.SemestreActual ?? "";
                comando.Parameters.Add("@dignidad", SqlDbType.Int).Value = (int)candidata.Dignidad;
                return comando.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// eliminar a una candidata que por algun motivo se retiro
        /// </summary>
        ///  <param name="candidataID"> referencia a la candidata que se le quiere eliminar</param>
        /// <returns>
        /// devuelve 1 si se modifico una fila, 0 si no se modifico o no existe
        /// </returns>
        public int EliminarCandidataDAL(int candidataID)
        {
            using (SqlConnection conectar = conexion.AbrirConexion())
            {
                string query = "DELETE FROM candidata WHERE id_candidata = @id_candidata";
                SqlCommand comando = new SqlCommand(query, conectar);
                comando.Parameters.Add("@id_candidata", SqlDbType.Int).Value = candidataID;
                return comando.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// obtener una candidata en especifico para luego usarla en algunas opcioenes como modificar
        /// </summary>
        ///  <param name="candidataID"> referencia a la candidata que quiere obtener</param>
        /// <returns>
        /// devuelve 1 candidata
        /// </returns>
        public Candidata ObtenerCandidata (int candidataID)
        {
            using (SqlConnection conectar = conexion.AbrirConexion())
            {
                string query = "SELECT id_candidata, nombres, apellidos, promedio, carrera, semestre_actual, pasatiempos, aspiraciones, habilidades, dignidad " +
                    "FROM candidata WHERE id_candidata = @id_candidata";
                SqlCommand comando = new SqlCommand(query, conectar);
                comando.Parameters.Add("@id_candidata", SqlDbType.Int).Value = candidataID;

                SqlDataReader reader = comando.ExecuteReader();
                if (!reader.Read())
                    return null;

                return new Candidata()
                {
                    CandidataID = reader.GetInt32(0),
                    Nombres = reader.GetString(1),
                    Apellidos = reader.GetString(2),
                    Promedio = reader.GetDecimal(3),
                    Carrera = reader.GetString(4), 
                    SemestreActual = reader.GetString(5),
                    Pasatiempos = reader.GetString(6),
                    Aspiraciones = reader.GetString(7),
                    Habilidades = reader.GetString(8),
                    Dignidad = (Dignidad)reader.GetInt32(9)
                };
            
            }
        }


        /// <summary>
        /// eliminar a una candidata que por algun motivo se retiro, no recibe parametros
        /// </summary>
        ///devuelve una lista de candidatas
        /// </returns>
        public List<Candidata> ObtenerListaCandidatas()
        {
            List<Candidata> candidatas = new List<Candidata>();

            using (SqlConnection conectar = conexion.AbrirConexion())
            {
                string query = "SELECT id_candidata, nombres, apellidos, promedio, carrera, " +
                    "semestre_actual, pasatiempos, aspiraciones, habilidades, dignidad FROM candidata"; 
  
                SqlCommand comando = new SqlCommand(query, conectar);

                SqlDataReader reader = comando.ExecuteReader();

                while (reader.Read())
                {
                    candidatas.Add(new Candidata()
                    {
                        CandidataID = reader.GetInt32(0),
                        Nombres = reader.GetString(1),
                        Apellidos = reader.GetString(2),
                        Promedio = reader.GetDecimal(3),
                        Carrera = reader.GetString(4),
                        SemestreActual = reader.GetString(5),
                        Pasatiempos = reader.GetString(6),
                        Aspiraciones = reader.GetString(7),
                        Habilidades = reader.GetString(8),
                        Dignidad = (Dignidad)reader.GetInt32(9)
                    });
                }
                return candidatas;
            }
        }
        /// <summary>
        /// obtiene una lista de fotos de candidatas con sus fotos personales
        /// </summary>
        /// <returns></returns>
        public List<ListadoCandidatas> ObtenerListadoCandidatasConFotoDAL()
        {
            List<ListadoCandidatas> lista = new List<ListadoCandidatas>();

            using (SqlConnection conectar = conexion.AbrirConexion())
            {
                string query = @"
                SELECT 
                    c.id_candidata,
                    c.nombres,
                    c.apellidos,
                    c.carrera,
                    c.semestre_actual,
                    f.ruta_archivo
                FROM candidata c
                OUTER APPLY (
                    SELECT TOP 1 fo.ruta_archivo
                    FROM album a
                    INNER JOIN foto fo ON fo.id_album = a.id_album
                    WHERE a.id_candidata = c.id_candidata
                    ORDER BY fo.fecha_de_subida ASC, fo.id_foto ASC
                ) f
                ORDER BY c.id_candidata DESC;";

                SqlCommand comando = new SqlCommand(query, conectar);

                using (SqlDataReader reader = comando.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var datos = new ListadoCandidatas
                        {
                            CandidataID = reader.GetInt32(0),
                            NombreCompleto = (reader.IsDBNull(1) ? "" : reader.GetString(1)) + " " + (reader.IsDBNull(2) ? "" : reader.GetString(2)),
                            Carrera = reader.IsDBNull(3) ? "" : reader.GetString(3),
                            SemestreActual = reader.IsDBNull(4) ? "" : reader.GetString(4),
                            RutaFoto = reader.IsDBNull(5) ? "" : reader.GetString(5)
                        };
                        datos.NombreCompleto = datos.NombreCompleto.Trim();
                        lista.Add(datos);
                    }
                }
            }

            return lista;
        }
        /// <summary>
        /// devuele a las ultimas 5 candidatas registradas con su fotos
        /// </summary>
        /// <param name="cantidad"></param>
        /// <returns></returns>
        public List<ListadoCandidatas> ObtenerUltimasCandidatasConFotoDAL(int cantidad)
        {
            List<ListadoCandidatas> lista = new List<ListadoCandidatas>();
            using (SqlConnection conectar = conexion.AbrirConexion())
            {
                string query = @"
                SELECT TOP (@cantidad)
                    c.id_candidata,
                    c.nombres,
                    c.apellidos,
                    c.carrera,
                    c.semestre_actual,
                    f.ruta_archivo
                FROM candidata c
                OUTER APPLY (
                    SELECT TOP 1 fo.ruta_archivo
                    FROM album a
                    INNER JOIN foto fo ON fo.id_album = a.id_album
                    WHERE a.id_candidata = c.id_candidata
                    ORDER BY fo.fecha_de_subida ASC, fo.id_foto ASC
                ) f
                ORDER BY c.id_candidata DESC;";
                SqlCommand comando = new SqlCommand(query, conectar);
                comando.Parameters.Add("@cantidad", SqlDbType.Int).Value = cantidad;
                using (SqlDataReader reader = comando.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var datos = new ListadoCandidatas
                        {
                            CandidataID = reader.GetInt32(0),
                            NombreCompleto = (reader.IsDBNull(1) ? "" : reader.GetString(1)) + " " + (reader.IsDBNull(2) ? "" : reader.GetString(2)),
                            Carrera = reader.IsDBNull(3) ? "" : reader.GetString(3),
                            SemestreActual = reader.IsDBNull(4) ? "" : reader.GetString(4),
                            RutaFoto = reader.IsDBNull(5) ? "" : reader.GetString(5)
                        };
                        datos.NombreCompleto = datos.NombreCompleto.Trim();
                        lista.Add(datos);
                    }
                }
            }
            return lista;
        }
        /// <summary>
        /// devuelve las candidatas para asignarle un voto por dignidad, ya sea fotogenia o reina
        /// </summary>
        /// <param name="dignidadID"></param>
        /// <returns></returns>
        public List<CandidataItemEst> ObtenerCandidatasParaVotarPorDignidadDAL(int dignidadID)
        {
            var lista = new List<CandidataItemEst>();

            using (SqlConnection conn = conexion.AbrirConexion())
            {
                string query = @"
                SELECT
                    c.id_candidata,
                    c.nombres,
                    c.apellidos,
                    ISNULL(fotoPrimera.ruta_archivo, '') AS ruta_archivo
                FROM candidata c
                OUTER APPLY (
                    SELECT TOP 1 f.ruta_archivo
                    FROM album a
                    INNER JOIN foto f ON f.id_album = a.id_album
                    WHERE a.id_candidata = c.id_candidata
                    ORDER BY f.fecha_de_Subida ASC, f.id_foto ASC
                ) fotoPrimera
                WHERE c.dignidad = @dignidadID
                ORDER BY c.nombres, c.apellidos;";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.Add("@dignidadID", SqlDbType.Int).Value = dignidadID;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new CandidataItemEst
                            {
                                CandidataID = Convert.ToInt32(reader["id_candidata"]),
                                Nombre = reader["nombres"]?.ToString() ?? "",
                                Apellido = reader["apellidos"]?.ToString() ?? "",
                                RutaFotoPrincipal = reader["ruta_archivo"]?.ToString() ?? ""
                            });
                        }
                    }
                }
            }

            return lista;
        }
        /// <summary>
        /// devuele el total de candidatas que hay registradas dentro del sistema.
        /// </summary>
        /// <returns></returns>
        public int ContarCandidatasDAL()
        {
            using (SqlConnection conectar = conexion.AbrirConexion())
            {
                string query = "SELECT COUNT(*) FROM candidata";
                SqlCommand comando = new SqlCommand(query, conectar);
                return Convert.ToInt32(comando.ExecuteScalar());
            }
        }
    }
}

