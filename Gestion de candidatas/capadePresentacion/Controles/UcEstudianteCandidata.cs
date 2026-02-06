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


namespace capadePresentacion.Controles
{
    public partial class UcEstudianteCandidata : UserControl
    {
        // ===== EVENTO =====
        public event Action<int> SolicitarVerPerfil; // candidataID

        // ===== CONTROLES =====
        private Panel pnlContenedor;
        private Panel pnlHeader;
        private Label lblTitulo;
        private Label lblSubtitulo;

        private FlowLayoutPanel flpCandidatas;

        private bool _layoutCreado = false;

        // ===== Cache imágenes =====
        private static readonly Dictionary<string, Image> _cache = new Dictionary<string, Image>();
        private static readonly object _cacheLock = new object();
        private const string PlaceholderKey = "__placeholder__";

        public UcEstudianteCandidata()
        {
            InitializeComponent();
            this.Load += (s, e) => CargarLayout();
            this.Resize += (s, e) => CentrarContenedor();
        }

        // ============================================================
        // ====================== API PÚBLICA =========================
        // ============================================================
        public void SetCandidatas(List<CandidataItemEst> candidatas)
        {
            if (!_layoutCreado) CargarLayout();

            flpCandidatas.Controls.Clear();

            if (candidatas == null || candidatas.Count == 0)
            {
                flpCandidatas.Controls.Add(CrearCardMensaje("No hay candidatas registradas."));
                return;
            }

            foreach (var c in candidatas)
            {
                flpCandidatas.Controls.Add(CrearCardCandidata(c));
            }
        }

        // ============================================================
        // ====================== LAYOUT ==============================
        // ============================================================
        private void CargarLayout()
        {
            if (_layoutCreado) return;
            _layoutCreado = true;

            this.Controls.Clear();
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.WhiteSmoke;

            pnlContenedor = new Panel
            {
                Size = new Size(1000, 700),
                BackColor = Color.White,
                Anchor = AnchorStyles.None
            };

            // ---------- Header ----------
            pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 90,
                BackColor = Color.White,
                Padding = new Padding(18, 14, 18, 10)
            };

            lblTitulo = new Label
            {
                Text = "CANDIDATAS",
                Font = new Font("Arial", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(20, 35, 70),
                AutoSize = true,
                Location = new Point(0, 0)
            };

            lblSubtitulo = new Label
            {
                Text = "Explora y revisa el portafolio de cada candidata.",
                Font = new Font("Arial", 10, FontStyle.Italic),
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(0, 36)
            };

            pnlHeader.Controls.Add(lblTitulo);
            pnlHeader.Controls.Add(lblSubtitulo);

            // ---------- Listado ----------
            flpCandidatas = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                AutoScroll = true,
                WrapContents = true,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(18),
                AutoScrollMargin = new Size(10, 10)
            };

            pnlContenedor.Controls.Add(flpCandidatas);
            pnlContenedor.Controls.Add(pnlHeader);

            this.Controls.Add(pnlContenedor);

            // ejemplo vacío por defecto
            SetCandidatas(new List<CandidataItemEst>());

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

        // ============================================================
        // ====================== CARD ================================
        // ============================================================
        private Panel CrearCardCandidata(CandidataItemEst c)
        {
            Panel card = new Panel
            {
                Size = new Size(210, 300),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(0, 0, 18, 18)
            };

            // Foto (contenedor con borde)
            Panel pnlImg = new Panel
            {
                Size = new Size(170, 170),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(240, 242, 245),
            };

            PictureBox pic = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.StretchImage,
                Image = LoadImageCached(c.RutaFotoPrincipal)
            };
            pnlImg.Controls.Add(pic);

            // centrar imagen dentro de card
            pnlImg.Left = (card.Width - pnlImg.Width) / 2;
            pnlImg.Top = 15;

            // Nombre y apellido en dos líneas
            // ===== Nombre =====
            Label lblNombre = new Label
            {
                AutoSize = false,
                Width = card.Width,
                Height = 22,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Arial", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(20, 35, 70),
                Top = pnlImg.Bottom + 10,
                Left = 0,
                Text = c.Nombre
            };

            // ===== Apellido =====
            Label lblApellido = new Label
            {
                AutoSize = false,
                Width = card.Width,
                Height = 22,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Arial", 10, FontStyle.Regular),
                ForeColor = Color.FromArgb(60, 60, 60),
                Top = lblNombre.Bottom + 2,
                Left = 0,
                Text = c.Apellido
            };

            Button btnVer = new Button
            {
                Text = "Ver",
                Font = new Font("Arial", 10, FontStyle.Bold),
                Width = 100,
                Height = 36,
                BackColor = Color.FromArgb(52, 6, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Standard,
                Cursor = Cursors.Hand,
                Top = lblApellido.Bottom + 8
            };
            btnVer.Left = (card.Width - btnVer.Width) / 2;

            // Eventos: botón y también click en foto/card abre perfil
            btnVer.Click += (s, e) => SolicitarVerPerfil?.Invoke(c.CandidataID);
            pic.Click += (s, e) => SolicitarVerPerfil?.Invoke(c.CandidataID);
            pnlImg.Click += (s, e) => SolicitarVerPerfil?.Invoke(c.CandidataID);
            card.Click += (s, e) => SolicitarVerPerfil?.Invoke(c.CandidataID);
            lblNombre.Click += (s, e) => SolicitarVerPerfil?.Invoke(c.CandidataID);

            // Hover suave (se ve pro)
            card.MouseEnter += (s, e) => card.BackColor = Color.AliceBlue;
            card.MouseLeave += (s, e) => card.BackColor = Color.White;

            // Agregar
            card.Controls.Add(pnlImg);
            card.Controls.Add(lblNombre);
            card.Controls.Add(lblApellido);
            card.Controls.Add(btnVer);

            return card;
        }

        private Control CrearCardMensaje(string mensaje)
        {
            Panel p = new Panel
            {
                Size = new Size(500, 80),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(0, 0, 18, 18)
            };

            Label lbl = new Label
            {
                Text = mensaje,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Arial", 11, FontStyle.Bold),
                ForeColor = Color.Gray
            };

            p.Controls.Add(lbl);
            return p;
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
        private void UcEstudianteCandidata_Load(object sender, EventArgs e)
        {

        }
    }
}
