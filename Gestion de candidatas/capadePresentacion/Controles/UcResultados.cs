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
using static CapadeEntidades.DignidadCandidata;

namespace capadePresentacion.Controles
{

    public partial class UcResultados : UserControl
    {

        // ===== EVENTOS =====
        public event Action SolicitarDescargarPDF;
        public event Action SolicitarImprimir;
        public event Action<Dignidad> SolicitarCambiarTabla;

        // ====== Cache imágenes ======
        private static readonly Dictionary<string, Image> _cache = new Dictionary<string, Image>();
        private static readonly object _cacheLock = new object();
        private const string PlaceholderKey = "__placeholder__";

        // ===== CONTROLES =====
        private Panel pnlContenedor;
        private Label lblTitulo;
        private Label lblEstado;

        private Panel pnlCards;
        private Panel cardReina;
        private Panel cardFotogenia;

        private LinkLabel lnkReina;
        private LinkLabel lnkFotogenia;

        private Panel pnlTabla;
        private DataGridView dgvResultados;

        private Button btnPdf;

        private PictureBox picReina;
        private Label lblReinaNombre;
        private Label lblReinaVotos;
        private Label lblReinaPorcentaje;

        private PictureBox picFotogenia;
        private Label lblFotoNombre;
        private Label lblFotoVotos;
        private Label lblFotoPorcentaje;

        private bool _layoutCreado = false;

        public UcResultados()
        {
            InitializeComponent();
            CargarLayout();
        }

        // =====================================================
        // ================== LAYOUT ===========================
        // =====================================================
        private void CargarLayout()
        {
            if (_layoutCreado) return;
            _layoutCreado = true;

            this.Dock = DockStyle.Fill;
            this.BackColor = Color.WhiteSmoke;
            this.Controls.Clear();

            pnlContenedor = new Panel
            {
                Size = new Size(900, 650),
                BackColor = Color.White,
                Anchor = AnchorStyles.None
            };

            // ---------- HEADER ----------
            lblTitulo = new Label
            {
                Text = "RESULTADOS – Elección 2025–2026",
                Font = new Font("Arial", 14, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 20)
            };

            lblEstado = new Label
            {
                Text = "Estado: Votación cerrada",
                Font = new Font("Arial", 10, FontStyle.Italic),
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(20, 50)
            };

            // ---------- CARDS ----------
            pnlCards = new Panel
            {
                Location = new Point(20, 90),
                Size = new Size(860, 255),
                Margin = new Padding(0, 100, 0, 0),
            };

            cardReina = CrearCardResultado("👑 REINA", out picReina, out lblReinaNombre, out lblReinaVotos, out lblReinaPorcentaje);

            cardFotogenia = CrearCardResultado("📸 FOTOGENIA", out picFotogenia, out lblFotoNombre, out lblFotoVotos, out lblFotoPorcentaje);


            pnlCards.Controls.Add(cardReina);
            pnlCards.Controls.Add(cardFotogenia);
            cardReina.Location = new Point(220, 0);
            cardFotogenia.Location = new Point(460, 0);


            // ---------- LINKS ----------
            lnkReina = new LinkLabel
            {
                Text = "Resultados Reina",
                Location = new Point(280, 380),
                AutoSize = true
            };
            lnkReina.Click += (s, e) => SolicitarCambiarTabla?.Invoke(Dignidad.Reina);

            lnkFotogenia = new LinkLabel
            {
                Text = "Resultados Fotogenia",
                Location = new Point(500, 380),
                AutoSize = true
            };
            lnkFotogenia.Click += (s, e) => SolicitarCambiarTabla?.Invoke(Dignidad.Fotogenia);

            // ---------- TABLA ----------
            pnlTabla = new Panel
            {
                Location = new Point(200, 410),
                Size = new Size(500, 140),
                BorderStyle = BorderStyle.FixedSingle
            };

            dgvResultados = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            pnlTabla.Controls.Add(dgvResultados);

            // ---------- BOTONES ----------
            btnPdf = new Button
            {
                Text = "Descargar PDF",
                Location = new Point(400, 590),
                Font = new Font("Arial", 10, FontStyle.Bold),
                Height = 50,
                Width = 140,
                BackColor = Color.FromArgb(52, 6, 219),
                ForeColor = Color.White
            }; 
            btnPdf.Click += (s, e) => SolicitarDescargarPDF?.Invoke();
            // ---------- ADD ----------
            pnlContenedor.Controls.AddRange(new Control[]
            {
            lblTitulo, lblEstado, pnlCards,
            lnkReina, lnkFotogenia,
            pnlTabla, btnPdf
            });

            this.Controls.Add(pnlContenedor);

            this.Resize += (s, e) => Centrar();
            Centrar();
        }

        private void Centrar()
        {
            if (pnlContenedor == null || this.Parent == null) return;

            Rectangle area = this.Parent.DisplayRectangle;
            pnlContenedor.Left = area.Left + Math.Max(0, (area.Width - pnlContenedor.Width) / 2);

            int offsetTop = 20;
            pnlContenedor.Top = area.Top + offsetTop + Math.Max(0, (area.Height - pnlContenedor.Height) / 2); 
        }

        // =====================================================
        // ================== API PÚBLICA ======================
        // =====================================================
        public void CargarTabla(DataTable tabla)
        {
            dgvResultados.DataSource = tabla;
        }

        // =====================================================
        // ================== UI HELPERS =======================
        // =====================================================
        private Panel CrearCardResultado(string titulo, out PictureBox picFoto, out Label lblNombreValor,
                            out Label lblVotosValor, out Label lblPorcentajeValor)
        {
            Panel p = new Panel
            {
                Size = new Size(200, 250),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White
            };

            // ===== TÍTULO =====
            Label lbl = new Label
            {
                Text = titulo,
                Dock = DockStyle.Top,
                Height = 30,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Arial", 10, FontStyle.Bold)
            };

            // ===== CONTENEDOR IMAGEN =====
            Panel pnlImg = new Panel
            {
                Size = new Size(120, 120),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.LightGray
            };

            picFoto = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.StretchImage
            };

            pnlImg.Controls.Add(picFoto);

            // centrar imagen
            pnlImg.Left = (p.Width - pnlImg.Width) / 2;
            pnlImg.Top = 40;

            // ===== INFO =====
            // Etiquetas fijas
            Label lblNom = new Label { Text = "Nombres:", AutoSize = true, Font = new Font("Arial", 8, FontStyle.Bold) };
            Label lblVot = new Label { Text = "Votos:", AutoSize = true, Font = new Font("Arial", 8, FontStyle.Bold) };
            Label lblPor = new Label { Text = "Porcentaje:", AutoSize = true, Font = new Font("Arial", 8, FontStyle.Bold) };

            // Valores dinámicos
            lblNombreValor = new Label { Text = "-", AutoSize = true, Font = new Font("Arial", 8, FontStyle.Regular) };
            lblVotosValor = new Label { Text = "-", AutoSize = true, Font = new Font("Arial", 8, FontStyle.Regular) };
            lblPorcentajeValor = new Label { Text = "-", AutoSize = true, Font = new Font("Arial", 8, FontStyle.Regular) };

            Panel pnlInfo = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 70,
                Padding = new Padding(10, 6, 10, 6)
            };

            // posiciones tipo “formulario”
            lblNom.Location = new Point(8, 6);
            lblNombreValor.Location = new Point(70, 6);

            lblVot.Location = new Point(8, 26);
            lblVotosValor.Location = new Point(70, 26);

            lblPor.Location = new Point(8, 46);
            lblPorcentajeValor.Location = new Point(85, 46);

            pnlInfo.Controls.AddRange(new Control[]
            {
                lblNom, lblNombreValor,
                lblVot, lblVotosValor,
                lblPor, lblPorcentajeValor
            });

            p.Controls.Add(pnlInfo);
            p.Controls.Add(pnlImg);
            p.Controls.Add(lbl);

            return p;
        }
        public void SetResultadoReina(string nombre, int votos, double porcentaje, string rutaFoto)
        {
            lblReinaNombre.Text = nombre;
            lblReinaVotos.Text = votos.ToString();
            lblReinaPorcentaje.Text = $"{porcentaje:0.##}%";
            picReina.Image = LoadImageCached(rutaFoto);
        }

        public void SetResultadoFotogenia(string nombre, int votos, double porcentaje, string rutaFoto)
        {
            lblFotoNombre.Text = nombre;
            lblFotoVotos.Text = votos.ToString();
            lblFotoPorcentaje.Text = $"{porcentaje:0.##}%";
            picFotogenia.Image = LoadImageCached(rutaFoto);
        }

        public void SetTabla(List<ResultadoDignidad> lista)
        {
            dgvResultados.AutoGenerateColumns = true;
            dgvResultados.DataSource = null;
            dgvResultados.DataSource = lista;

            // mejoras visuales
            dgvResultados.RowHeadersVisible = false;
            dgvResultados.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvResultados.MultiSelect = false;
            dgvResultados.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // opcional: ocultar RutaFoto si no quieres verla
            if (dgvResultados.Columns["RutaFoto"] != null)
                dgvResultados.Columns["RutaFoto"].Visible = false;

            // opcional: nombres bonitos
            if (dgvResultados.Columns["CandidataID"] != null)
                dgvResultados.Columns["CandidataID"].HeaderText = "ID";
            if (dgvResultados.Columns["NombreCompleto"] != null)
                dgvResultados.Columns["NombreCompleto"].HeaderText = "Candidata";
            if (dgvResultados.Columns["Votos"] != null)
                dgvResultados.Columns["Votos"].HeaderText = "Votos";
            if (dgvResultados.Columns["Porcentaje"] != null)
                dgvResultados.Columns["Porcentaje"].HeaderText = "%";
        }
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
                    using (var fs = File.OpenRead(path))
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

                var bmp = new Bitmap(120, 120);
                using (var g = Graphics.FromImage(bmp))
                {
                    g.Clear(Color.LightGray);
                    using (var pen = new Pen(Color.Gray))
                        g.DrawRectangle(pen, 0, 0, bmp.Width - 1, bmp.Height - 1);

                    using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                    {
                        g.DrawString("Foto", new Font("Arial", 10, FontStyle.Bold),
                            Brushes.DarkGray, new RectangleF(0, 0, bmp.Width, bmp.Height), sf);
                    }
                }

                _cache[PlaceholderKey] = bmp;
                return bmp;
            }
        }
        private void UcResultados_Load(object sender, EventArgs e)
        {

        }
    }
}
