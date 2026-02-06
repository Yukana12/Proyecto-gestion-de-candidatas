using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapadeEntidades
{
    public class AlbumPersonalCDTA
    {
        public int AlbumID { get; set; }
        public int CandidataID { get; set; }
        public string Titulo { get; set; } = "";
        public string NombreCompleto { get; set; } = "";
        public string RutaPortada { get; set; } = "";
    }
}
