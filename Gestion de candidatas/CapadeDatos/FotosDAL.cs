using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapadeEntidades; 

namespace CapadeDatos
{
    public class FotosDAL
    {
        private ConexionDB conexion = new ConexionDB();

        /// <summary>
        /// Inserta una nueva foto dentro de un album.
        /// Incluye ruta de archivo, la fecha de subida de la foto y el id del album al que se asigno
        /// </summary>
        /// <param name="foto">Objeto foto con datos completos.</param>
        /// <returns>
        /// ID generado al insertar foto
        /// </returns>
        public int InsertarFoto(Foto foto)
        {
            using ( SqlConnection conectar = conexion.AbrirConexion())
            {
                string query = "INSERT INTO foto (ruta_archivo, descripcion, fecha_de_subida, id_album) " +
                "OUTPUT INSERTED.id_foto VALUES (@ruta_archivo, @descripcion, @fecha_de_subida, @id_album)";
                SqlCommand comando = new SqlCommand(query, conectar);
                comando.Parameters.Add("@ruta_archivo", SqlDbType.VarChar).Value = foto.RutadeArchivo;
                comando.Parameters.Add("@descripcion", SqlDbType.VarChar).Value = DBNull.Value;
                comando.Parameters.Add("@fecha_de_subida",SqlDbType.DateTime).Value = foto.FechadeSubida;
                comando.Parameters.Add("@id_album", SqlDbType.Int).Value = foto.AlbumID;

                return Convert.ToInt32(comando.ExecuteScalar());    
            }
            
        }
        /// <summary>
        /// Devuelve la ruta de la foto principal de las candidatas
        /// </summary>
        /// <param name="candidataID"></param>
        /// <param name="nuevaRuta"></param>
        /// <returns></returns>
        public int ActualizarRutaFotoPrincipalPorCandidataDAL(int candidataID, string nuevaRuta)
        {
            using (SqlConnection conectar = conexion.AbrirConexion())
            {
                string query = @"
                        UPDATE TOP(1) foto
                        SET ruta_archivo = @ruta_archivo, fecha_de_Subida = GETDATE()
                        WHERE id_foto = (
                            SELECT TOP 1 f.id_foto
                            FROM foto f
                            INNER JOIN album a ON a.id_album = f.id_album
                            WHERE a.id_candidata = @id_candidata
                            ORDER BY f.fecha_de_Subida ASC
                        );";
                using (SqlCommand comando = new SqlCommand(query, conectar))
                {
                    comando.Parameters.Add("@ruta_archivo", SqlDbType.VarChar, 400).Value = nuevaRuta ?? "";
                    comando.Parameters.Add("@id_candidata", SqlDbType.Int).Value = candidataID;
                    return comando.ExecuteNonQuery();
                }
            }
        }


        /// <summary>
        /// elimina una foto del registro de la base de datos.
        /// </summary>
        /// <param name="fotoID">id de la foto que se va a eliminar.</param>
        /// <returns>
        /// devuelve 1 si se elimino una fila, 0 si no elimino.
        /// </returns>
        public int EliminarFoto(int fotoID)
        {
            using (SqlConnection conectar = conexion.AbrirConexion())
            {
                string query = "DELETE FROM foto WHERE id_foto = @id_foto";
                SqlCommand comando = new SqlCommand(query, conectar);
                comando.Parameters.Add("@id_foto", SqlDbType.Int ).Value = fotoID; 
                return comando.ExecuteNonQuery();
            }        
        }
        /// <summary>
        /// Elimina fotos por candidatas
        /// </summary>
        /// <param name="candidataID"></param>
        /// <returns></returns>
        public int EliminarFotosPorCandidataDAL(int candidataID)
        {
            using (SqlConnection conectar = conexion.AbrirConexion())
            {
                string query = @"
                DELETE f
                FROM foto f
                INNER JOIN album a ON a.id_album = f.id_album
                WHERE a.id_candidata = @id_candidata; ";

                SqlCommand comando = new SqlCommand(query, conectar);
                comando.Parameters.Add("@id_candidata", SqlDbType.Int).Value = candidataID;

                return comando.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Obtiene todas las fotos de un álbum específico.
        /// </summary>
        /// <param name="idAlbum">ID del álbum.</param>
        /// <returns>
        /// Lista de fotos registradas en ese álbum.
        /// Cada foto contiene ID, ruta, descripción y fecha.
        /// </returns>
        public List<Foto> ObtenerListaDeFotosPorAlbum(int idAlbum)
        {
            List<Foto> fotos = new List<Foto>();

            using (SqlConnection conectar = conexion.AbrirConexion())
            {
                string query = @"SELECT id_foto, ruta_archivo, descripcion, fecha_de_subida, id_album
                         FROM foto
                         WHERE id_album = @album";

                SqlCommand cmd = new SqlCommand(query, conectar);
                cmd.Parameters.Add("@album", SqlDbType.Int).Value = idAlbum;

                SqlDataReader r = cmd.ExecuteReader();

                while (r.Read())
                {
                    fotos.Add(new Foto()
                    {
                        FotoID = r.GetInt32(0),
                        RutadeArchivo = r.GetString(1),
                        Descripcion = r.IsDBNull(2) ? "" : r.GetString(2),
                        FechadeSubida = r.GetDateTime(3),
                        AlbumID = r.GetInt32(4)
                    });
                }
            }
            return fotos;
        }

        /// <summary>
        /// Obtiene una foto por su ID.
        /// </summary>
        /// <param name="fotoID">ID de la foto buscada.</param>
        /// <returns>
        /// Objeto Foto con información encontrada.
        /// Null si el ID no existe.
        /// </returns>
        public Foto ObtenerFoto(int fotoID)
        {
            using (SqlConnection conectar = conexion.AbrirConexion())
            {
                string query = "SELECT id_foto , ruta_archivo, descripcion, fecha_de_Subida, id_album " +
                    "FROM foto " +
                "WHERE id_foto = @id_foto";
                SqlCommand comando = new SqlCommand(query, conectar);
                comando.Parameters.Add("@id_foto", SqlDbType.Int).Value = fotoID;

                using (SqlDataReader reader = comando.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return null;
                    }

                    return new Foto()
                    {
                        FotoID = reader.GetInt32(0),
                        RutadeArchivo = reader.GetString(1),
                        Descripcion = reader.IsDBNull(2) ? "" : reader.GetString(2),
                        FechadeSubida = reader.GetDateTime(3),
                        AlbumID = reader.GetInt32(4)
                    };
                }
            }
        }
        /// <summary>
        /// devuelve la ultima foto por dignidad ya sea fotogenia o reina, sirve para dividir el album general
        /// </summary>
        /// <param name="dignidad"></param>
        /// <returns></returns>
        public List<FotoVirtualDTO> ObtenerUltimaFotoPorDignidadDAL(int dignidad)
        {
            List<FotoVirtualDTO> lista = new List<FotoVirtualDTO>();

            string query = @"
            WITH x AS (
                SELECT
                    c.id_candidata,
                    c.nombres,
                    c.apellidos,
                    f.ruta_archivo,
                    f.fecha_de_Subida,
                    ROW_NUMBER() OVER(
                        PARTITION BY c.id_candidata
                        ORDER BY f.fecha_de_Subida ASC, f.id_foto ASC
                    ) AS rn
                FROM foto f
                INNER JOIN album a ON a.id_album = f.id_album
                INNER JOIN candidata c ON c.id_candidata = a.id_candidata
                WHERE c.dignidad = @dignidad
            )
            SELECT
                id_candidata,
                nombres,
                apellidos,
                ruta_archivo,
                fecha_de_Subida
            FROM x
            WHERE rn = 1
            ORDER BY fecha_de_Subida DESC;";

            using (SqlConnection conectar = conexion.AbrirConexion())
            {
                using (SqlCommand comando = new SqlCommand(query, conectar))
                {
                    comando.CommandType = CommandType.Text;
                    comando.Parameters.Add("@dignidad", SqlDbType.Int).Value = dignidad;

                    using (SqlDataReader reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            FotoVirtualDTO dto = new FotoVirtualDTO();
                            dto.CandidataID = reader.GetInt32(0);
                            string nombres = reader.IsDBNull(1) ? "" : reader.GetString(1);
                            string apellidos = reader.IsDBNull(2) ? "" : reader.GetString(2);
                            dto.NombreCompleto = (nombres + " " + apellidos).Trim();

                            dto.RutadeArchivo = reader.IsDBNull(3) ? "" : reader.GetString(3);
                            dto.FechadeSubida = reader.GetDateTime(4);

                            lista.Add(dto);
                        }
                    }
                }
            }

            return lista;
        }
        /// <summary>
        /// obtiene la ultima foto que la candidata subio dentro del sistema, sirve para la portada del album
        /// </summary>
        /// <param name="dignidad"></param>
        /// <returns></returns>
        public string ObtenerUltimaFotoGlobalPorDignidadDAL(int dignidad)
        {
            string ruta = "";

            string query = @"
            SELECT TOP 1 f.ruta_archivo
            FROM foto f
            INNER JOIN album a ON a.id_album = f.id_album
            INNER JOIN candidata c ON c.id_candidata = a.id_candidata
            WHERE c.dignidad = @dignidad
            ORDER BY f.fecha_de_Subida DESC, f.id_foto DESC;";

            using (SqlConnection conectar = conexion.AbrirConexion())
            {
                using (SqlCommand comando = new SqlCommand(query, conectar))
                {
                    comando.CommandType = CommandType.Text;
                    comando.Parameters.Add("@dignidad", SqlDbType.Int).Value = dignidad;

                    object resultado = comando.ExecuteScalar();
                    if (resultado != null && resultado != DBNull.Value)
                        ruta = resultado.ToString();
                }
            }

            return ruta;
        }
        /// <summary>
        /// obtiene la primera foto por dignidad, sirve para almacenar las fotos en el album general
        /// </summary>
        /// <param name="dignidadID"></param>
        /// <returns></returns>
        public List<FotoVirtualDTO> ObtenerPrimeraFotoPorDignidadDAL(int dignidadID)
        {
            List<FotoVirtualDTO> lista = new List<FotoVirtualDTO>();

            try
            {
                using (SqlConnection conn = conexion.AbrirConexion())
                {
                    string query = @"
            SELECT 
                c.id_candidata, 
                CONCAT(p.nombres, ' ', p.apellidos) AS nombreCompleto,
                f.ruta_archivo AS RutadeArchivo,
                c.dignidad AS DignidadID
            FROM candidata c
            INNER JOIN persona p ON c.id_persona = p.id_persona
            INNER JOIN album a ON a.id_candidata = c.id_candidata
            INNER JOIN foto f ON f.id_album = a.id_album
            WHERE c.dignidad = @dignidadID
            AND f.id_foto = (
                SELECT TOP 1 f2.id_foto
                FROM album a2
                INNER JOIN foto f2 ON f2.id_album = a2.id_album
                WHERE a2.id_candidata = c.id_candidata
                ORDER BY f2.fecha_de_subida ASC, f2.id_foto ASC
            )
            ORDER BY nombreCompleto ASC;";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.Add("@dignidadID", SqlDbType.Int).Value = dignidadID;
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new FotoVirtualDTO
                                {
                                    CandidataID = Convert.ToInt32(reader["id_candidata"]),
                                    NombreCompleto = reader["nombreCompleto"].ToString(),
                                    RutadeArchivo = reader["RutadeArchivo"].ToString(),
                                    DignidadID = Convert.ToInt32(reader["DignidadID"])
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            return lista;
        }
        /// <summary>
        /// Obtiene la primera foto dentro de un album
        /// </summary>
        /// <param name="albumID"></param>
        /// <returns></returns>
        public string ObtenerPrimeraFotoPorAlbumDAL(int albumID)
        {
            string ruta = "";

            using (SqlConnection cn = conexion.AbrirConexion())
            {
                string query = @"
                SELECT TOP 1 ruta_archivo
                FROM foto
                WHERE id_album = @id_album
                ORDER BY fecha_de_Subida ASC, id_foto ASC;";

                using (SqlCommand cmd = new SqlCommand(query, cn))
                {
                    cmd.Parameters.Add("@id_album", SqlDbType.Int).Value = albumID;

                    object res = cmd.ExecuteScalar();
                    if (res != null && res != DBNull.Value)
                        ruta = res.ToString();
                }
            }

            return ruta;
        }
        /// <summary>
        /// obtiene la ruta de la foto principal con la que se registro la candidata
        /// </summary>
        /// <param name="candidataID"></param>
        /// <returns></returns>
        public string ObtenerRutaFotoPrincipalPorCandidataDAL(int candidataID)
        {
            string ruta = "";

            using (SqlConnection conn = conexion.AbrirConexion())
            {
                string query = @"
                SELECT TOP 1 f.ruta_archivo
                FROM foto f
                INNER JOIN album a ON a.id_album = f.id_album
                WHERE a.id_candidata = @id_candidata
                ORDER BY f.fecha_de_Subida ASC, f.id_foto ASC;";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.Add("@id_candidata", SqlDbType.Int).Value = candidataID;

                    object r = cmd.ExecuteScalar();
                    if (r != null && r != DBNull.Value)
                        ruta = r.ToString();
                }
            }

            return ruta;
        }
        /// <summary>
        /// devuele las fotos por album 
        /// </summary>
        /// <param name="albumID"></param>
        /// <returns></returns>
        public List<Foto> ObtenerFotosPorAlbumDAL(int albumID)
        {
            List<Foto> lista = new List<Foto>();

            using (SqlConnection cn = conexion.AbrirConexion())
            {
                string query = @"
                    SELECT id_foto, ruta_archivo, descripcion, fecha_de_Subida, id_album
                    FROM foto
                    WHERE id_album = @id_album
                    ORDER BY fecha_de_Subida DESC, id_foto DESC;
                ";

                using (SqlCommand cmd = new SqlCommand(query, cn))
                {
                    cmd.Parameters.AddWithValue("@id_album", albumID);

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Foto
                            {
                                FotoID = Convert.ToInt32(dr["id_foto"]),
                                RutadeArchivo = dr["ruta_archivo"].ToString(),
                                Descripcion = dr["descripcion"] == DBNull.Value ? "" : dr["descripcion"].ToString(),
                                FechadeSubida = Convert.ToDateTime(dr["fecha_de_Subida"]),
                                AlbumID = Convert.ToInt32(dr["id_album"])
                            });
                        }
                    }
                }
            }

            return lista;
        }
        /// <summary>
        /// obtiene todas las rutas de las fotos por candidata
        /// </summary>
        /// <param name="candidataID"></param>
        /// <returns></returns>
        public List<string> ObtenerRutasFotosPorCandidataDAL (int candidataID)
        {
            List<string> rutas = new List<string>();
            
            using (SqlConnection conectar = conexion.AbrirConexion())
            {
                string query = @"SELECT f.ruta_archivo
                                FROM foto f
                                INNER JOIN album a ON f.id_album = a.id_album
                                WHERE a.id_candidata = @id_candidata";
                SqlCommand comando = new SqlCommand(query, conectar);
                comando.Parameters.Add("@id_candidata", SqlDbType.Int).Value = candidataID;

                using (SqlDataReader reader = comando.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string ruta = reader["ruta_archivo"]?.ToString();
                        if (!string.IsNullOrWhiteSpace(ruta))
                        {
                            rutas.Add(ruta);
                        }
                    }
                }
            }
            return rutas; 
        }
        /// <summary>
        /// Obtiene las ultimas 10 rutas de fotos subidas 
        /// </summary>
        /// <param name="cantidad"></param>
        /// <returns></returns>
        public List<string> ObtenerUltimasRutasFotosDAL(int cantidad)
        {
            List<string> rutas = new List<string>();

            using (SqlConnection conectar = conexion.AbrirConexion())
            {
                string query = $@"
            SELECT TOP ({cantidad}) ruta_archivo
            FROM foto
            ORDER BY fecha_de_subida DESC, id_foto DESC;";

                SqlCommand comando = new SqlCommand(query, conectar);

                using (SqlDataReader reader = comando.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string ruta = reader.IsDBNull(0) ? "" : reader.GetString(0);
                        if (!string.IsNullOrWhiteSpace(ruta)) rutas.Add(ruta);
                    }
                }
            }

            return rutas;
        }
        /// <summary>
        /// cuenta cuantas fotos hay subidas en el sistema en general
        /// </summary>
        /// <returns></returns>
        public int ContarFotosDAL()
        {
            using (SqlConnection conectar = conexion.AbrirConexion())
            {
                string query = "SELECT COUNT(*) FROM foto;";
                SqlCommand comando = new SqlCommand(query, conectar);
                return Convert.ToInt32(comando.ExecuteScalar());
            }
        }

    }
}
