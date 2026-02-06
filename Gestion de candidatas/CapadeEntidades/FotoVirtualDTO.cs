using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapadeEntidades
{
    public class FotoVirtualDTO
    {
        public int DignidadID;
        public int CandidataID { get; set; }
        public string NombreCompleto { get; set; }
        public string RutadeArchivo { get; set; }
        public DateTime FechadeSubida { get; set; } = DateTime.Now;
    }
}
