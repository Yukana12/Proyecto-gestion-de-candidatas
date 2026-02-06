using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapadeEntidades
{
    /// <summary>
    /// REPRESENTA UNA FOTO SUBIDA POR EL ADMINISTRADOR DE UNA CANDIDATA
    /// 
    /// </summary>
    public class Foto
    {
        /// <summary>
        /// REFERENCIA DEL ALBUM (PK) EN LA BASE DE DATOS
        /// </summary>
        public Album Album {get; set;}

        /// <summary>
        /// REPRESENTA LOS COMENTARIOS QUE REALIZAN LOS ESTUDIANTE A UNA FOTO, PUEDEN SER MUCHOS
        /// </summary>
        public List <Comentario> Comentarios {get; set; } = new List <Comentario>();

        /// <summary>
        /// REFERENCIA A LA FOTO QUE SE LE REALIZA EL COMENTARIO
        /// </summary>
        public int FotoID { get; set; } 

        /// <summary>
        /// REPRESENTA LA RUTA O DIRECCION DE LA FOTO DENTRO DE LA MEMORIA
        /// </summary>
        public string RutadeArchivo { get; set; }   

        /// <summary>
        /// PEQUEÑA DESCRICION QUE TIENE LA FOTO PARA DAR UN TIPO DE INFORMACION
        /// </summary>
        public string Descripcion { get; set; } 

        /// <summary>
        /// REPRESENTA LA FECHA CUANDO EL ADMINISTRADOR SUBE LA FOTO
        /// </summary>
        public DateTime FechadeSubida { get; set; } = DateTime.Now; 

        /// <summary>
        /// REFERENCIA AL ALBUM DONDE SE GUARDA LA FOTO
        /// </summary>
        public int AlbumID { get; set; }

        public DateTime FechaSubida { get; set; }
    }
}
