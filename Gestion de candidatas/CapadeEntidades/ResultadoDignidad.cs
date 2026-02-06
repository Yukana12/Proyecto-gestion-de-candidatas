using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapadeEntidades
{
   public class ResultadoDignidad
    {
        public int CandidataID { get; set; }
        public string NombreCompleto { get; set; } = "";
        public int Votos { get; set; }
        public decimal Porcentaje { get; set; }
        public string RutaFoto { get; set; } = "";
    }
}
