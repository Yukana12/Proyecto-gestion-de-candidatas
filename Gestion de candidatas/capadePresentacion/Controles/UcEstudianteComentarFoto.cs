using CapadeEntidades;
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
using CapadeNegocios; 

namespace capadePresentacion.Controles
{
    public partial class UcEstudianteComentarFoto : UserControl
    {
        private bool _layoutCreado = false;
        private int _fotoIDActual = 0;

        public event Action SolicitarAtras; // para volver

        private Panel pnlContenedor;
        private Panel pnltop; 
        private TableLayoutPanel tblTop;
        private Panel pnlFormulario; 
        private TableLayoutPanel tlpFormulario;
        private Button btnAtras; 
        private Label lblTitulo;
        private PictureBox pbFoto; 
        private Label lblComentario;
        private TextBox txtComentarios;
        private TextBox txtEscribirComentarios; 
        private Button btnPublicar;

        // ===== Cache imágenes =====
        private static readonly Dictionary<string, Image> _cache = new Dictionary<string, Image>();
        private static readonly object _cacheLock = new object();
        private const string PlaceholderKey = "__placeholder__";
        public UcEstudianteComentarFoto()
        {
            InitializeComponent();
            this.Load += (s, e) =>
            {
                if (!_layoutCreado) ConstruirLayout();
            };
            this.Resize += (s, e) => CentrarContenedor();
        }
        public void AbrirFotoParaComentar(int fotoID, string rutaFoto)
        {
            _fotoIDActual = fotoID;
            if (!_layoutCreado) ConstruirLayout();

            pbFoto.Image = LoadImageCached(rutaFoto);

            CargarComentarios();

            //Configuramos para que solo el estudiante pueda votar
           // bool estudiante = SesionActual.PersonaActual != null && SesionActual.PersonaActual.Rol == 1;  
        }
        private void CargarComentarios()
        {
            txtComentarios.Clear();
            if (_fotoIDActual <= 0) return; 

            var comentarioBLL = new ComentarioBLL();
            var lista = comentarioBLL.ObtenerComentarioPorFotoBLL(_fotoIDActual);

            if (lista == null || lista.Count == 0)
            {
                txtComentarios.Text = "Aun no hay comentarios";
                return;
            }
            var sb = new System.Text.StringBuilder();
            var persona = new Persona();
            foreach (var comentario in lista) 
            {
                sb.AppendLine($"{comentario.NombreAutor} - [{comentario.FechadeComentario:dd/MM/yyyy HH:mm}] :");
                sb.AppendLine(comentario.Contenido);
                sb.AppendLine(new string('-', 50)); 
            }
            txtComentarios.Text = sb.ToString(); 
        }
        public void ConstruirLayout()
        {
            // Configuración del UserControl
            if (_layoutCreado) return;
            _layoutCreado = true;
            this.Controls.Clear();
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.WhiteSmoke;
            // Panel contenedor principal
            pnlContenedor = new Panel
            {
                Size = new Size(950, 700),
                BackColor = Color.White,
                Anchor = AnchorStyles.None,
                Location = new Point((this.Width - 950) / 2, (this.Height - 700) / 2)
            };
            
            // Panel superior
            pnltop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
            };

            // Tabla para el panel superior
            tblTop = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3
            };
            tblTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            tblTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            tblTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            pnltop.Controls.Add(tblTop);
            // Botón Atrás
            btnAtras = new Button
            {
                Text = "Atrás",
                Font = new Font("Arial", 10, FontStyle.Bold),
                Size = new Size(100, 40),
                Cursor = Cursors.Hand,
                FlatStyle = FlatStyle.Standard,
                Margin = new Padding (5, 5, 0, 0)
            }; 
            btnAtras.Click += (s, e) => SolicitarAtras?.Invoke();
            tblTop.Controls.Add(btnAtras, 0, 0);
            // Título
            lblTitulo = new Label
            {
                Text = "Comentar Foto",
                Font = new Font("Arial", 12, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill
            };
            tblTop.Controls.Add(lblTitulo, 1, 0);
            // Panel de formulario
            pnlFormulario = new Panel
            {
                Dock = DockStyle.Fill,
                //Size = new Size(500, 700),
                Padding = new Padding(20),
                AutoScroll = true
            };  

            // Tabla para el formulario
            tlpFormulario = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 5,
                ColumnCount = 1, 
            };
            tlpFormulario.ColumnStyles.Clear(); 
            tlpFormulario.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            tlpFormulario.RowStyles.Clear();
            for (int i = 0; i < 5; i++)
            {
                tlpFormulario.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            }
            // PictureBox para la foto
            pbFoto = new PictureBox
            {
                BorderStyle = BorderStyle.FixedSingle,
                //Dock = DockStyle.Fill,
                Size = new Size(150, 150),
                SizeMode = PictureBoxSizeMode.StretchImage,
                Cursor = Cursors.Hand,
                Margin = new Padding(380, 0, 0, 0)
            };
            tlpFormulario.Controls.Add(pbFoto, 0, 0);
            // Label para comentarios
            lblComentario = new Label
            {
                Text = "Comentarios:",
                Font = new Font("Arial", 10, FontStyle.Regular),
                Dock = DockStyle.Left,
                Margin = new Padding(0, 10, 0, 5)
            };
            tlpFormulario.Controls.Add(lblComentario, 0, 1);

            // TextBox para mostrar comentarios
            txtComentarios = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Height = 230,
                Dock = DockStyle.Fill
            };
            tlpFormulario.Controls.Add(txtComentarios, 0, 2);

            // TextBox para escribir nuevos comentarios
            txtEscribirComentarios = new TextBox
            {
                Multiline = true,
                Height = 80,
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 10, 0, 10)
            };
            tlpFormulario.Controls.Add(txtEscribirComentarios, 0, 3);
            // boton para publicar comentario
            btnPublicar = new Button
            {
                Text = "Publicar",
                Font = new Font("Arial", 10, FontStyle.Bold),
                Size = new Size(100, 40),
                BackColor = Color.FromArgb(133, 243, 129), 
                Cursor = Cursors.Hand,  
                FlatStyle = FlatStyle.Standard, 
                Anchor = AnchorStyles.Right,
            };
            // Hover 
            btnPublicar.MouseEnter += (s, e) =>
            {
                btnPublicar.BackColor = Color.WhiteSmoke;
                btnPublicar.ForeColor = Color.Black;
            };
            btnPublicar.MouseLeave += (s, e) =>
            {
                btnPublicar.BackColor = Color.FromArgb(133, 243, 129);
                btnPublicar.ForeColor = Color.Black;
            };

            btnPublicar.Click += BtnPublicar_Click;

            tlpFormulario.Controls.Add(btnPublicar, 0, 4);

            pnlContenedor.Controls.Add(pnlFormulario);
            pnlFormulario.Controls.Add(tlpFormulario);
            pnlContenedor.Controls.Add(pnltop);

            
            this.Controls.Add(pnlContenedor); 

            CentrarContenedor();
        }
        private void CentrarContenedor()
        {
            if (pnlContenedor == null || this.Parent == null) return;

            Rectangle area = this.Parent.DisplayRectangle;
            pnlContenedor.Left = area.Left + Math.Max(0, (area.Width - pnlContenedor.Width) / 2);

            int offsetTop = 30;
            pnlContenedor.Top = area.Top + offsetTop + Math.Max(0, (area.Height - pnlContenedor.Height) / 2);
        }
        private void BtnPublicar_Click(object sender, EventArgs e)
        {
            if(_fotoIDActual <= 0)
            {
                MessageBox.Show("No se ha cargado una foto valida");
                return; 
            }
            string texto = txtEscribirComentarios.Text.Trim();
            if (string.IsNullOrWhiteSpace(texto)){
                MessageBox.Show("Debe ingresar un comentario");
                return; 
            }
            //if(SesionActual.PersonaActual == null || SesionActual.PersonaActual.Rol != 1)
            //{
            //    MessageBox.Show("Solo pueden comentar estudiantes ");
            //}
            var nuevo = new Comentario
            {
                FotoID = _fotoIDActual, 
                Contenido = texto, 
                FechadeComentario = DateTime.Now, 
                CedulaAutorComentario = SesionActual.PersonaActual.CedulaPersona,
            };

            var comentarioBLL = new ComentarioBLL();
            int idNuevoComentario = comentarioBLL.AgregarComentarioBLL(nuevo); 

            if(idNuevoComentario > 0)
            {
                txtEscribirComentarios.Clear();
                //recarga y se vizualiza en comentarios
                CargarComentarios();
            }
            else
            {
                MessageBox.Show("No se guardo el comentario");
            }
        }

        // ============================================================
        // ================== IMAGEN SAFE + CACHE =====================
        // ============================================================
        private Image LoadImageCached(string path)
        {
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
                return GetOrCreatePlaceholder();

            lock (_cacheLock)
            {
                if (_cache.TryGetValue(path, out var cached))
                    return cached;

                try
                {
                    using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    using (var img = Image.FromStream(fs))
                    {
                        var clone = new Bitmap(img);
                        _cache[path] = clone;
                        return clone;
                    }
                }
                catch
                {
                    return GetOrCreatePlaceholder();
                }
            }
        }
        private Image GetOrCreatePlaceholder()
        {
            lock (_cacheLock)
            {
                if (_cache.TryGetValue(PlaceholderKey, out var placeholder))
                    return placeholder;

                var bmp = new Bitmap(170, 170);
                using (var g = Graphics.FromImage(bmp))
                {
                    g.Clear(Color.LightGray);
                    using (var pen = new Pen(Color.Gray))
                        g.DrawRectangle(pen, 0, 0, bmp.Width - 1, bmp.Height - 1);

                    using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                    {
                        g.DrawString("Sin\nFoto", new Font("Arial", 14, FontStyle.Bold),
                            Brushes.DarkGray, new RectangleF(0, 0, bmp.Width, bmp.Height), sf);
                    }
                }

                _cache[PlaceholderKey] = bmp;
                return bmp;
            }
        }
        private void UcEstudianteComentarFoto_Load(object sender, EventArgs e)
        {

        }
    }
}
