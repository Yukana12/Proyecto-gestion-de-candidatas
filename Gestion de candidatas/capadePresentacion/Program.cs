using CapadeEntidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace capadePresentacion
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            while (true)
            {
                using (var login = new FrmLogin())
                {
                    var r = login.ShowDialog();

                    if (r != DialogResult.OK)
                        break; // cerrar app

                    int rol = (int)SesionActual.PersonaActual.Rol;

                    Form formPrincipal =
                        (rol == 1) ? (Form)new FrmModuloEstudiante()
                      : (rol == 2) ? (Form)new FrmHome()
                      : null;

                    if (formPrincipal == null)
                    {
                        MessageBox.Show("Rol inválido.");
                        SesionActual.PersonaActual = null;
                        continue;
                    }

                    // Si el form se cierra con Retry => significa "cerrar sesión"
                    var rr = formPrincipal.ShowDialog();

                    if (rr == DialogResult.Retry)
                    {
                        // logout: limpiar sesión y volver al login
                        SesionActual.PersonaActual = null;
                        continue;
                    }

                    // cualquier otra cosa => salir de la app
                    break;
                }
            }

            // Application.Run(new FrmModuloEstudiante());
        }
    }
}
