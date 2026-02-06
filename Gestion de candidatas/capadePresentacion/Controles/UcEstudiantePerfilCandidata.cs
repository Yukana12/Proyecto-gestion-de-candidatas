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
using CapadeEntidades; 

namespace capadePresentacion.Controles
{
    public partial class UcEstudiantePerfilCandidata : UserControl
    {
        // ===== EVENTOS =====
        public event Action SolicitarAtras;
        public event Action<int, string> SolicitarVerAlbum; // (albumID, titulo)

        // ===== ESTADO =====
        private int _candidataID = 0;
        private int _albumID = 0;
        private string _tituloAlbum = "";

        private bool _layoutCreado = false;

        // ===== CONTROLES =====
        private Panel pnlContenedor;
        private Panel pnlTop;

        private Button btnAtras;
        private Button btnVerAlbum;
        private Label lblTitulo;

        private Panel pnlBody;

        private Panel pnlLeft;
        private Panel pnlFotoWrap;
        private PictureBox pbFoto;

        private Panel pnlRight;
        private Label lblNombre;
        private Label lblCarrera;
        private Label lblSemestre;

        private GroupBox gbAspiraciones;
        private TextBox txtAspiraciones;

        private GroupBox gbHabilidades;
        private TextBox txtHabilidades;

        private GroupBox gbPasatiempos;
        private TextBox txtPasatiempos;

        // ===== Cache imágenes =====
        private static readonly Dictionary<string, Image> _cache = new Dictionary<string, Image>();
        private static readonly object _cacheLock = new object();
        private const string PlaceholderKey = "__placeholder__";

        public UcEstudiantePerfilCandidata()
        {
            InitializeComponent();
            this.Load += (s, e) => CargarLayout();
            this.Resize += (s, e) => CentrarContenedor();
        }
        // ============================================================
        // ====================== API PÚBLICA =========================
        // ============================================================
        public void SetPerfil(PerfilCandidata dto)
        {
            if (dto == null) return;
            if (!_layoutCreado) CargarLayout();

            _candidataID = dto.CandidataID;
            _albumID = dto.AlbumID;
            _tituloAlbum = dto.TituloAlbum ?? "";

            lblTitulo.Text = "PERFIL DE CANDIDATA";
            lblNombre.Text = $"{dto.Nombre} {dto.Apellido}".Trim();
            lblCarrera.Text = "Carrera: " + (string.IsNullOrWhiteSpace(dto.Carrera) ? "N/D" : dto.Carrera);
            lblSemestre.Text = "Semestre: " + (string.IsNullOrWhiteSpace(dto.Semestre) ? "N/D" : dto.Semestre);

            pbFoto.Image = LoadImageCached(dto.RutaFotoPrincipal);

            txtAspiraciones.Text = string.IsNullOrWhiteSpace(dto.Aspiraciones) ? "No registrado." : dto.Aspiraciones;
            txtHabilidades.Text = string.IsNullOrWhiteSpace(dto.Habilidades) ? "No registrado." : dto.Habilidades;
            txtPasatiempos.Text = string.IsNullOrWhiteSpace(dto.Pasatiempos) ? "No registrado." : dto.Pasatiempos;

            btnVerAlbum.Enabled = dto.AlbumID > 0;

            // Habilitar ver álbum solo si hay albumID válido
            btnVerAlbum.Enabled = (_albumID > 0);
        }

        // ============================================================
        // ========================= LAYOUT ===========================
        // ============================================================
        private void CargarLayout()
        {
            if (_layoutCreado) return;
            _layoutCreado = true;

            this.Controls.Clear();
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.WhiteSmoke;

            // Contenedor fijo
            pnlContenedor = new Panel
            {
                Size = new Size(1000, 700), 
                BackColor = Color.White,
                Anchor = AnchorStyles.None
            };

            // Top bar (Atrás | Título | Ver álbum)
            pnlTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = Color.White,
                Padding = new Padding(12, 12, 12, 12)
            };

            var tlp = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 1,
                ColumnCount = 3
            };
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33f));
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34f));
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33f));

            btnAtras = new Button
            {
                Text = "Atrás",
                Width = 90,
                Height = 40,
                Anchor = AnchorStyles.Left,
                BackColor = Color.FromArgb(220,220,220), 
                ForeColor = Color.FromArgb(20, 20, 20),
                Cursor = Cursors.Hand,
                FlatStyle = FlatStyle.Standard
            };
            btnAtras.FlatAppearance.BorderSize = 1;
            btnAtras.Click += (s, e) => SolicitarAtras?.Invoke();

            lblTitulo = new Label
            {
                Text = "PERFIL DE CANDIDATA",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Arial", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(20, 35, 70)
            };

            btnVerAlbum = new Button
            {
                Text = "Ver álbum",
                Font = new Font("Arial", 10, FontStyle.Bold),
                Width = 110,
                Height = 40,
                Anchor = AnchorStyles.Right,
                Cursor = Cursors.Hand,  
                BackColor = Color.FromArgb(52, 6, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Standard
            };
            btnVerAlbum.FlatAppearance.BorderSize = 0;
            btnVerAlbum.Click += (s, e) =>
            {
                if (_albumID > 0)
                    SolicitarVerAlbum?.Invoke(_albumID, _tituloAlbum);
            };

            tlp.Controls.Add(btnAtras, 0, 0);
            tlp.Controls.Add(lblTitulo, 1, 0);
            tlp.Controls.Add(btnVerAlbum, 2, 0);

            pnlTop.Controls.Add(tlp);

            // Body
            pnlBody = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(18, 10, 18, 18)
            };

            // Left: foto
            pnlLeft = new Panel
            {
                BackColor = Color.White
            };

            pnlFotoWrap = new Panel
            {
                Size = new Size(360, 360),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(240, 242, 245)
            };

            pbFoto = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                Image = GetOrCreatePlaceholder()
            };
            pnlFotoWrap.Controls.Add(pbFoto);

            pnlLeft.Controls.Add(pnlFotoWrap);

            // Right: info + secciones
            pnlRight = new Panel
            {
                BackColor = Color.White
            };

            lblNombre = new Label
            {
                Text = "Nombre Apellido",
                Font = new Font("Arial", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(20, 35, 70),
                AutoSize = true,
                Location = new Point(0, 0)
            };

            lblCarrera = new Label
            {
                Text = "Carrera: -",
                Font = new Font("Arial", 11, FontStyle.Regular),
                ForeColor = Color.FromArgb(60, 60, 60),
                AutoSize = true,
                Location = new Point(0, 38)
            };

            lblSemestre = new Label
            {
                Text = "Semestre: -",
                Font = new Font("Arial", 11, FontStyle.Regular),
                ForeColor = Color.FromArgb(60, 60, 60),
                AutoSize = true,
                Location = new Point(0, 62)
            };

            // Aspiraciones (texto largo)
            gbAspiraciones = new GroupBox
            {
                Text = "Aspiraciones",
                Font = new Font("Arial", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(20, 35, 70),
                Width = 560,
                Height = 140
            };

            txtAspiraciones = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None,
                BackColor = Color.White,
                Font = new Font("Arial", 10, FontStyle.Regular),
                ForeColor = Color.FromArgb(45, 45, 45),
                ScrollBars = ScrollBars.Vertical
            };

            gbAspiraciones.Controls.Add(txtAspiraciones);

            gbHabilidades = new GroupBox 
            {
                Text = "Aspiraciones",
                Font = new Font("Arial", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(20, 35, 70),
                Width = 560,
                Height = 140
            };
            txtHabilidades = new TextBox 
            { 
                Multiline = true, 
                ReadOnly = true, 
                Dock = DockStyle.Fill, 
                BorderStyle = BorderStyle.None, 
                ScrollBars = ScrollBars.Vertical 
            };
            gbHabilidades.Controls.Add(txtHabilidades);

            gbPasatiempos = new GroupBox 
            {
                Text = "Aspiraciones",
                Font = new Font("Arial", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(20, 35, 70),
                Width = 560,
                Height = 140
            };
            txtPasatiempos = new TextBox 
            { 
                Multiline = true, 
                ReadOnly = true, 
                Dock = DockStyle.Fill, 
                BorderStyle = BorderStyle.None, 
                ScrollBars = ScrollBars.Vertical 
            };
            gbPasatiempos.Controls.Add(txtPasatiempos);

            pnlRight.Controls.Add(lblNombre);
            pnlRight.Controls.Add(lblCarrera);
            pnlRight.Controls.Add(lblSemestre);

            pnlRight.Controls.Add(gbAspiraciones);
            pnlRight.Controls.Add(gbHabilidades);
            pnlRight.Controls.Add(gbPasatiempos);

            // posicionamiento del panel derecho (manual simple y estable)
            pnlRight.Resize += (s, e) =>
            {
                int y = 95;

                gbAspiraciones.Location = new Point(0, y);
                gbAspiraciones.Width = pnlRight.ClientSize.Width;
                y += gbAspiraciones.Height + 12;

                gbHabilidades.Location = new Point(0, y);
                gbHabilidades.Width = pnlRight.ClientSize.Width;
                y += gbHabilidades.Height + 12;

                gbPasatiempos.Location = new Point(0, y);
                gbPasatiempos.Width = pnlRight.ClientSize.Width;
            };

            // Layout 2 columnas
            pnlBody.Controls.Add(pnlLeft);
            pnlBody.Controls.Add(pnlRight);

            pnlBody.Resize += (s, e) =>
            {
                int gap = 18;
                int leftW = 380; // foto
                pnlLeft.Location = new Point(0, 0);
                pnlLeft.Size = new Size(leftW, pnlBody.ClientSize.Height);

                // centrar foto dentro del left
                pnlFotoWrap.Left = (pnlLeft.ClientSize.Width - pnlFotoWrap.Width) / 2;
                pnlFotoWrap.Top = 10;

                pnlRight.Location = new Point(leftW + gap, 0);
                pnlRight.Size = new Size(pnlBody.ClientSize.Width - leftW - gap, pnlBody.ClientSize.Height);
            };

            pnlContenedor.Controls.Add(pnlBody);
            pnlContenedor.Controls.Add(pnlTop);

            this.Controls.Add(pnlContenedor);

            CentrarContenedor();
        }

        private void CentrarContenedor()
        {
            if (pnlContenedor == null || this.Parent == null) return;

            Rectangle area = this.Parent.DisplayRectangle;
            pnlContenedor.Left = area.Left + Math.Max(0, (area.Width - pnlContenedor.Width) / 2);

            int offsetTop = 20;
            pnlContenedor.Top = area.Top + offsetTop + Math.Max(0, (area.Height - pnlContenedor.Height) / 2);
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

                var bmp = new Bitmap(360, 360);
                using (var g = Graphics.FromImage(bmp))
                {
                    g.Clear(Color.LightGray);
                    using (var pen = new Pen(Color.Gray))
                        g.DrawRectangle(pen, 0, 0, bmp.Width - 1, bmp.Height - 1);

                    using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                    {
                        g.DrawString("Sin foto", new Font("Arial", 18, FontStyle.Bold),
                            Brushes.DarkGray, new RectangleF(0, 0, bmp.Width, bmp.Height), sf);
                    }
                }

                _cache[PlaceholderKey] = bmp;
                return bmp;
            }
        }
        private void UcEstudiantePerfilCandidata_Load(object sender, EventArgs e)
        {

        }
    }
}
