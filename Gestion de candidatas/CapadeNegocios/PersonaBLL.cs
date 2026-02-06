using CapadeDatos;
using CapadeEntidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapadeNegocios
{
    public class PersonaBLL
    {
        private PersonaDAL personaDAL = new PersonaDAL();

        public void CrearPersona(Persona persona)
        {
            if (string.IsNullOrWhiteSpace(persona.CedulaPersona))
                throw new Exception("La cédula es obligatoria");

            if (string.IsNullOrWhiteSpace(persona.Usuario))
                throw new Exception("El usuario es obligatorio");

            if (string.IsNullOrWhiteSpace(persona.Contrasena))
                throw new Exception("La contraseña es obligatoria");

            personaDAL.InsertarPersonaDAL(persona);
        }
    }
}
