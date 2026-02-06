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
    public class AlbumDAL
    {
        private readonly ConexionDB conexion = new ConexionDB();

        /// <summary>
        /// insertar una nuevo album para contener fotos de candidatas
        /// Incluye el id de la candidata que se relaciona con el album y un nombre
        /// </summary>
        /// <param name="album">Objeto album con datos completos.</param>
        /// <returns>
        /// ID generado al insertar un nuevo album
        /// </returns>
        public int CrearAlbumDAL (Album album)
        {
            using (SqlConnection conectar = conexion.AbrirConexion()) 
            {
                string query = "INSERT INTO album (nombre_album, fecha_de_creacion, id_candidata) " +
                "OUTPUT INSERTED.id_album VALUES (@nombre_album, @fecha_de_creacion, @id_candidata)";
                SqlCommand comando = new SqlCommand(query, conectar);
                comando.Parameters.Add("@nombre_album", SqlDbType.VarChar, 100).Value = album.Titulo;
                comando.Parameters.Add("@fecha_de_creacion", SqlDbType.DateTime).Value = album.FechaCreacion;
                comando.Parameters.Add("@id_candidata", SqlDbType.Int).Value = album.CandidataID;

               return Convert.ToInt32(comando.ExecuteScalar()); // devuelve un valor y no el numero de filas afectadas
            }
        }

        /// <summary>
        ///eliminar un album que ya no quiera tener
        /// </summary>
        /// <param name="albumID">Id del album que se va a eliminar</param>
        /// <returns>
        /// devueleve 1 si se genero un delete, 0 si no se elimino
        /// </returns>
        public int EliminarAlbumDAL(int albumID) 
        {
            using (SqlConnection conectar = conexion.AbrirConexion()) 
            {
                string query = "DELETE FROM album WHERE id_album = @id_album";
                SqlCommand comando = new SqlCommand(query, conectar);
                comando.Parameters.Add("@id_album", SqlDbType.Int).Value = albumID;
                return comando.ExecuteNonQuery();
            }
        }
        public int ElimnarAlbumPorCandidataDAL(int candidataID)
        {
            using (SqlConnection conectar = conexion.AbrirConexion())
            {
                string query = "DELETE FROM album WHERE id_candidata = @id_candidata";
                SqlCommand comando = new SqlCommand(query, conectar);
                comando.Parameters.Add("@id_candidata", SqlDbType.Int).Value = candidataID;
                return comando.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// lista de albumes que se creen, puedem haber varios albumes, no recibe parametros
        /// </summary>
        /// <returns>
        /// devueleve una lista de los albumes que existan
        /// </returns>
        public List<Album> ObtenerListadeAlbumesDAL()
        {
            List <Album> albumes = new List<Album>();

            using (SqlConnection conectar = conexion.AbrirConexion())
            {
                string query = "SELECT id_album, nombre_album, fecha_de_creacion, id_candidata FROM album"; 
                SqlCommand comando = new SqlCommand(query, conectar);

                SqlDataReader reader = comando.ExecuteReader();

                while (reader.Read()) 
                {
                    albumes.Add(new Album()
                    {
                        AlbumID = reader.GetInt32(0), 
                        Titulo = reader.GetString(1),
                        FechaCreacion = reader.GetDateTime(2),
                        CandidataID = reader.GetInt32(3),
                    });
                }
                return albumes;
            }
        }
        /// <summary>
        /// devuleve el id de un album en especifico
        /// </summary>
        /// <param name="albumID"></param>
        /// <returns></returns>
        public Album ObtenerAlbum(int albumID)
        {
            using (SqlConnection conectar = conexion.AbrirConexion())
            {
                string query = "SELECT id_album, nombre_album, fecha_de_creacion, id_candidata FROM album WHERE id_album = @id_album";
                SqlCommand comando = new SqlCommand(query, conectar);
                comando.Parameters.Add("@id_album", SqlDbType.Int).Value = albumID;
                SqlDataReader reader = comando.ExecuteReader();
                if (reader.Read())
                {
                    return new Album()
                    {
                        AlbumID = reader.GetInt32(0),
                        Titulo = reader.GetString(1),
                        FechaCreacion = reader.GetDateTime(2),
                        CandidataID = reader.GetInt32(3),
                    };
                }
                else
                {
                    return null;
                }
            }
        }
        /// <summary>
        /// obtiene un album por candidata, filtra y te devuelve su album
        /// </summary>
        /// <param name="candidataID"></param>
        /// <returns></returns>
        public List<Album> ObenerAlbumporCandidataDAL(int candidataID)
        {
            List<Album> albumes = new List<Album>();

            using (SqlConnection conectar = conexion.AbrirConexion())
            {
                string query = @"SELECT id_album, nombre_album, fecha_de_creacion, id_candidata
                FROM album WHERE id_candidata = @id_candidata";

                SqlCommand comando = new SqlCommand(query, conectar);
                comando.Parameters.Add("@id_candidata", SqlDbType.Int).Value = candidataID;

                using (SqlDataReader reader = comando.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Album album = new Album();

                        album.AlbumID = reader.GetInt32(0);
                        album.Titulo = reader.GetString(1);
                        album.FechaCreacion = reader.GetDateTime(2);
                        album.CandidataID = reader.GetInt32(3);

                        albumes.Add(album);
                    }
                }
            }

            return albumes;
        }
        /// <summary>
        /// devuele una lista de los albumes personales de las candidatas y la foto con la que se registro para el album
        /// </summary>
        /// <returns></returns>
        public List<AlbumPersonalCDTA> ObtenerAlbumesPersonalesConPortadaDAL()
        {
            List<AlbumPersonalCDTA> lista = new List<AlbumPersonalCDTA>();

            using (SqlConnection cn = conexion.AbrirConexion())
            {
                string query = @"
                    SELECT 
                        a.id_album,
                        a.nombre_album,
                        a.id_candidata,
                        (c.nombres + ' ' + c.apellidos) AS NombreCompleto,
                        x.ruta_archivo AS RutaPortada
                    FROM album a
                    INNER JOIN candidata c ON c.id_candidata = a.id_candidata
                    OUTER APPLY (
                        SELECT TOP 1 f.ruta_archivo
                        FROM foto f
                        WHERE f.id_album = a.id_album
                        ORDER BY f.fecha_de_Subida DESC, f.id_foto DESC
                    ) x
                    ORDER BY a.fecha_de_creacion DESC, a.id_album DESC;
                ";

                using (SqlCommand cmd = new SqlCommand(query, cn))
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new AlbumPersonalCDTA
                        {
                            AlbumID = Convert.ToInt32(dr["id_album"]),
                            CandidataID = Convert.ToInt32(dr["id_candidata"]),
                            Titulo = dr["nombre_album"]?.ToString() ?? "",
                            NombreCompleto = dr["NombreCompleto"]?.ToString() ?? "",
                            RutaPortada = dr["RutaPortada"] == DBNull.Value ? "" : dr["RutaPortada"].ToString()
                        });     
                    }
                }
            }

            return lista;
        }
        /// <summary>
        /// devuelve un album personal por candidata.
        /// </summary>
        /// <param name="candidataID"></param>
        /// <returns></returns>
        public Album ObtenerAlbumPersonalPorCandidataDAL(int candidataID)
        {
            Album album = null;

            using (SqlConnection cn = conexion.AbrirConexion())
            {
                string query = @"
                SELECT TOP 1 id_album, nombre_album, fecha_de_creacion, id_candidata
                FROM album
                WHERE id_candidata = @id_candidata
                ORDER BY id_album ASC;";

                using (SqlCommand cmd = new SqlCommand(query, cn))
                {
                    cmd.Parameters.Add("@id_candidata", SqlDbType.Int).Value = candidataID;

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            album = new Album
                            {
                                AlbumID = Convert.ToInt32(dr["id_album"]),
                                Titulo = dr["nombre_album"] == DBNull.Value ? "" : dr["nombre_album"].ToString(),
                                FechaCreacion = Convert.ToDateTime(dr["fecha_de_creacion"]),
                                CandidataID = Convert.ToInt32(dr["id_candidata"])
                            };
                        }
                    }
                }
            }

            return album;
        }
    }
}

