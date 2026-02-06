using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapadeEntidades
{
    public class PerfilCandidata
    {
        public int CandidataID { get; set; }
        public int AlbumID { get; set; }
        public string TituloAlbum { get; set; } = "";

        public string Nombre { get; set; } = "";
        public string Apellido { get; set; } = "";
        public string Carrera { get; set; } = "";
        public string Semestre { get; set; } = "";

        public string RutaFotoPrincipal { get; set; } = "";

        public string Aspiraciones { get; set; } = "";
        public string Habilidades { get; set; } = "";   
        public string Pasatiempos { get; set; } = "";  
    }
}
