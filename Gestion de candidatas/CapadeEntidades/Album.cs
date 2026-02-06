using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections; 

namespace CapadeEntidades
{
    /// <summary>
    /// REPRESENTA UN ALBUM QUE ALMACENA FOTOS DENTRO DEL SISTEMA
    /// CONTIENE LA INFORMACION DE LAS FOTOS
    /// </summary>
    public class Album
    {
        public override string ToString()
        {
            return Titulo;
        }
        /// <summary>
        /// REPRESENTA LA RELACION QUE HAY ENTRE UNA CANDIDATA Y EL ALBMUN QUE SE CREA
        /// </summary>
        public Candidata Candidata { get; set; }

        /// <summary>
        /// REPRESENTA UNA LISTA DE FOTOS QUE HAY DENTRO DEL ALBUM
        /// </summary>
        public List<Foto> Fotos { get; set; } = new List<Foto>() ;  // las listas van en plural

        /// <summary>
        /// IDENTIFICADOR DEL ALBUM (PK) DENTRO DE LA BASE DE DATOS
        /// </summary>
        public int AlbumID {  get; set; }

        /// <summary>
        /// REPRESENTA UN NOMBRE AL ALBUM PARA IDENTIFICARLO DE MEJOR MANERA
        /// </summary>
        public string Titulo { get; set;}

        /// <summary>
        /// REPRESENTA UNA PEQUEÑA DESCRIPCION SOBRE EL ALBUM O QUE CONTIENE
        /// </summary>

        /// <summary>
        /// REPRESTNA LA FECHA EN LA QUE SE CREO EL ALBUM
        /// </summary>
        public DateTime FechaCreacion { get; set; } = DateTime.Now; 

        /// <summary>
        /// REFERENCIA DEL ID DE LA CANDIDATA QUE SE LE ASIGNA UN ALBUM AL GUARDAR UNA FOTO
        /// </summary>
        public int CandidataID { get; set; }    

    }
}
