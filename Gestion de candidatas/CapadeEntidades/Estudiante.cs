using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapadeEntidades
{
    /// <summary>
    /// CLASE QUE INTERACTUA DIRECTAMENTE CON EL SISTEME 
    /// ESTUIANTE SE ENCARGA DE ASIGNAR UN VOTO A UNA CANDIDATA DEPENDIENDO LA DIGNIDAD
    /// </summary>
    public class Estudiante : Persona
    {
        /// <summary>
        /// CONTIENE LA MATRICULA DEL ESTUDIANTE QUE PERTENECE A LA UNVERSIDAD
        /// </summary>
        public string Matricula { get; set; }

    }
}
