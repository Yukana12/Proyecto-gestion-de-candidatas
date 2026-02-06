using CapadeEntidades;
using CapadeNegocios;
using capadePresentacion.Controles;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static CapadeEntidades.DignidadCandidata;

namespace capadePresentacion
{
    public partial class FrmModuloEstudiante : Form
    {
        // creamos los paneles principales 
        Panel pnlHeader;
        Panel pnlMenu;
        Panel pnlContenido;
        public FrmModuloEstudiante()
        {
            InitializeComponent();
            ConstruirLayout();
            CargarHome();
        }
        private void ConstruirLayout()
        {
            this.SuspendLayout(); // suspender diseño mientras configuramos

            // configuramos el formulario principal 
            this.BackColor = Color.White;
            this.WindowState = FormWindowState.Maximized;

            // creamos el panel de encabezado
            pnlHeader = new Panel();
            pnlHeader.Height = 90;
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.BackColor = Color.FromArgb(25, 42, 86); // color azul oscuro
            this.Controls.Add(pnlHeader);
            CrearHeaderContenido();

            // creamos el panel de menu lateral 
            pnlMenu = new Panel();
            pnlMenu.Width = 180;
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.BackColor = Color.FromArgb(34, 49, 81); // color azul medio
            this.Controls.Add(pnlMenu);
            CrearMenuLateral();

            // creamos el panel de contenido principal 
            pnlContenido = new Panel();
            pnlContenido.Dock = DockStyle.Fill;
            pnlContenido.BackColor = Color.WhiteSmoke;
            pnlContenido.Padding = new Padding(20, 20, 0, 0); // padding interno
            this.Controls.Add(pnlContenido);

            this.ResumeLayout(true); // finalizar diseño
        }
        private void CrearHeaderContenido()
        {
            // aqui podemos agregar controles al panel de encabezado 
            // agregamos un titulo
            Label lblTitulo = new Label();
            lblTitulo.Text = " 👑 Elección de reinas de la Facultad";
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Font = new Font("Arial", 20, FontStyle.Bold); // fuente grande y negrita
            lblTitulo.AutoSize = true; // ajustar tamaño al texto
            lblTitulo.Location = new Point(20, 10); // posicion dentro del panel


            //agregamos el label para el periodo actual solo años, ejemplo 2025 - 2026
            Label lblFecha = new Label();
            lblFecha.Text = "Periodo 2025 - 2026";
            lblFecha.ForeColor = Color.Gainsboro;
            lblFecha.Font = new Font("Arial", 12, FontStyle.Italic); // fuente mediana y cursiva
            lblFecha.AutoSize = true; // ajustar tamaño al texto
            lblFecha.Location = new Point(100, 50);

            //agremos label usuario actual
            Label lblUsuario = new Label();
            lblUsuario.Text = "Usuario: Admin"; // texto de ejemplo
            lblUsuario.Font = new Font("Arial", 10, FontStyle.Bold);
            lblUsuario.ForeColor = Color.White;
            lblUsuario.AutoSize = true; // ajustar tamaño al texto
            lblUsuario.TextAlign = ContentAlignment.MiddleRight; // alinear a la derecha
            lblUsuario.Location = new Point(pnlHeader.Width - 400, 25); // posicion a la derecha
            lblUsuario.Anchor = AnchorStyles.Top | AnchorStyles.Right; // anclar a la derecha
            Persona p = new Persona();
            if (SesionActual.PersonaActual != null)
            {
                lblUsuario.Text = $"Usuario: {SesionActual.PersonaActual.Nombres} ({SesionActual.PersonaActual.Rol})";
            }


            // agregar controles al panel de encabezado
            pnlHeader.Controls.Add(lblTitulo);
            pnlHeader.Controls.Add(lblFecha);
            pnlHeader.Controls.Add(lblUsuario);
            //this.ResumeLayout(true);
        }
        private void CrearMenuLateral()
        {
            // aqui podemos agregar controles al panel de menu lateral 
            //para crear los botones del menu los agregamos en un array
            string[] opciones = { "Inicio", "Candidatas", "Votar Reina", "Votar Fotogenia", "Salir" };

            foreach (string texto in opciones)
            {
                Button opcion = new Button();
                opcion.Text = texto;
                opcion.Name = "btn" + texto;
                opcion.Width = pnlMenu.Width;
                opcion.Height = 50;
                opcion.Dock = DockStyle.Top; // apilar botones verticalmente
                opcion.FlatStyle = FlatStyle.Flat; // estilo plano
                opcion.ForeColor = Color.White;
                opcion.BackColor = Color.FromArgb(34, 49, 81);
                opcion.Font = new Font("Arial", 12, FontStyle.Bold);
                opcion.Cursor = Cursors.Hand;
                opcion.FlatAppearance.BorderSize = 0; // sin borde
                opcion.TextAlign = ContentAlignment.MiddleCenter;

                opcion.Click += Menu_click;

                //agregamos el boton al panel de menu
                pnlMenu.Controls.Add(opcion); // agregar boton al panel de menu
                pnlMenu.Controls.SetChildIndex(opcion, 0); // invertir orden de apilamiento
            }

        }
        private void Menu_click(object sender, EventArgs e)
        {
            Button botonSeleccionado = sender as Button;
            if (botonSeleccionado == null) return;

            switch (botonSeleccionado.Text)
            {
                case "Inicio":
                    CargarHome();
                    break;

                case "Candidatas":
                    CargarHome();
                    break;

                case "Votar Reina":
                    pnlContenido.Controls.Clear();
                    var ucVotacionReina = new UcEstudianteVotarReina();
                    ucVotacionReina.Dock = DockStyle.Fill;
                    ucVotacionReina.SolicitarAtras += () =>
                    {
                        CargarHome();
                    };
                    ucVotacionReina.SolicitarVotar += (candidataID) =>
                    {
                       string cedulaEstudiante = SesionActual.PersonaActual.CedulaPersona;
                       var votoBLL = new VotoBLL();    
                        bool exito = votoBLL.RegistrarVotoBLL(candidataID, cedulaEstudiante, (int)Dignidad.Reina);
                        if (!exito)
                        {
                            MessageBox.Show("Ya registro un voto para Reina de la facultad, no puede votar otra vez", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning );
                            return; 
                        }
                        MessageBox.Show("Su voto ha sido registrado correctamente, muchas gracias", "Listo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarHome(); 
                    };
                    // cargamos solo las candidatas que participan en la eleccion de reina
                    var candidatasBLLR = new CandidataBLL(); 
                    var fotoBLLR = new FotoBLL();    

                    var candidatasR = candidatasBLLR.ObtenerCandidatasParaVotarPorDignidadBLL((int)Dignidad.Reina);
                    var listaR = new List<CandidataItemEst>();
                    foreach (var item in candidatasR)
                    {
                        //mostraremos la foto principal de la candidata con la que se registro
                        var rutaFotoR = fotoBLLR.ObtenerRutaFotoPrincipalPorCandidataBLL(item.CandidataID);
                        listaR.Add(new CandidataItemEst
                        {
                            CandidataID = item.CandidataID,
                            Nombre = item.Nombre,
                            Apellido = item.Apellido,
                            RutaFotoPrincipal = rutaFotoR
                        });
                    }
                    var yaVotoR = new VotoBLL();
                    string cedulaEstudianteVotoR = SesionActual.PersonaActual.CedulaPersona;
                    bool yaVotoReina = yaVotoR.YaVotoBLL(cedulaEstudianteVotoR, (int)Dignidad.Reina);
                    ucVotacionReina.SetEstadoVoto(yaVotoReina);

                    ucVotacionReina.SetCandidatas(listaR);
                    pnlContenido.Controls.Add(ucVotacionReina);
                    break;
                case "Votar Fotogenia":
                    pnlContenido.Controls.Clear();
                    var ucVotacionFotogenia = new UcEstudianteVotarFotogenia();
                    ucVotacionFotogenia.Dock = DockStyle.Fill;
                    ucVotacionFotogenia.SolicitarAtras += () =>
                    {
                        CargarHome();
                    };
                    ucVotacionFotogenia.SolicitarVotar += (candidataID) =>
                    {
                       string cedulaEstudiante = SesionActual.PersonaActual.CedulaPersona;
                       var votoBLL = new VotoBLL();    
                        bool exito = votoBLL.RegistrarVotoBLL(candidataID, cedulaEstudiante, (int)Dignidad.Fotogenia);
                        if (!exito)
                        {
                            MessageBox.Show("Ya registro un voto para Reina de la facultad, no puede votar otra vez", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning );
                            return; 
                        }
                        MessageBox.Show("Su voto ha sido registrado correctamente, muchas gracias", "Listo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarHome(); 

                    };
                    // cargamos solo las candidatas que participan en fotogenia
                    var candidatasBLLF = new CandidataBLL(); 
                    var fotoBLLF = new FotoBLL();    

                    var candidatasF = candidatasBLLF.ObtenerCandidatasParaVotarPorDignidadBLL((int)Dignidad.Fotogenia);

                    var listaF = new List<CandidataItemEst>();   
                    foreach (var item in candidatasF)
                    {
                        //mostraremos la foto principal de la candidata con la que se registro
                        var rutaFotoF = fotoBLLF.ObtenerRutaFotoPrincipalPorCandidataBLL(item.CandidataID);
                        listaF.Add(new CandidataItemEst
                        {
                            CandidataID = item.CandidataID,
                            Nombre = item.Nombre,
                            Apellido = item.Apellido,
                            RutaFotoPrincipal = rutaFotoF
                        });
                    }
                    var yaVotoF = new VotoBLL();  
                    string cedulaEstudianteVoto = SesionActual.PersonaActual.CedulaPersona;
                    bool VotoF = yaVotoF.YaVotoBLL(cedulaEstudianteVoto, (int)Dignidad.Fotogenia);
                    ucVotacionFotogenia.SetEstadoVoto(VotoF);

                    ucVotacionFotogenia.SetCandidatas(listaF);
                    pnlContenido.Controls.Add(ucVotacionFotogenia);
                    break;

                case "Salir":
                    //LogoutYVolverALogin(); 
                    SesionActual.PersonaActual = null;
                    this.DialogResult = DialogResult.Retry; // decirle al Program: "volver al login"
                    this.Close();
                    break;
            }
        }
        private void LogoutYVolverALogin()
        {
            // limpiar sesión
            SesionActual.PersonaActual = null;

            // ocultar el módulo actual (no lo cierres todavía)
            this.Hide();

            using (var login = new FrmLogin())
            {
                login.StartPosition = FormStartPosition.CenterScreen;

                if (login.ShowDialog() == DialogResult.OK && SesionActual.PersonaActual != null)
                {
                    Form next;

                    if (SesionActual.PersonaActual.Rol == Persona.RolPersona.Administrador)
                        next = new FrmHome();
                    else
                        next = new FrmModuloEstudiante();

                    // cuando el nuevo se cierre, cerramos este también y listo
                    next.FormClosed += (s, e) => this.Close();
                    next.Show();
                }
                else
                {
                    // si canceló login, cerramos todo
                    this.Close();
                }
            }
        }
        private void CargarHome()
        {
            pnlContenido.Controls.Clear();

            var ucEstudianteCandidata  = new UcEstudianteCandidata();
            ucEstudianteCandidata.Dock = DockStyle.Fill;

            //cargamos datos desde BLL 
            var candidatasBLL = new CandidataBLL();
            var fotoBLL = new FotoBLL();

            var candidatas = candidatasBLL.ObtenerTodasLasCandidatasBLL();
            var lista = new List<CandidataItemEst>();
            foreach (var item in candidatas)
            {
                //mostraremos la foto principal de la candidata con la que se registro
                var rutaFoto = fotoBLL.ObtenerRutaFotoPrincipalPorCandidataBLL(item.CandidataID);

                lista.Add(new CandidataItemEst
                {
                    CandidataID = item.CandidataID,
                    Nombre = item.Nombres,
                    Apellido = item.Apellidos,
                    RutaFotoPrincipal = rutaFoto
                });
            }
            ucEstudianteCandidata.SetCandidatas(lista);
            //evento ver perdil 
            ucEstudianteCandidata.SolicitarVerPerfil += (candidataID) =>
            {
                pnlContenido.Controls.Clear();
                var ucPerfilCandidata = new UcEstudiantePerfilCandidata(); 
                ucPerfilCandidata.Dock = DockStyle.Fill;

                ucPerfilCandidata.SolicitarAtras += () =>
                {
                    CargarHome();
                };
                //cargamos datos del perfil
                ucPerfilCandidata.SolicitarVerAlbum += (albumID, tituloAlbum) =>
                {
                    if (albumID <= 0) return;

                    pnlContenido.Controls.Clear();

                    var galeria = new UcGaleriaC();
                    galeria.Dock = DockStyle.Fill;

                    // subir foto al estudiante
                    galeria.MostrarBotonSubirFoto = false;

                    // Volver al PERFIL (no al home)
                    galeria.SolicitarAtras += () =>
                    {
                        pnlContenido.Controls.Clear();
                        pnlContenido.Controls.Add(ucPerfilCandidata);
                    };

                    // Evento para comentar
                    galeria.SolicitarComentarFoto += (fotoID, ruta) =>
                    {
                        pnlContenido.Controls.Clear();

                        var ucComentar = new UcEstudianteComentarFoto();
                        ucComentar.Dock = DockStyle.Fill;

                        // volver a la galería
                        ucComentar.SolicitarAtras += () =>
                        {
                            pnlContenido.Controls.Clear();
                            pnlContenido.Controls.Add(galeria);
                        };

                        pnlContenido.Controls.Add(ucComentar);

                        // abrir foto para comentar
                        ucComentar.AbrirFotoParaComentar(fotoID, ruta);
                    };

                    pnlContenido.Controls.Add(galeria);

                    // cargar álbum
                    galeria.AbrirAlbumPersonal(albumID, tituloAlbum);
                };


                //obtenemos el perfil de la candidata
                var candidataBLL = new CandidataBLL();  
                //var fotoBLL1 = new FotoBLL();
                var albumBLL = new AlbumBLL();  

                var candidata = candidataBLL.obtenerCandidatasBLL(candidataID);
                if(candidata == null)
                {
                    MessageBox.Show("No se encontro a la candidata");
                }
                //foto principal la de registro
                string rutaFotoPrincipal = fotoBLL.ObtenerRutaFotoPrincipalPorCandidataBLL(candidataID);

                var album = albumBLL.ObtenerAlbumPersonalPorCandidata(candidataID); 

                var datos = new PerfilCandidata
                {
                    CandidataID = candidataID,
                   AlbumID = album?.AlbumID ?? 0,
                   TituloAlbum = album?.Titulo ?? ("Álbum: " + candidata.Nombres),

                    Nombre = candidata.Nombres,
                    Apellido = candidata.Apellidos,
                    Carrera = candidata.Carrera,
                    Semestre = candidata.SemestreActual,

                    RutaFotoPrincipal = rutaFotoPrincipal,

                    Aspiraciones = candidata.Aspiraciones,
                    Habilidades = candidata.Habilidades,
                    Pasatiempos = candidata.Pasatiempos
                };
                ucPerfilCandidata.SetPerfil(datos);
                pnlContenido.Controls.Add(ucPerfilCandidata);
            };

            pnlContenido.Controls.Add(ucEstudianteCandidata);
        }
        private void FrmModuloEstudiante_Load(object sender, EventArgs e)
        {

        }
    }
}
