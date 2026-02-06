using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;


namespace CapadeDatos
{
    public class ConexionDB
    {
        /// <summary>
        /// realiza la conexion a la base de datos y se le pasan datos como el nombre del servidor
        /// el nombre de la database y la integridad de ña seguridad
        /// se la guarda dentro un metodo llamado sqlConnetion
        /// </summary>
        static string conexionString = "server = localhost; database = sistema_reina_facultad ; " +
            "integrated security = true"; // cadena de conexion 
        

        /// <summary>
        /// valida y abre mi conexion a la base de datos
        /// Este método asegura que la conexión esté disponible para ejecutar consultas.
        /// </summary>
        /// <returns>
        ///  Objeto SqlConnection activo y listo para usar.
        /// </returns>
        public SqlConnection AbrirConexion()
        {
            SqlConnection conexion = new SqlConnection(conexionString); //objeto de conexion
                conexion.Open();
            return conexion;
        }

    }
}
