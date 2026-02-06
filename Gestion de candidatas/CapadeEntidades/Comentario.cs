using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapadeEntidades
{ 
    /// <summary>
    /// REPRESENTA UN COMENTARIO EMITIDO POR UN ESTUDIANTE HACIA UNA FOTO DE UNA CANDIDATA
    /// </summary>
    public class Comentario
    {
        /// <summary>
        /// OBJETO FOTO QUE MUESTRA UNA RELACION ENTRE UNA FOTO Y UN COMENTARIO
        /// </summary>
        public Foto Foto {get; set;}    

        /// <summary>
        /// REFERENCIA QUE MUESTRA UNA RELACION ENTRE UN ESTUDIANTE QUE REALIZA UN COMENTARIO
        /// </summary>
        public Estudiante Estudiante {get; set;} 

        /// <summary>
        /// REPRESENTA EL IDENTIFICAR DEL COMENTARIO (PK) EN LA BASE DE DATOS
        /// </summary>
        public int ComentarioID {  get; set; }

        /// <summary>
        /// REPRESENTA EL CONTENIDO O EL COMENTARIO QUE EMITE EL ESTUDIANTE 
        /// </summary>
        public string Contenido { get; set; }   

        /// <summary>
        /// REPRESENTA LA FECHA EN LA SE EMITIO EL COMENTARIO
        /// </summary>
        public DateTime FechadeComentario { get; set; } = DateTime.Now; 

        /// <summary>
        /// REFERENCIA A LA FOTO DONDE SE GUARDA EL COMENTARIO, MUCHOS COMENTARIOS POR FOTO
        /// </summary>
        public int FotoID { get; set; } 

        /// <summary>
        /// REFERENCIA DEL ESTUDIANTE QUE REALIZA UN COMENTARIO A UNA FOTO
        /// </summary>
        public string CedulaAutorComentario { get; set; }

        public string NombreAutor { get; set; }

    }
}
