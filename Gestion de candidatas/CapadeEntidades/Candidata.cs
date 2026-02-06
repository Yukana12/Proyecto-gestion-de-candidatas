using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static CapadeEntidades.DignidadCandidata;

namespace CapadeEntidades
{
    /// <summary>
    /// Esta clase representa a una candidata del concurso, hereda de persona.
    /// Contiene información personal y academia
    /// </summary>
    public class Candidata : Persona
    {
        /// <summary>
        /// IDENTIFICADOR UNICO DE LA CANDIDATA (PK) DENTRO DE LA DB
        /// </summary>
        public int CandidataID {  get; set; }

        /// <summary>
        /// PROMEDIO ACADEMICO GENERAL DE LA CANDIDATA
        /// </summary>
        public decimal Promedio { get; set; }

        /// <summary>
        /// CARRERA UNIVERSITARIA A LA QUE PERTENECE
        /// </summary>
        public string Carrera { get; set; }

        /// <summary>
        /// SEMESTRE QUE CURSO ACTUALMENTE
        /// </summary>
        public string SemestreActual { get; set; }

        /// <summary>
        /// LISTA DE PASATIEMPOS O INTERESES PERSONALES DE LA CANDIDATA
        /// </summary>
        public string Pasatiempos { get; set; }

        /// <summary>
        /// ASPIRACIONES O METAS A FUTURO 
        /// </summary>
        public string Aspiraciones { get; set; }

        /// <summary>
        /// HABILIDADES QUE LA DESTACAN ENTRE LOS DEMAS
        /// </summary>
        public string Habilidades { get; set; }
        public Dignidad Dignidad { get; set; }


    }
}
