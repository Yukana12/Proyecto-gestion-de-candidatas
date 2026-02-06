using CapadeEntidades;
using CapadeNegocios;
using capadePresentacion.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static CapadeEntidades.DignidadCandidata;

namespace capadePresentacion.Controles
{
    public partial class UcFormularioCandidata1 : UserControl
    {
        private string rutaSeleccionada = "";
        private string nombreAlbum = "";
        private OpenFileDialog openFileDialog;

        // ===== Contenedores =====
        private Panel pnlContenedor;
        private Panel pnlHeader;
        private Panel pnlBody;
        private Panel pnlPaso1;
        private Panel pnlPaso2;

        // ===== Header =====
        private Label lblTitulo;
        private Label lblSubtitulo;
        private Label lblPaso;
        private LinkLabel lkNuevoAlbum;

        // ===== Paso 1 =====
        private TextBox txtNombres;
        private TextBox txtApellidos;
        private TextBox txtHabilidades;
        private TextBox txtPasatiempos;
        private TextBox txtAspiraciones;
        private Button btnSiguiente;

        // ===== Paso 2 =====
        private ComboBox cmbCarrera;
        private TextBox txtPromedio;
        private ComboBox cmbSemestre;

        private PictureBox pbFotoCandidata;
        private Button btnBuscarFoto;

        private TextBox txtNombreAlbum;   
        private ComboBox cmbDignidad;

        private Button btnAtras;
        private Button btnGuardar;

        // ===== Estilos =====
        private readonly Color C_Azul = Color.FromArgb(37, 99, 235);
        private readonly Color C_Fondo = Color.WhiteSmoke;
        private readonly Color C_Blanco = Color.White;
        private readonly Color C_GrisBorde = Color.FromArgb(220, 220, 220);
        private readonly Color C_Texto = Color.FromArgb(20, 20, 20);

        private bool _layoutCreado = false;
        private string nombreAlbumNuevo;
        private string albumTemporal;

        private bool modoEdicion = false;
        private string rutaFotoActual = ""; 
        private int candidataActualID = 0;
        private int albumIDSeleccionado;

        public UcFormularioCandidata1()
        {
            InitializeComponent();
            this.Load += (s, e) => ConstruirLayout();
            this.Resize += (s, e) => CentrarPanel();
        }
        // ============================================================
        // ========================= LAYOUT ============================
        // ============================================================
        private void ConstruirLayout()
        {
            if (_layoutCreado) return;
            _layoutCreado = true;

            this.Dock = DockStyle.Fill;
            this.BackColor = C_Fondo;
            this.Controls.Clear();

            pnlContenedor = new Panel
            {
                Size = new Size(950, 700),
                BackColor = C_Blanco,
                Anchor = AnchorStyles.None
            };

            // ===== Header =====
            pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 95,
                BackColor = C_Azul,
                Padding = new Padding(20, 14, 20, 14)
            };

            lblTitulo = new Label
            {
                Text = "Registro de Candidata",
                ForeColor = Color.White,
                Font = new Font("Arial", 18, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 12)
            };

            lblSubtitulo = new Label
            {
                Text = "Completa los datos en 2 pasos (Personal y Académico)",
                ForeColor = Color.FromArgb(230, 240, 255),
                Font = new Font("Arial", 10, FontStyle.Regular),
                AutoSize = true,
                Location = new Point(22, 50)
            };

            lblPaso = new Label
            {
                Text = "Paso 1 de 2",
                ForeColor = Color.White,
                Font = new Font("Arial", 11, FontStyle.Bold),
                AutoSize = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            pnlHeader.Controls.Add(lblTitulo);
            pnlHeader.Controls.Add(lblSubtitulo);
            pnlHeader.Controls.Add(lblPaso);

            pnlHeader.Resize += (s, e) =>
            {
                lblPaso.Location = new Point(pnlHeader.Width - lblPaso.Width - 20, 18);
            };

            // ===== Body =====
            pnlBody = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = C_Blanco,
                Padding = new Padding(22, 18, 22, 18)
            };

            pnlPaso1 = CrearPaso1();
            pnlPaso2 = CrearPaso2();

            pnlBody.Controls.Add(pnlPaso1);
            pnlBody.Controls.Add(pnlPaso2);

            MostrarPaso1();

            pnlContenedor.Controls.Add(pnlBody);
            pnlContenedor.Controls.Add(pnlHeader);

            this.Controls.Add(pnlContenedor);
            CentrarPanel();
        }

        private void CentrarPanel()
        {
            if (pnlContenedor == null || this.Parent == null) return;

            Rectangle area = this.Parent.DisplayRectangle;
            pnlContenedor.Left = area.Left + Math.Max(0, (area.Width - pnlContenedor.Width) / 2);

            int offsetTop = 20;
            pnlContenedor.Top = area.Top + offsetTop + Math.Max(0, (area.Height - pnlContenedor.Height) / 2);
        }
        // ============================================================
        // ========================= PASO 1 ============================
        // ============================================================
        private Panel CrearPaso1()
        {
            var p = new Panel { Dock = DockStyle.Fill, BackColor = C_Blanco };

            var lbl = new Label
            {
                Text = "Datos Personales",
                Font = new Font("Arial", 14, FontStyle.Bold),
                ForeColor = C_Texto,
                AutoSize = true,
                Location = new Point(5, 5)
            };

            var linea = new Panel
            {
                BackColor = C_GrisBorde,
                Height = 1,
                Width = 880,
                Location = new Point(5, 38)
            };

            var tlp = new TableLayoutPanel
            {
                Location = new Point(5, 55),
                Size = new Size(900, 500),
                ColumnCount = 2,
                RowCount = 8,
                BackColor = C_Blanco
            };
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));

            for (int i = 0; i < 8; i++)
                tlp.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            txtNombres = CrearTextBox();
            txtApellidos = CrearTextBox();
            tlp.Controls.Add(CrearCampo("Nombres", txtNombres), 0, 0);
            tlp.Controls.Add(CrearCampo("Apellidos", txtApellidos), 1, 0);

            txtPasatiempos = CrearTextBoxMulti(4);
            var c1 = CrearCampo("Pasatiempos", txtPasatiempos, fullRow: true);
            tlp.Controls.Add(c1, 0, 1);
            tlp.SetColumnSpan(c1, 2);

            txtHabilidades = CrearTextBoxMulti(4);
            var c2 = CrearCampo("Habilidades", txtHabilidades, fullRow: true);
            tlp.Controls.Add(c2, 0, 2);
            tlp.SetColumnSpan(c2, 2);

            txtAspiraciones = CrearTextBoxMulti(4);
            var c3 = CrearCampo("Aspiraciones", txtAspiraciones, fullRow: true);
            tlp.Controls.Add(c3, 0, 3);
            tlp.SetColumnSpan(c3, 2);

            btnSiguiente = new Button
            {
                Text = "Siguiente  ➜",
                Height = 44,
                Width = 150,
                BackColor = Color.FromArgb(133, 243, 129),
                ForeColor = Color.FromArgb(33,37,41),
                Font = new Font("Arial", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Standard,
                Cursor = Cursors.Hand
            };
            btnSiguiente.FlatAppearance.BorderSize = 0;
            btnSiguiente.Click += (s, e) => MostrarPaso2();

            var pnlBtns = new Panel { Dock = DockStyle.Bottom, Height = 70};
            pnlBtns.Controls.Add(btnSiguiente);
            pnlBtns.Resize += (s, e) =>
            {
                btnSiguiente.Left = pnlBtns.Width - btnSiguiente.Width - 10;
                btnSiguiente.Top = 4;
            };
            pnlBtns.PerformLayout();

            p.Controls.Add(lbl);
            p.Controls.Add(linea);
            p.Controls.Add(pnlBtns);
            p.Controls.Add(tlp);


            return p;
        }

        // ============================================================
        // ========================= PASO 2 ============================
        // ============================================================
        private Panel CrearPaso2()
        {
            pnlPaso2 = new Panel
            {
                BackColor = Color.White,
                Dock = DockStyle.Fill,
                Padding = new Padding(24, 18, 24, 18)
            };

            // ====== Título ======
            var lblTitulo = new Label
            {
                Text = "Datos Académicos, Álbum y Fotografía",
                Font = new Font("Arial", 14, FontStyle.Bold),
                AutoSize = true,
                Dock = DockStyle.Top
            };

            var linea = new Panel
            {
                BackColor = Color.Gainsboro,
                Height = 1,
                Dock = DockStyle.Top,
                Margin = new Padding(0, 10, 0, 14)
            };

            // ====== Contenido en 2 columnas ======
            var tlpMain = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.White
            };
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52f));
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48f));

            // ==========================
            // ===== Columna Izquierda ===
            // ==========================
            var pnlIzq = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };

            // Carrera (Combo)
            var lblCarrera = new Label
            {
                Text = "Carrera",
                Font = new Font("Arial", 10, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(0, 10)
            };

            // combo de carreras (nuevo)
            cmbCarrera = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Arial", 10, FontStyle.Regular),
                Width = 420,
                Location = new Point(0, 35)
            };
            cmbCarrera.Items.AddRange(new object[]
            {
                "---Seleccione su carrera---",
                "Ingeniería en Software",
                "Tecnologías de la Información",
                "Telemática",
                "Ingeniería Civil",
                "Ciencia de Datos e inteligencia artificial",
                "Mecatronica",
                "Sistemas de Informacion", 
                "Arquitectura"
            });
            if (cmbCarrera.Items.Count > 0) cmbCarrera.SelectedIndex = 0;

            // Semestre
            var lblSemestre = new Label
            {
                Text = "Semestre",
                Font = new Font("Arial", 10, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(0, 85)
            };

            cmbSemestre = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Arial", 10, FontStyle.Regular),
                Width = 420,
                Location = new Point(0, 110)
            };
            cmbSemestre.Items.AddRange(new object[]
            {
                "---Seleccione semestre---",
        "1er semestre", "2do semestre", "3er semestre", "4to semestre", "5to semestre",
        "6to semestre", "7mo semestre", "8vo semestre", "9no semestre", "10mo semestre"
            });
            cmbSemestre.SelectedIndex = 0;

            // Promedio
            var lblPromedio = new Label
            {
                Text = "Promedio (Ej: 8,50)",
                Font = new Font("Arial", 10, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(0, 160)
            };

            txtPromedio = new TextBox
            {
                Font = new Font("Arial", 10, FontStyle.Regular),
                Width = 420,
                Location = new Point(0, 185),
                BorderStyle = BorderStyle.FixedSingle
            };

            pnlIzq.Controls.AddRange(new Control[]
            {
                lblCarrera, cmbCarrera,
                lblSemestre, cmbSemestre,
                lblPromedio, txtPromedio
            });

            // =========================
            // ===== Columna Derecha ===
            // =========================
            var pnlDer = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };

            // Card derecha
            var card = new Panel
            {
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Size = new Size(400, 415),
                Location = new Point(0, 10)
            };

            var lblFoto = new Label
            {
                Text = "Fotografía principal",
                Font = new Font("Arial", 10, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(16, 14)
            };

            pbFotoCandidata = new PictureBox
            {
                Size = new Size(170, 170),
                Location = new Point(16, 40),
                SizeMode = PictureBoxSizeMode.StretchImage,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.WhiteSmoke
            };

            // Botón buscar foto
            var btnBuscarFoto = new Button
            {
                Text = "Buscar foto",
                Font = new Font("Arial", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(52, 6, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Width = 170,
                Height = 40,
                Location = new Point(16, pbFotoCandidata.Bottom + 12),
                Cursor = Cursors.Hand
            };
            btnBuscarFoto.FlatAppearance.BorderSize = 0;
            btnBuscarFoto.Click += (s, e) => BuscarFoto();

            // ===== Álbum =====
            var lblAlbum = new Label
            {
                Text = "Nombre del Álbum",
                Font = new Font("Arial", 10, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(16, btnBuscarFoto.Bottom + 16)
            };

            // TextBox bloqueado
            txtNombreAlbum = new TextBox
            {
                Font = new Font("Arial", 10, FontStyle.Regular),
                Width = 280,
                Location = new Point(16, lblAlbum.Bottom + 6),
                BorderStyle = BorderStyle.FixedSingle,
                ReadOnly = true,           
                BackColor = Color.FromArgb(249, 250, 251),
                Text = "Álbum Principal"
            };

            // Link crear álbum (a la derecha del textbox)
            lkNuevoAlbum = new LinkLabel
            {
                Text = "Crear álbum",
                AutoSize = true,
                Font = new Font("Arial", 9, FontStyle.Underline),
                LinkColor = Color.FromArgb(52, 6, 219),
                Location = new Point(txtNombreAlbum.Right + 10, txtNombreAlbum.Top + 4),
                Cursor = Cursors.Hand
            };
            lkNuevoAlbum.Click += (s, e) => CrearAlbumDesdeLink();

            // ===== Dignidad =====
            var lblDignidad2 = new Label
            {
                Text = "Dignidad",
                Font = new Font("Arial", 10, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(16, txtNombreAlbum.Bottom + 16)
            };

            cmbDignidad = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Arial", 10, FontStyle.Regular),
                Width = 280,
                Location = new Point(16, lblDignidad2.Bottom + 6)
            };
            cmbDignidad.Items.AddRange(new object[] {"---Seleccione dignidad---", "Reina", "Fotogenia" });
            cmbDignidad.SelectedIndex = 0;

            card.Controls.AddRange(new Control[]
            {
        lblFoto, pbFotoCandidata, btnBuscarFoto,
        lblAlbum, txtNombreAlbum, lkNuevoAlbum,
        lblDignidad2, cmbDignidad
            });

            pnlDer.Controls.Add(card);

            // ========= Botonera inferior =========
            var pnlBtns = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 70,
                BackColor = Color.White,
                Padding = new Padding(10, 12, 10, 12)
            };

            var btnAtras = new Button
            {
                Text = "⬅ Atrás",
                Font = new Font("Arial", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(220, 220, 220),
                ForeColor = Color.FromArgb(20, 20, 20),
                Width = 130,
                Height = 44,
                Cursor = Cursors.Hand,
                Dock = DockStyle.Left
            };
            btnAtras.Click += (s, e) => MostrarPaso1();

            var btnGuardar = new Button
            {
                Text = "💾 Guardar",
                Font = new Font("Arial", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(133, 243, 129),
                ForeColor = Color.Black,
                Width = 140,
                Height = 44,
                Cursor = Cursors.Hand,
                Dock = DockStyle.Right
            };
            btnGuardar.Click += BtnGuardar_Click;

            pnlBtns.Controls.Add(btnGuardar);
            pnlBtns.Controls.Add(btnAtras);

            // ===== Armar todo =====
            tlpMain.Controls.Add(pnlIzq, 0, 0);
            tlpMain.Controls.Add(pnlDer, 1, 0);

            pnlPaso2.Controls.Add(tlpMain);
            pnlPaso2.Controls.Add(pnlBtns);
            pnlPaso2.Controls.Add(linea);
            pnlPaso2.Controls.Add(lblTitulo);

            pnlContenedor.Controls.Add(pnlPaso2);

            return pnlPaso2;
        }
        private void CrearAlbumDesdeLink()
        {
            FrmCrearAlbum frmCrearAlbum = new FrmCrearAlbum();
            if (frmCrearAlbum.ShowDialog() == DialogResult.OK)
            {
                string nombre = frmCrearAlbum.NombreAlbum?.Trim();

                if (string.IsNullOrWhiteSpace(nombre))
                {
                    MessageBox.Show("Nombre de álbum inválido.");
                    return;
                }
                nombreAlbumNuevo = nombre;
                albumTemporal = nombre;     
                txtNombreAlbum.Text = nombre;     
            }
        }
        // ============================================================
        // ======================= HELPERS UI =========================
        // ============================================================
        private TextBox CrearTextBox()
        {
            return new TextBox
            {
                Font = new Font("Arial", 10, FontStyle.Regular),
                BorderStyle = BorderStyle.FixedSingle,
                Width = 340,
                Height = 28
            };
        }

        private TextBox CrearTextBoxMulti(int lines)
        {
            return new TextBox
            {
                Font = new Font("Arial", 10, FontStyle.Regular),
                BorderStyle = BorderStyle.FixedSingle,
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                Width = 820,
                Height = Math.Max(70, lines * 22)
            };
        }

        private Control CrearCampo(string titulo, Control input, bool fullRow = false)
        {
            var panel = new Panel
            {
                Dock = DockStyle.Top,
                Height = (input is TextBox tb && tb.Multiline) ? tb.Height + 32 : 62,
                Padding = new Padding(0, 0, 0, 10)
            };

            var lbl = new Label
            {
                Text = titulo,
                Font = new Font("Arial", 10, FontStyle.Bold),
                AutoSize = true,
                ForeColor = C_Texto,
                Location = new Point(0, 0)
            };

            input.Location = new Point(0, 24);
            if (input is ComboBox cb)
            {
                cb.Height = 28;
                cb.Width = 340;
            }

            panel.Controls.Add(lbl);
            panel.Controls.Add(input);

            return panel;
        }

        // ============================================================
        // ===================== NAVEGACIÓN PASOS ======================
        // ============================================================
        private void MostrarPaso1()
        {
            lblPaso.Text = "Paso 1 de 2";
            pnlPaso1.Visible = true;
            pnlPaso2.Visible = false;
        }

        private void MostrarPaso2()
        {
            lblPaso.Text = "Paso 2 de 2";
            pnlPaso1.Visible = false;
            pnlPaso2.Visible = true;
        }

        // ============================================================
        // ========================= LÓGICA ============================
        // ============================================================
        private void BuscarFoto()
        {
            openFileDialog = new OpenFileDialog
            {
                Title = "Seleccione una imagen",
                Filter = "Archivos de Imagen|*.jpg;*.jpeg;*.png;*.bmp"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string rutaArchivo = openFileDialog.FileName;

                if (File.Exists(rutaArchivo))
                {
                    rutaSeleccionada = rutaArchivo;

                    // No bloquear archivo:
                    using (var fs = new FileStream(rutaArchivo, FileMode.Open, FileAccess.Read))
                    using (var imgTemp = Image.FromStream(fs))
                    {
                        pbFotoCandidata.Image = new Bitmap(imgTemp);
                    }
                }
                else
                {
                    MessageBox.Show("La imagen no existe");
                }
            }
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                // ===== Validaciones =====
                if (string.IsNullOrWhiteSpace(txtNombres.Text) || string.IsNullOrWhiteSpace(txtApellidos.Text))
                {
                    MessageBox.Show("Ingrese nombres y apellidos.");
                    return;
                }

                if (!decimal.TryParse(txtPromedio.Text.Trim(), out decimal promedio))
                {
                    MessageBox.Show("Promedio inválido. Ej: 8,50");
                    return;
                }

                if (cmbSemestre.SelectedIndex < 0)
                {
                    MessageBox.Show("Seleccione un semestre.");
                    return;
                }

                if (cmbCarrera.SelectedIndex < 0)
                {
                    MessageBox.Show("Seleccione una carrera.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(rutaSeleccionada) || !File.Exists(rutaSeleccionada))
                {
                    MessageBox.Show("Debe subir una fotografía.");
                    return;
                }

                if (cmbDignidad.SelectedIndex <= 0)
                {
                    MessageBox.Show("Seleccione una dignidad.");
                    return;
                }

                nombreAlbum = txtNombreAlbum.Text.Trim();
                if (string.IsNullOrWhiteSpace(nombreAlbum))
                {
                    MessageBox.Show("Ingrese el nombre del álbum.");
                    return;
                }
                bool tieneFoto = !string.IsNullOrWhiteSpace(rutaSeleccionada) && File.Exists(rutaSeleccionada);
                if (!tieneFoto)
                {
                    MessageBox.Show("Debe tener una fotografía.");
                    return;
                }
                // 1) Crear candidata
                Candidata candidata = new Candidata
                {
                    CandidataID = candidataActualID,
                    Nombres = txtNombres.Text.Trim(),
                    Apellidos = txtApellidos.Text.Trim(),
                    Habilidades = txtHabilidades.Text.Trim(),
                    Pasatiempos = txtPasatiempos.Text.Trim(),
                    Aspiraciones = txtAspiraciones.Text.Trim(),
                    Carrera = cmbCarrera.SelectedItem?.ToString() ?? "",
                    Promedio = promedio,
                    SemestreActual = cmbSemestre.SelectedItem?.ToString() ?? "",
                    Dignidad = (cmbDignidad.SelectedIndex == 1) ? Dignidad.Reina : Dignidad.Fotogenia
                };
                var candidataBLL = new CandidataBLL();
                var albumBLL = new AlbumBLL();
                var fotoBLL = new FotoBLL();

                if (modoEdicion)
                {
                    // 1) update candidata
                    bool ok = candidataBLL.ActualizarCandidataBLL(candidata);
                    if (!ok)
                    {
                        MessageBox.Show("No se pudo actualizar la candidata.");
                        return;
                    }

                    // 2) update album titulo (si existe)
                    string tituloAlbum = string.IsNullOrWhiteSpace(txtNombreAlbum.Text) ? "Álbum Principal" : txtNombreAlbum.Text.Trim();
                    var album1 = albumBLL.ObtenerAlbumPersonalPorCandidata(candidataActualID);
                    if (album1 != null)
                    {
                        album1.Titulo = tituloAlbum;
                        //albumBLL.ActualizarAlbumTituloBLL(album1.AlbumID, tituloAlbum); // si no lo tienes, te paso DAL rápido
                        albumIDSeleccionado = album1.AlbumID;
                    }
                    // 3) si cambió foto: copiar y actualizar foto principal
                    if (!string.IsNullOrWhiteSpace(rutaSeleccionada) && File.Exists(rutaSeleccionada)
                        && !string.Equals(rutaSeleccionada, rutaFotoActual, StringComparison.OrdinalIgnoreCase))
                    {
                        string carpeta1 = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Fotos", candidataActualID.ToString());
                        Directory.CreateDirectory(carpeta1);

                        string extension1 = Path.GetExtension(rutaSeleccionada);
                        string nombreArchivo1 = $"foto_{DateTime.Now:yyyyMMdd_HHmmss}{extension1}";
                        string destino1 = Path.Combine(carpeta1, nombreArchivo1);

                        File.Copy(rutaSeleccionada, destino1, true);

                        fotoBLL.ActualizarRutaFotoPrincipalPorCandidataDAL(candidataActualID, destino1);
                        rutaFotoActual = destino1;
                    }

                    MessageBox.Show("Candidata actualizada exitosamente.");
                    return;
                }
                else
                {
                    //CandidataBLL candidataBLL = new CandidataBLL();
                    int idNuevaCandidata = candidataBLL.RegistrarCandidataBLL(candidata);

                    // 2) Crear álbum en BD usando el textbox
                    Album album = new Album
                    {
                        Titulo = nombreAlbum,
                        CandidataID = idNuevaCandidata,
                        FechaCreacion = DateTime.Now
                    };

                    //AlbumBLL albumBLL = new AlbumBLL();
                    int albumID = albumBLL.CrearNuevoAlbumBLL(album);

                    // 3) Copiar foto a carpeta propia
                    string carpeta = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Fotos", idNuevaCandidata.ToString());
                    Directory.CreateDirectory(carpeta);

                    string extension = Path.GetExtension(rutaSeleccionada);
                    string nombreArchivo = $"foto_{DateTime.Now:yyyyMMdd_HHmmss}{extension}";
                    string destino = Path.Combine(carpeta, nombreArchivo);

                    File.Copy(rutaSeleccionada, destino, true);

                    // 4) Guardar foto en BD
                    Foto foto = new Foto
                    {
                        RutadeArchivo = destino,
                        AlbumID = albumID,
                        FechadeSubida = DateTime.Now
                    };

                    //FotoBLL fotoBLL = new FotoBLL();
                    fotoBLL.GuardarNuevaFotoBLL(foto);

                    MessageBox.Show("Candidata registrada exitosamente");
                    LimpiarFormulario();
                    MostrarPaso1();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void LimpiarFormulario()
        {
            // Paso 1
            txtNombres.Text = "";
            txtApellidos.Text = "";
            txtHabilidades.Text = "";
            txtPasatiempos.Text = "";
            txtAspiraciones.Text = "";

            // Paso 2
            if (cmbCarrera != null) cmbCarrera.SelectedIndex = 0;
            txtPromedio.Text = "";
            if (cmbSemestre != null) cmbSemestre.SelectedIndex = 0;

            // Álbum
            if (txtNombreAlbum != null) txtNombreAlbum.Text = "Álbum Principal";

            // Foto
            rutaSeleccionada = "";
            if (pbFotoCandidata != null)
                pbFotoCandidata.Image = null;

            // Dignidad
            if (cmbDignidad != null)
                cmbDignidad.SelectedIndex = 0;

            modoEdicion = false;
            candidataActualID = 0;
            rutaFotoActual = "";
        }
        public void CargarFormularioParaEditar(int candidataID)
        {
            modoEdicion = true;
            candidataActualID = candidataID;
            // obtenermos a nuestra candidata
            var candidataBLL = new CandidataBLL();  
            var candidataActual = candidataBLL.obtenerCandidatasBLL(candidataID);
            if (candidataActual == null)
            {
                MessageBox.Show("No se encontro a la candidata");
                return;
            }
            //cargamos los campos del paso 1
            txtNombres.Text = candidataActual.Nombres ?? "";
            txtApellidos.Text = candidataActual.Apellidos ?? "";
            txtPasatiempos.Text = candidataActual.Pasatiempos ?? "";
            txtHabilidades.Text = candidataActual.Habilidades ?? "";
            txtAspiraciones.Text = candidataActual.Aspiraciones ?? "";
            //cargamos los campos del paso 2    
            if(cmbCarrera != null)
            {
                int indexCarrera = cmbCarrera.FindStringExact(candidataActual.Carrera ?? "");
                cmbCarrera.SelectedIndex = indexCarrera >= 0 ? indexCarrera : 0;
            }
            if(cmbSemestre != null)
            {
                int indexSemestre = cmbSemestre.FindStringExact(candidataActual.SemestreActual ?? "");
                cmbSemestre.SelectedIndex = indexSemestre >= 0 ? indexSemestre : 0;
            }
            if(cmbDignidad != null)
            {
                //cmbDignidad.SelectedIndex = (int)candidataActual.Dignidad == 2 ? 1 : 0; // reina 1 fotogenia 2  
                cmbDignidad.SelectedIndex = (candidataActual.Dignidad == Dignidad.Reina) ? 1 : 2;

            }
            //cargamos el album + la foro principal
            var albumBLL = new AlbumBLL();  
            var fotoBLL = new FotoBLL();    
           
            var albumCandidata = albumBLL.ObtenerAlbumPersonalPorCandidata(candidataID);
            txtNombreAlbum.Text = albumCandidata?.Titulo ?? "Álbum Principal";

            rutaFotoActual = fotoBLL.ObtenerRutaFotoPrincipalPorCandidataBLL(candidataID);
            rutaSeleccionada = rutaFotoActual;

            if(!string.IsNullOrWhiteSpace(rutaFotoActual) && File.Exists(rutaFotoActual))
            {
                pbFotoCandidata.Image = Image.FromFile(rutaFotoActual);
            }

            // refrescamos y mandamos al paso 1
            MostrarPaso1();
        }
        private void UcFormularioCandidata1_Load(object sender, EventArgs e)
        {

        }

    }
}
