using CapadeDatos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapadeEntidades; 

namespace CapadeNegocios
{
    public class LoginBLL
    {
        private PersonaDAL personaDAL = new PersonaDAL();
        public Persona IniciarSesion (string usuario, string contrasena)
        {
            //intento como estudiante
            Persona persona = personaDAL.IniciarSesion(usuario, contrasena, Persona.RolPersona.Estudiante); 
            if (persona != null) return persona;

            return personaDAL.IniciarSesion(usuario, contrasena, Persona.RolPersona.Administrador);

        }

    }
}
