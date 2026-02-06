using CapadeEntidades;
using CapadeNegocios;
using capadePresentacion.Controles;
using capadePresentacion.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static CapadeEntidades.DignidadCandidata;
using static System.Net.Mime.MediaTypeNames;

namespace capadePresentacion
{
    public partial class FrmHome : Form
    {

        private UcAlbumes _ucAlbumesCache;

        // creamos los paneles principales 
        Panel pnlHeader;
        Panel pnlMenu;
        Panel pnlContenido;

        private const string PlaceholderKey = "__placeholder__";

        public FrmHome()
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
            lblFecha.Text = "Periodo 2024 - 2025";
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
            string[] opciones = { "Inicio", "Candidatas", "Albumes", "Resultados", "Salir" };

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
                    //var ucOpcionesCandidata = new UcOpcionesCandidata();
                    //ucOpcionesCandidata.SolicitarRegistroCandidata += () => MostrarFormularioCandidata();
                    //ucOpcionesCandidata.SolicitarListadoCandidatas += () => MostrarListadoCandidatas();
                    //ucOpcionesCandidata.SolicitarGaleriaCandidatas += () => CambiarVista(CrearUcAlbumesConEventos());
                    //CambiarVista(ucOpcionesCandidata);
                    MostrarListadoCandidatas(); 
                    break;

                case "Albumes":
                    CambiarVista(CrearUcAlbumesConEventos());
                    break;

                case "Resultados":
                        pnlContenido.Controls.Clear();

                        var ucResultados = new UcResultados();
                        ucResultados.Dock = DockStyle.Fill;

                        var votoBLL = new VotoBLL();

                        // 1) Ganadora Reina
                        var reina = votoBLL.ObtenerGanadoraPorDignidadBLL((int)Dignidad.Reina);
                        if (reina != null)
                        {
                            ucResultados.SetResultadoReina(
                                reina.NombreCompleto,
                                reina.Votos,
                                (double)reina.Porcentaje,
                                reina.RutaFoto
                            );
                        }

                        // 2) Ganadora Fotogenia
                        var foto = votoBLL.ObtenerGanadoraPorDignidadBLL((int)Dignidad.Fotogenia);
                        if (foto != null)
                        {
                            ucResultados.SetResultadoFotogenia(
                                foto.NombreCompleto,
                                foto.Votos,
                                (double)foto.Porcentaje,
                                foto.RutaFoto
                            );
                        }

                        // 3) Tabla por defecto (Reina)
                        ucResultados.SetTabla(votoBLL.ObtenerResultadosPorDignidadBLL((int)Dignidad.Reina));

                        // 4) Tabla dinámica por link
                        ucResultados.SolicitarCambiarTabla += (dignidad) =>
                        {
                            ucResultados.SetTabla(votoBLL.ObtenerResultadosPorDignidadBLL((int)dignidad));
                        };
                        ucResultados.SolicitarDescargarPDF += () =>
                        {
                            MessageBox.Show("Descargar PDF proximamente", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        };
                        pnlContenido.Controls.Add(ucResultados);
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

        private UcAlbumes CrearUcAlbumesConEventos()
        {
            if (_ucAlbumesCache != null && !_ucAlbumesCache.IsDisposed)
                return _ucAlbumesCache;

            var ucAlbumes = new UcAlbumes();
            ucAlbumes.Dock = DockStyle.Fill;

            ucAlbumes.AbrirAlbumVirtualReina += () =>
            {
                CambiarVista(new UcGaleriaVirtual(Dignidad.Reina) { Dock = DockStyle.Fill });
            };

            ucAlbumes.AbrirAlbumVirtualFotogenia += () =>
            {
                CambiarVista(new UcGaleriaVirtual(Dignidad.Fotogenia) { Dock = DockStyle.Fill });
            };

            ucAlbumes.AbrirAlbumPersonal += (albumID, titulo) =>
            {
                var ucGaleriaC = new UcGaleriaC();
                ucGaleriaC.Dock = DockStyle.Fill;

                ucGaleriaC.SolicitarAtras += () =>
                {
                    // en vez de recrear álbumes, vuelves al cache
                    CambiarVista(CrearUcAlbumesConEventos());
                };

                ucGaleriaC.SolicitarSubirFoto += (idAlbum, tituloAlbum) =>
                {
                    SubirFotoAlbum(idAlbum, ucGaleriaC);
                };

                CambiarVista(ucGaleriaC);
                ucGaleriaC.AbrirAlbumPersonal(albumID, titulo);
            };

            _ucAlbumesCache = ucAlbumes;
            return ucAlbumes;
        }


        private void CargarHome()
        {
            var home = new UcHome();

            home.SolicitarRegistrarCandidata += () => MostrarFormularioCandidata();
            home.SolicitarVerCandidata += (candidataID) =>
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
                    if (albumID <= 0) return; // no hay album

                    pnlContenido.Controls.Clear();
                    var galeria = new UcGaleriaC();
                    galeria.Dock = DockStyle.Fill;
                    galeria.MostrarBotonSubirFoto = false; // el estudiante no puede subir fotos

                    galeria.SolicitarAtras += () =>
                    {
                        //volver al perfil de la candidata
                        pnlContenido.Controls.Clear();
                        ucPerfilCandidata.Dock = DockStyle.Fill;

                        pnlContenido.Controls.Add(ucPerfilCandidata);
                    };
                    //pnlContenido.Controls.Clear();
                    pnlContenido.Controls.Add(galeria);
                    galeria.AbrirAlbumPersonal(albumID, tituloAlbum);
                };

                //obtenemos el perfil de la candidata
                var candidataBLL2 = new CandidataBLL();
                var fotoBLL2 = new FotoBLL();
                var albumBLL2 = new AlbumBLL();

                var candidata = candidataBLL2.obtenerCandidatasBLL(candidataID);
                if (candidata == null)
                {
                    MessageBox.Show("No se encontro a la candidata");
                }
                //foto principal la de registro
                string rutaFotoPrincipal = fotoBLL2.ObtenerRutaFotoPrincipalPorCandidataBLL(candidataID);

                var album = albumBLL2.ObtenerAlbumPersonalPorCandidata(candidataID);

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

            home.SolicitarEditarCandidata += (id) => 
            {
                pnlContenido.Controls.Clear();
                var ucFormularioCandidata = new UcFormularioCandidata1();
                ucFormularioCandidata.Dock = DockStyle.Fill;

                pnlContenido.Controls.Add(ucFormularioCandidata);
                ucFormularioCandidata.CargarFormularioParaEditar(id);
            };

            var candidataBLL = new CandidataBLL();
            var fotoBLL = new FotoBLL();
            var votoBLL = new VotoBLL();

            int totalCandidatas = candidataBLL.ContarCandidatasBLL();
            int totalFotos = fotoBLL.ContarFotosBLL();
            int totalVotos = votoBLL.ContarVotosTotalesBLL();

            home.SetMetricas(totalCandidatas, totalFotos, totalVotos);

            var ultimas = candidataBLL.ObtenerUltimasCandidatasConFotoBLL(4);

            var listaHome = new List<CandidataItemHome>();
            foreach (var c in ultimas)
            {
                listaHome.Add(new CandidataItemHome
                {
                    IdCandidata = c.CandidataID,
                    NombreCompleto = c.NombreCompleto,
                    Subtitulo = $"{c.Carrera} • {c.SemestreActual}"
                });
            }

            home.SetUltimasCandidatas(listaHome);
            home.SetUltimasFotos(fotoBLL.ObtenerUltimasRutasFotosBLL(8));

            CambiarVista(home); // ✅ en vez de Clear + Add
        }

        private void CambiarVista(Control nuevaVista)
        {
            // 1) Matar de verdad el control anterior
            foreach (Control c in pnlContenido.Controls)
                c.Dispose();

            // 2) Limpiar
            pnlContenido.Controls.Clear();

            // 3) Agregar nuevo
            nuevaVista.Dock = DockStyle.Fill;
            pnlContenido.Controls.Add(nuevaVista);
            nuevaVista.BringToFront();
        }

        private void MostrarFormularioCandidata()
        {
            pnlContenido.Controls.Clear();
            //var ucFormularioCandidata = new UcFormularioCandidata();
            //ucFormularioCandidata.Dock = DockStyle.Fill;

            var ucFormularioCandidata = new UcFormularioCandidata1();
            ucFormularioCandidata.Dock = DockStyle.Fill;
            pnlContenido.Controls.Add(ucFormularioCandidata); 
        }
        private void MostrarAlbumes()
        {
            pnlContenido.Controls.Clear();
            pnlContenido.Controls.Add(CrearUcAlbumesConEventos());
        }
        private void MostrarListadoCandidatas()
        {
            pnlContenido.Controls.Clear();
            var ucListadoCandidatas = new UcListadoCandidatas();
            ucListadoCandidatas.Dock = DockStyle.Fill;

            pnlContenido.Controls.Add(ucListadoCandidatas);
        }
        private void SubirFotoAlbum(int idAlbum, UcGaleriaC ucGaleriaC)
        {
            using (OpenFileDialog fileDialog = new OpenFileDialog())
            {
                fileDialog.Title = "Selecciona imagen";
                fileDialog.Filter = "Archivos de imagen|*.jpg;*.jpeg;*.png;*.bmp";
                fileDialog.Multiselect = false;

                if (fileDialog.ShowDialog() != DialogResult.OK) return;
                string rutaArchivo = fileDialog.FileName;
                try
                {
                    string carpetaDestino = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ImagenesAlbumes");
                    Directory.CreateDirectory(carpetaDestino); // Crear carpeta si no existe

                    //copiamos con nombre unico
                    string extension = Path.GetExtension(rutaArchivo);  
                    string nombreArchivo = $"album_{idAlbum}_{DateTime.Now:yyyyMMdd_HHmmss}_{Guid.NewGuid().ToString("N").Substring(0, 6)}{extension}";
                    string destino = Path.Combine(carpetaDestino, nombreArchivo);

                    File.Copy(rutaArchivo, destino, true);
                    //guardar en base de datos
                    FotoBLL fotoBLL = new FotoBLL();
                    Foto nuevaFoto = new Foto
                    {
                        AlbumID = idAlbum,
                        RutadeArchivo = destino,
                        FechaSubida = DateTime.Now
                    };
                    fotoBLL.GuardarNuevaFotoBLL(nuevaFoto);

                    MessageBox.Show("Foto subida correctamenre");

                    //actualizar la galeria
                    //ucGaleriaC.CargarFotosDeAlbumPersonal(idAlbum);
                    ucGaleriaC.AbrirAlbumPersonal(idAlbum, ""); 
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al subir la imagen: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Opcion_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void FrmHome_Load(object sender, EventArgs e)
        {

        }
        
    }
}

