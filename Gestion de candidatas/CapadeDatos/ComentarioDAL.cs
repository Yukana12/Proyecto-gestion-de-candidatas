     using CapadeEntidades;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace CapadeDatos
{
    public class ComentarioDAL
    {
        private ConexionDB conexion = new ConexionDB();

        /// <summary>
        /// Inserta una nuevo comentario hacia una foto por parte de un estudiante
        /// Incluye el contenido del comentario, la fecha en la que se emitio, el id de la foto que se comento
        /// y la cedula del estudiante que comento
        /// </summary>
        /// <param name="comentario">Objeto comentario con datos completos.</param>
        /// <returns>
        /// ID generado al insertar el comentario
        /// </returns>
        public int InsertarComenatarioDAL(Comentario comentario)
        {
            using (SqlConnection conectar = conexion.AbrirConexion())
            {
                string query = "INSERT INTO comentario (contenido, fecha_de_comentario, id_foto, cedula_estudiante) " +
                    "OUTPUT INSERTED.id_comentario VALUES (@contenido, @fecha_de_comentario, @id_foto, @cedula_estudiante); " +

                    "SELECT SCOPE_IDENTITY();"; 


                SqlCommand comando = new SqlCommand(query, conectar);
                comando.Parameters.Add("@contenido", SqlDbType.VarChar).Value = comentario.Contenido;
                comando.Parameters.Add("@fecha_de_comentario", SqlDbType.DateTime).Value = comentario.FechadeComentario;
                comando.Parameters.Add("@id_foto", SqlDbType.Int).Value = comentario.FotoID;
                comando.Parameters.Add("@cedula_estudiante", SqlDbType.VarChar, 10).Value = comentario.CedulaAutorComentario;

                object r = comando.ExecuteScalar();
                return (r == null || r == DBNull.Value) ? 0 : Convert.ToInt32(r);      
            }
        }

        /// <summary>
        /// modifica un comentario, este metodo solo permite modificar el contenido y la fecha en la que se comento 
        /// que se rellenara automanticamente despues de comentar
        /// </summary>
        /// <param name="contenido">string del comentario nuevo que se esta agregando</param>
        /// <param name="fechadeComentario">fecha del comentario que se rellena automaticamente</param>
        /// <param name="comentarioID">id- referencia del comentario que se esta modificando</param>
        /// <returns>
        /// retorna 1 si se modifico alguna fila, 0 si no modifico una fila o no se encontro el comentario
        /// </returns>
        public int ModificarComentarioDAL (string contenido, DateTime fechadeComentario, int comentarioID)
        {
            using (SqlConnection conectar = conexion.AbrirConexion()) 
            {
                string query = "UPDATE comentario SET contenido = @contenido, fecha_de_comentario = @fecha_de_comentario " +
                    "WHERE id_comentario = @id_comentario";
                SqlCommand comando = new SqlCommand(query, conectar); 
                comando.Parameters.Add("@contenido", SqlDbType.VarChar).Value = contenido;
                comando.Parameters.Add("@fecha_de_comentario", SqlDbType.DateTime).Value = fechadeComentario;  
                comando.Parameters.Add("@id_comentario", SqlDbType.Int).Value = comentarioID;

                return comando.ExecuteNonQuery();   
            }
        }

        /// <summary>
        /// permite elminar un comentario de una foto, solo se permite al estudiante que hizo ese comentario
        /// </summary>
        /// <param name="comentarioID">id- referencia del comentario que se va a eliminar</param>
        /// <returns>
        /// devuelve 1 si se elimino una fila, 0 si no se elimino una fila o no existe
        /// </returns>
        public int EliminarComentarioDAL (int comentarioID)
        {
            using (SqlConnection conectar = conexion.AbrirConexion())
            {
                string query = "DELETE FROM comentario WHERE id_comentario = @id_comentario";
                SqlCommand comando = new SqlCommand(query, conectar); 
                comando.Parameters.Add("@id_comentario", SqlDbType.Int).Value= comentarioID; 
                return comando.ExecuteNonQuery();   
            }
        }
        /// <summary>
        /// Elimina los comentarios asociados a una foto
        /// </summary>
        /// <param name="fotoID"></param>
        /// <returns></returns>
        public int EliminarComentariosPorFotoDAL(int fotoID)
        {
            using (SqlConnection conectar = conexion.AbrirConexion())
            {
                string query = "DELETE FROM comentario WHERE id_foto = @id_foto";
                SqlCommand comando = new SqlCommand(query, conectar);
                comando.Parameters.Add("@id_foto", SqlDbType.Int).Value = fotoID;
                return comando.ExecuteNonQuery();
            }
        }
        /// <summary>
        /// elimina los comentarios asociados a una candidata pasando por foto
        /// </summary>
        /// <param name="candidataID"></param>
        /// <returns></returns>
        public int EliminarComentariosPorCandidataDAL(int candidataID)
        {
            using (SqlConnection conectar = conexion.AbrirConexion())
            {
                string query = @"DELETE c FROM comentario c
                INNER JOIN foto f ON c.id_foto = f.id_foto
                INNER JOIN album a ON  f.id_album = a.id_album
                WHERE a.id_candidata = @id_candidata"; 

                SqlCommand comando = new SqlCommand(query, conectar);
                comando.Parameters.Add("@id_candidata", SqlDbType.Int).Value = candidataID;
                return comando.ExecuteNonQuery();
            }
        }
        /// <summary>
        /// obtiene un comentario especifico que se desee buscar o encontrar
        /// </summary>
        /// <param name="comentarioID">id- referencia del comentario que se va obtener
        /// este opcion sirve mucho para la capa de negocios</param>
        /// <returns>
        /// devuelve un objeto de tipo comentario, es el comentario que se busco
        /// </returns>
        public Comentario ObtenerComentarioDAL (int comentarioID)
        {
            using (SqlConnection conectar = conexion.AbrirConexion())
            {
                string query = "SELECT id_comentario, contenido, fecha_de_comentario, id_foto, cedula_estudiante " +
                    "FROM comentario " +
                    "WHERE id_comentario = @id_comentario"; 
                SqlCommand comando = new SqlCommand(query, conectar);
                comando.Parameters.Add("@id_comentario", SqlDbType.Int).Value = comentarioID;

                using (SqlDataReader reader = comando.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return null; 
                    }

                    return new Comentario()
                    {
                        ComentarioID = reader.GetInt32(0),
                        Contenido = reader.GetString(1),
                        FechadeComentario = reader.GetDateTime(2),
                        FotoID = reader.GetInt32(3),
                        CedulaAutorComentario = reader.GetString(4)
                    }; 
                }
            }
        }


        /// <summary>
        /// obtiene un registro de todos los comentarios emitidos a una foto
        /// </summary>
        /// <param name="FotoID">id- referencia de al foto a la que se le desea listar sus comentarios</param>
        /// <returns>
        /// devuelve una lista de comentarios de una foto en especifico
        /// </returns>
        public List<Comentario> ObtenerComentariosPorFotoDAL(int FotoID)
        {
            List < Comentario > comentarios = new List<Comentario>();   
            using (SqlConnection conectar = conexion.AbrirConexion())
            {
                string query = @"SELECT 
                                c.id_comentario,
                                c.contenido,
                                c.fecha_de_comentario,
                                c.id_foto,
                                c.cedula_estudiante,
                                p.nombres + ' ' + p.apellidos AS nombre_autor
                            FROM comentario c
                            INNER JOIN persona p
                                ON p.cedula_persona = c.cedula_estudiante
                            WHERE c.id_foto = @id_foto
                            ORDER BY c.fecha_de_comentario; ";
                SqlCommand comando = new SqlCommand(query, conectar);
                comando.Parameters.Add("@id_foto", SqlDbType.Int).Value = FotoID;

                SqlDataReader reader = comando.ExecuteReader();

                while (reader.Read()) 
                {
                    comentarios.Add(new Comentario()
                    {
                        ComentarioID = Convert.ToInt32(reader["id_comentario"]),
                        Contenido = reader["contenido"].ToString(),
                        FechadeComentario = Convert.ToDateTime(reader["fecha_de_comentario"]),
                        FotoID = Convert.ToInt32(reader["id_foto"]),
                        CedulaAutorComentario = reader["cedula_estudiante"].ToString(),
                        NombreAutor = reader["nombre_autor"].ToString()
                    }); 
                }
                return comentarios;
            }
        }

    }
}
