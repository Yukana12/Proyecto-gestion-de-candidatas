using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;
using CapadeEntidades;

namespace CapadeDatos
{
    public class PersonaDAL
    {
        ConexionDB conexion = new ConexionDB();
        public int InsertarPersonaDAL(Persona persona)
        {
            using (SqlConnection conectar = conexion.AbrirConexion())
            {
                string query = @"INSERT INTO persona (cedula_persona, nombres, apellidos, usuario, contrasena, rol_persona) 
                VALUES (@cedula_persona, @nombres, @apellidos, @usuario, @contrasena, @rol_persona)";
                SqlCommand comando = new SqlCommand(query, conectar);
                comando.Parameters.Add("@cedula_persona", SqlDbType.VarChar, 10).Value = persona.CedulaPersona;
                comando.Parameters.Add("@nombres", SqlDbType.VarChar, 100).Value = persona.Nombres;
                comando.Parameters.Add("@apellidos", SqlDbType.VarChar, 100).Value = persona.Apellidos;
                comando.Parameters.Add("@usuario", SqlDbType.VarChar, 100).Value = persona.Usuario;
                comando.Parameters.Add("@contrasena", SqlDbType.VarChar, 100).Value = persona.Contrasena;
                comando.Parameters.Add("@rol_persona", SqlDbType.Int).Value = (int)persona.Rol;

                return comando.ExecuteNonQuery();
            }
        }
        public Persona IniciarSesion(string usuario, string contrasena, Persona.RolPersona rolEsperado)
        {
            using (SqlConnection conectar = conexion.AbrirConexion())
            {
                string query = @"SELECT cedula_persona, nombres, apellidos, usuario, rol_persona
                FROM persona
                WHERE usuario = @usuario AND contrasena = @contrasena AND rol_persona = @rol_persona;";

                SqlCommand comando = new SqlCommand(query, conectar);
                comando.Parameters.Add("@usuario", SqlDbType.VarChar, 100).Value = usuario;
                comando.Parameters.Add("@contrasena", SqlDbType.VarChar, 100).Value = contrasena;
                comando.Parameters.Add("@rol_persona", SqlDbType.Int).Value = (int)rolEsperado;

                using (SqlDataReader reader = comando.ExecuteReader())
                {
                    if (!reader.Read())
                        return null;

                    Persona p = new Persona();
                    p.CedulaPersona = reader.GetString(0);
                    p.Nombres = reader.GetString(1);
                    p.Apellidos = reader.GetString(2);
                    p.Usuario = reader.GetString(3);
                    p.Rol = (Persona.RolPersona)reader.GetInt32(4);

                    return p;
                }
            }
        }

    }
}

