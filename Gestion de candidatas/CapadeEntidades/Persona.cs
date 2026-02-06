using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapadeEntidades
{
    /// <summary>
    /// CLASE QUE REPRESENTA A UNA PERSONA DENTRO DEL SISTEMA 
    /// CONTIENE INFORMACION PERSONAL MUY IMPORTANTE
    /// </summary>
    public class Persona
    {
        /// <summary>
        /// CEDULA O IDENTIFICAR DE UNA PERSONA DENTRO DE LA BASE DE DATOS (PK)
        /// ESTA SERA UNICA
        /// </summary>
        public string CedulaPersona { get; set; }

        /// <summary>
        /// NOMBRES COMPLETOS DE LA PERSONA 
        /// </summary>
        public string Nombres { get; set; }

        /// <summary>
        /// APELLIDOS COMPLETOS DE LA PERSONA
        /// </summary>
        public string Apellidos { get; set; }

        /// <summary>
        /// USUARIO CON EL QUE CREO LA CUENTA, PUEDE SER NUMERO O TEXTO PARA VALIDAR LOGIN
        /// </summary>
        public string Usuario { get; set; }

        /// <summary>
        /// CONTRASEÑA CREADA POR LA PERSONA, SIRVE PARA LA VALIDACION DENTRO DEL LOGIN
        /// </summary>
        public string Contrasena { get; set; }

        /// <summary>
        /// ROL DE LA PERSONA DENTRO DEL SISTEMA, PUEDE SER UN ESTUDIANTE O UN ADMINISTRADOR
        /// </summary>
        /// 

        public enum RolPersona
        {
            Estudiante = 1,
            Administrador = 2
        }
        public RolPersona Rol { get; set; }  

    }
}
