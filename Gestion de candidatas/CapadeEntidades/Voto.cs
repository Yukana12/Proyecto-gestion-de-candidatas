using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapadeEntidades
{
    public enum DignidadVotada
    {
        ReinaFCMF = 1,
        MissFotogenia = 2
    }
    /// <summary>
    /// REPRESENTA UN VOTO REALIZADO POR UN ESTUDIANTE
    /// </summary>
    public class Voto
    {
        /// <summary>
        /// REFERECENIA A UN ESTUDIANTE, NOS DICE QUE UN ESTUDIANTE REALIZA UN VOTO
        /// </summary>
        public Estudiante Estudiante { get; set; }

        /// <summary>
        /// REFERENCIA A UNA CANDIDTA, NOS DICE QUE UNA CANDIDATA RECIBE UN VOTO
        /// </summary>
        public Candidata Candidata {get; set; } 

        /// <summary>
        /// TIPO DE DIGNIDAD POR LA QUE SE VOTA, REINA DE LA FACULTAD Y MISS FOTOGENIA
        /// </summary>

        /// <summary>
        /// FECHA EN LA QUE EL ESTUDIANTE EMITIO UN VOTO HACIA UNA CANDIDATA  
        /// </summary>
        public DateTime FechadeVoto { get; set; } = DateTime.Now;     

        /// <summary>
        /// DIGNIDAD POR LA QUE EL ESTUDIANTE PUEDE VOTAR
        /// </summary>
        public DignidadVotada Dignidad {  get; set; }

        /// <summary>
        /// REFERENCIA AL ESTUDIANTE QUE VOTO POR UNA CANDIDATA
        /// </summary>
        public string CedulaAutorVoto { get; set; }    

        /// <summary>
        /// ALMACENA EL VOTO DE UNA CANDIDATA EMITIDO POR UN ESTUDIANTE
        /// </summary>
        public int CandidataID { get; set; }    
    }
}
