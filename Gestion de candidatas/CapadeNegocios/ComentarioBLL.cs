using CapadeEntidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapadeDatos;

namespace CapadeNegocios
{
    public class ComentarioBLL
    {
        ComentarioDAL ConexionComentarioDAL = new ComentarioDAL();
        FotosDAL conexionFotoDAL = new FotosDAL();  
        /// <summary>   
        public int AgregarComentarioBLL(Comentario comentario)
        {
            var foto = new FotosDAL();
            foto.ObtenerFoto(comentario.FotoID);
            if (foto == null)
                throw new Exception("La foto no existe, no se puede comentar.");

            if (comentario == null)
                throw new Exception("Datos de comentario no proporcionados");
            // Validar contenido del comentario
            if (string.IsNullOrEmpty(comentario.Contenido))
                throw new Exception("El contenido del comentario no puede estar vacío");
            //creamos fecha para el comentario 
            if(comentario.FechadeComentario == DateTime.MinValue) // si no tiene fecha
                comentario.FechadeComentario =DateTime.Now; // la agregamos
            //validamos que el comentario tenga una foto asociada
            // Validar FotoID
            if (comentario.FotoID <= 0)
                throw new Exception("ID de foto inválido");

            // insertamos el comentario dentro de la base de datos 
            return  ConexionComentarioDAL.InsertarComenatarioDAL(comentario);
        }
        public bool ModificarComentarioBLL (string contenido , DateTime fechadeComentario, int comentarioID)
        {
            //validamos los datos de entrada
            if(string.IsNullOrEmpty(contenido))
                throw new Exception("El contenido del comentario no puede estar vacío");
            if (fechadeComentario == DateTime.MinValue) //agregamos la fecha si no tiene    
                fechadeComentario = DateTime.Now; 
            if (comentarioID <= 0)
                throw new Exception("ID de comentario inválido");

            //verificamos que el comentario exista en la base de datos
            Comentario comentario = ConexionComentarioDAL.ObtenerComentarioDAL(comentarioID);  
            if (comentario == null)
                throw new Exception("El comentario no existe en la base de datos");
            //ahora si procedemos a modificar el comentario
            int filasAfectadas = ConexionComentarioDAL.ModificarComentarioDAL(contenido, fechadeComentario, comentarioID);
            return filasAfectadas > 0;  
        }
        public void EliminarComentarioBLL (int comentarioID)
        {
            try
            {
                //primero validamos que el ID del comentario sea valido
                if (comentarioID <= 0)
                    throw new Exception("ID de comentario inválido");

                //obtener el comentario de la base de datos
                Comentario comentario = ConexionComentarioDAL.ObtenerComentarioDAL(comentarioID);
                if (comentario == null)
                    throw new Exception("El comentario no existe o ya fue eliminado");

                //ahora si procedemos a eliminar el comentario
                int resultado = ConexionComentarioDAL.EliminarComentarioDAL(comentarioID);
                if (resultado == 0)
                    throw new Exception("no se pudo eliminar el registro del comentario"); 
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar el comentario: " + ex.Message);
            }
        }
        public Comentario ObtenerComentarioBLL (int comentarioID)
        {
            //validamos el ID del comentario    
            if (comentarioID <= 0)
                throw new Exception("ID de comentario inválido");
            //obtenemos el comentario de la base de datos
            return ConexionComentarioDAL.ObtenerComentarioDAL(comentarioID);   
        }
        public List<Comentario> ObtenerComentarioPorFotoBLL (int fotoID)
        {
            //validamos que el id de la foto sea valido
            if(fotoID <= 0)
               throw new Exception("ID de foto inválido");
            //validamos que la foto exista en la base de datos
            Foto foto = conexionFotoDAL.ObtenerFoto(fotoID);
            if(foto == null)
                throw new Exception("La foto no existe en la base de datos");

            //obtenemos la lista de comentarios asociados a la foto
            return ConexionComentarioDAL.ObtenerComentariosPorFotoDAL(fotoID);
        }

    }
}
