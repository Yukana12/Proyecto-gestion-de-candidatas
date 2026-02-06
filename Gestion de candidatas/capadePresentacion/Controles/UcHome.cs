using CapadeEntidades;
using CapadeNegocios;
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
using System.Windows.Forms.Design;

namespace capadePresentacion.Controles
{
    public partial class UcHome : UserControl
    {
        // ====== EVENTOS ======
        public event Action SolicitarRegistrarCandidata;
        public event Action<int> SolicitarVerCandidata;     // id
        public event Action<int> SolicitarEditarCandidata;  // id

        // ====== CONTROLES BASE ======
        private Panel pnlContenedor;
        private Panel pnlHeader;
        private Label lblTitulo;
        private Label lblPeriodo;

        private Panel pnlAccion;
        private Button btnRegistrar;

        private Panel pnlMetricas;
        private Panel cardCandidatas;
        private Panel cardFotos;
        private Panel cardVotos;

        private Label lblTotalCandidatasValor;
        private Label lblTotalFotosValor;
        private Label lblTotalVotosValor;

        private Panel pnlBody;
        private Panel pnlUltimasCandidatas;
        private Panel pnlUltimasFotos;

        private FlowLayoutPanel flpCandidatas;
        private FlowLayoutPanel flpFotos;

        private bool _layoutCreado = false;

        // ====== Cache imágenes ======
        private static readonly Dictionary<string, Image> _cache = new Dictionary<string, Image>();
        private static readonly object _cacheLock = new object();
        private const string PlaceholderKey = "__placeholder__";

        public UcHome()
        {
            InitializeComponent();

            // ✅ evita duplicados
            this.Load -= UcHome_Load;
            this.Load += UcHome_Load;

            this.Resize -= UcHome_Resize;
            this.Resize += UcHome_Resize;
        }

        private void UcHome_Load(object sender, EventArgs e)
        {
            CargarLayout();
            this.BeginInvoke(new Action(CentrarContenedor));
        }

        private void UcHome_Resize(object sender, EventArgs e)
        {
            CentrarContenedor();
        }

        // ============================================================
        // =============== API PÚBLICA PARA DATOS =====================
        // ============================================================

        public void SetMetricas(int totalCandidatas, int totalFotos, int totalVotos)
        {
            if (!_layoutCreado) CargarLayout();

            lblTotalCandidatasValor.Text = totalCandidatas.ToString();
            lblTotalFotosValor.Text = totalFotos.ToString();
            lblTotalVotosValor.Text = totalVotos.ToString();
        }

        public void SetUltimasCandidatas(List<CandidataItemHome> candidatas)
        {
            if (!_layoutCreado) CargarLayout();

            flpCandidatas.Controls.Clear();

            if (candidatas == null || candidatas.Count == 0)
            {
                flpCandidatas.Controls.Add(CrearCardMensaje("No hay candidatas registradas aún."));
                return;
            }

            foreach (var c in candidatas)
                flpCandidatas.Controls.Add(CrearItemCandidata(c));
        }

        public void SetUltimasFotos(List<string> rutasFotos)
        {
            if (!_layoutCreado) CargarLayout();

            flpFotos.Controls.Clear();

            if (rutasFotos == null || rutasFotos.Count == 0)
            {
                flpFotos.Controls.Add(CrearCardMensaje("No hay fotos recientes."));
                return;
            }

            foreach (var ruta in rutasFotos)
                flpFotos.Controls.Add(CrearMiniFoto(ruta));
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

            // Contenedor (centrado)
            pnlContenedor = new Panel();
            pnlContenedor.Size = new Size(960, 650);
            pnlContenedor.BackColor = Color.White;
            pnlContenedor.Anchor = AnchorStyles.None;

            // Header
            pnlHeader = new Panel();
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 90;
            pnlHeader.BackColor = Color.White;
            pnlHeader.Padding = new Padding(18, 14, 18, 10);

            lblTitulo = new Label();
            lblTitulo.Text = "INICIO";
            lblTitulo.Font = new Font("Arial", 16, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(20, 35, 70);
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(0, 0);

            lblPeriodo = new Label();
            lblPeriodo.Text = "Elección de reinas — Periodo 2024-2025";
            lblPeriodo.Font = new Font("Arial", 10, FontStyle.Italic);
            lblPeriodo.ForeColor = Color.Gray;
            lblPeriodo.AutoSize = true;
            lblPeriodo.Location = new Point(0, 36);

            pnlHeader.Controls.Add(lblTitulo);
            pnlHeader.Controls.Add(lblPeriodo);

            // Acción principal
            pnlAccion = new Panel();
            pnlAccion.Dock = DockStyle.Top;
            pnlAccion.Height = 85;
            pnlAccion.BackColor = Color.White;
            pnlAccion.Padding = new Padding(18, 10, 18, 10);

            btnRegistrar = new Button();
            btnRegistrar.Text = "+ Registrar candidata";
            btnRegistrar.Font = new Font("Arial", 11, FontStyle.Bold);
            btnRegistrar.BackColor = Color.FromArgb(52, 6, 219);
            btnRegistrar.ForeColor = Color.White;
            btnRegistrar.FlatStyle = FlatStyle.Flat;
            btnRegistrar.FlatAppearance.BorderSize = 0;
            btnRegistrar.Cursor = Cursors.Hand;
            btnRegistrar.Height = 55;
            btnRegistrar.Width = 360;
            btnRegistrar.Anchor = AnchorStyles.Top;
            btnRegistrar.Click += BtnRegistrar_Click;

            pnlAccion.Controls.Add(btnRegistrar);

            // ✅ eventos de resize con método
            pnlAccion.Resize -= PnlAccion_Resize;
            pnlAccion.Resize += PnlAccion_Resize;

            // Métricas
            pnlMetricas = new Panel();
            pnlMetricas.Dock = DockStyle.Top;
            pnlMetricas.Height = 110;
            pnlMetricas.BackColor = Color.White;
            pnlMetricas.Padding = new Padding(18, 8, 18, 8);

            cardCandidatas = CrearCardMetrica("Total candidatas", out lblTotalCandidatasValor);
            cardFotos = CrearCardMetrica("Total fotos", out lblTotalFotosValor);
            cardVotos = CrearCardMetrica("Votos emitidos", out lblTotalVotosValor);

            pnlMetricas.Controls.Add(cardCandidatas);
            pnlMetricas.Controls.Add(cardFotos);
            pnlMetricas.Controls.Add(cardVotos);

            pnlMetricas.Resize -= PnlMetricas_Resize;
            pnlMetricas.Resize += PnlMetricas_Resize;

            // Body
            pnlBody = new Panel();
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.BackColor = Color.White;
            pnlBody.Padding = new Padding(18, 10, 18, 18);

            pnlUltimasCandidatas = new Panel();
            pnlUltimasCandidatas.BackColor = Color.White;
            pnlUltimasCandidatas.BorderStyle = BorderStyle.FixedSingle;

            pnlUltimasFotos = new Panel();
            pnlUltimasFotos.BackColor = Color.White;
            pnlUltimasFotos.BorderStyle = BorderStyle.FixedSingle;

            var lblSecCandidatas = new Label
            {
                Text = "Últimas candidatas registradas",
                Dock = DockStyle.Top,
                Height = 35,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Arial", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(20, 35, 70),
                Padding = new Padding(10, 8, 10, 0)
            };

            flpCandidatas = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.White,
                WrapContents = false,
                FlowDirection = FlowDirection.TopDown,
                Padding = new Padding(10)
            };

            pnlUltimasCandidatas.Controls.Add(flpCandidatas);
            pnlUltimasCandidatas.Controls.Add(lblSecCandidatas);

            var lblSecFotos = new Label
            {
                Text = "Últimas fotos subidas",
                Dock = DockStyle.Top,
                Height = 35,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Arial", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(20, 35, 70),
                Padding = new Padding(10, 8, 10, 0)
            };

            flpFotos = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.White,
                WrapContents = true,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(10)
            };

            pnlUltimasFotos.Controls.Add(flpFotos);
            pnlUltimasFotos.Controls.Add(lblSecFotos);

            pnlBody.Controls.Add(pnlUltimasCandidatas);
            pnlBody.Controls.Add(pnlUltimasFotos);

            pnlBody.Resize -= PnlBody_Resize;
            pnlBody.Resize += PnlBody_Resize;

            // Armar contenedor
            pnlContenedor.Controls.Add(pnlBody);
            pnlContenedor.Controls.Add(pnlMetricas);
            pnlContenedor.Controls.Add(pnlAccion);
            pnlContenedor.Controls.Add(pnlHeader);

            this.Controls.Add(pnlContenedor);

            // Defaults
            SetMetricas(0, 0, 0);
            SetUltimasCandidatas(new List<CandidataItemHome>());
            SetUltimasFotos(new List<string>());

            // layouts iniciales
            PnlAccion_Resize(pnlAccion, EventArgs.Empty);
            PnlMetricas_Resize(pnlMetricas, EventArgs.Empty);
            PnlBody_Resize(pnlBody, EventArgs.Empty);

            CentrarContenedor();
        }

        private void BtnRegistrar_Click(object sender, EventArgs e)
        {
            SolicitarRegistrarCandidata?.Invoke();
        }

        private void PnlAccion_Resize(object sender, EventArgs e)
        {
            if (pnlAccion == null || btnRegistrar == null) return;

            btnRegistrar.Left = (pnlAccion.ClientSize.Width - btnRegistrar.Width) / 2;
            btnRegistrar.Top = (pnlAccion.ClientSize.Height - btnRegistrar.Height) / 2;
        }

        private void PnlMetricas_Resize(object sender, EventArgs e)
        {
            if (pnlMetricas == null || cardCandidatas == null || cardFotos == null || cardVotos == null) return;

            int gap = 14;
            int totalGap = gap * 2;
            int cardW = (pnlMetricas.ClientSize.Width - totalGap) / 3;
            int cardH = 90;

            cardCandidatas.Size = new Size(cardW, cardH);
            cardFotos.Size = new Size(cardW, cardH);
            cardVotos.Size = new Size(cardW, cardH);

            cardCandidatas.Location = new Point(0, 0);
            cardFotos.Location = new Point(cardW + gap, 0);
            cardVotos.Location = new Point((cardW + gap) * 2, 0);
        }

        private void PnlBody_Resize(object sender, EventArgs e)
        {
            if (pnlBody == null || pnlUltimasCandidatas == null || pnlUltimasFotos == null) return;

            int gap = 14;
            int half = (pnlBody.ClientSize.Width - gap) / 2;

            pnlUltimasCandidatas.Location = new Point(0, 0);
            pnlUltimasCandidatas.Size = new Size(half, pnlBody.ClientSize.Height);

            pnlUltimasFotos.Location = new Point(half + gap, 0);
            pnlUltimasFotos.Size = new Size(half, pnlBody.ClientSize.Height);
        }

        private void CentrarContenedor()
        {
            if (pnlContenedor == null || this.Parent == null) return;

            Rectangle area = this.Parent.DisplayRectangle;
            pnlContenedor.Left = area.Left + Math.Max(0, (area.Width - pnlContenedor.Width) / 2);

            int offsetTop = 10;
            pnlContenedor.Top = area.Top + offsetTop + Math.Max(0, (area.Height - pnlContenedor.Height) / 2);
        }

        // ===================== UI HELPERS ===========================

        private Panel CrearCardMetrica(string titulo, out Label lblValor)
        {
            Panel card = new Panel();
            card.BackColor = Color.White;
            card.BorderStyle = BorderStyle.FixedSingle;
            card.Padding = new Padding(12, 10, 12, 10);

            Label lblTituloLocal = new Label();
            lblTituloLocal.Text = titulo;
            lblTituloLocal.Font = new Font("Arial", 9, FontStyle.Regular);
            lblTituloLocal.ForeColor = Color.Gray;
            lblTituloLocal.Dock = DockStyle.Top;
            lblTituloLocal.Height = 20;

            lblValor = new Label();
            lblValor.Text = "0";
            lblValor.Font = new Font("Arial", 18, FontStyle.Bold);
            lblValor.ForeColor = Color.FromArgb(52, 6, 219);
            lblValor.Dock = DockStyle.Fill;
            lblValor.TextAlign = ContentAlignment.MiddleLeft;

            card.Controls.Add(lblValor);
            card.Controls.Add(lblTituloLocal);

            return card;
        }

        private Control CrearItemCandidata(CandidataItemHome c)
        {
            Panel item = new Panel();
            item.Height = 60;
            item.Width = flpCandidatas.ClientSize.Width - 30;
            item.BackColor = Color.White;
            item.Margin = new Padding(0, 0, 0, 10);
            item.BorderStyle = BorderStyle.FixedSingle;

            Label lbl = new Label();
            lbl.Text = $"{c.NombreCompleto}\n{c.Subtitulo}";
            lbl.Font = new Font("Arial", 9, FontStyle.Regular);
            lbl.ForeColor = Color.FromArgb(35, 35, 35);
            lbl.AutoSize = false;
            lbl.Location = new Point(10, 8);
            lbl.Size = new Size(260, 44);

            Button btnVer = new Button();
            btnVer.Text = "Ver";
            btnVer.Width = 60;
            btnVer.Height = 32;
            btnVer.BackColor = Color.White;
            btnVer.Cursor = Cursors.Hand;
            btnVer.FlatStyle = FlatStyle.Flat;
            btnVer.FlatAppearance.BorderSize = 1;

            Button btnEditar = new Button();
            btnEditar.Text = "Editar";
            btnEditar.Width = 70;
            btnEditar.Height = 32;
            btnEditar.BackColor = Color.White;
            btnEditar.Cursor = Cursors.Hand;
            btnEditar.FlatStyle = FlatStyle.Flat;
            btnEditar.FlatAppearance.BorderSize = 1;

            btnVer.Click += (s, e) => SolicitarVerCandidata?.Invoke(c.IdCandidata);
            btnEditar.Click += (s, e) => SolicitarEditarCandidata?.Invoke(c.IdCandidata);

            item.Controls.Add(lbl);
            item.Controls.Add(btnVer);
            item.Controls.Add(btnEditar);

            item.Resize += (s, e) =>
            {
                int rightPadding = 10;
                btnEditar.Left = item.ClientSize.Width - btnEditar.Width - rightPadding;
                btnEditar.Top = (item.ClientSize.Height - btnEditar.Height) / 2;

                btnVer.Left = btnEditar.Left - btnVer.Width - 8;
                btnVer.Top = (item.ClientSize.Height - btnVer.Height) / 2;

                int lblW = Math.Max(150, btnVer.Left - 15);
                lbl.Width = lblW;
            };

            item.Cursor = Cursors.Hand;
            item.Click += (s, e) => SolicitarVerCandidata?.Invoke(c.IdCandidata);
            lbl.Click += (s, e) => SolicitarVerCandidata?.Invoke(c.IdCandidata);

            return item;
        }

        private Control CrearMiniFoto(string ruta)
        {
            Panel p = new Panel();
            p.Width = 95;
            p.Height = 95;
            p.BackColor = Color.White;
            p.Margin = new Padding(0, 0, 10, 10);
            p.BorderStyle = BorderStyle.FixedSingle;

            PictureBox pic = new PictureBox();
            pic.Dock = DockStyle.Fill;
            pic.SizeMode = PictureBoxSizeMode.StretchImage;
            pic.Image = LoadImageCached(ruta);

            p.Controls.Add(pic);
            return p;
        }

        private Control CrearCardMensaje(string mensaje)
        {
            Panel p = new Panel();
            p.Width = 380;
            p.Height = 70;
            p.BackColor = Color.White;
            p.BorderStyle = BorderStyle.FixedSingle;
            p.Margin = new Padding(0, 0, 0, 10);

            Label lbl = new Label();
            lbl.Text = mensaje;
            lbl.Dock = DockStyle.Fill;
            lbl.TextAlign = ContentAlignment.MiddleCenter;
            lbl.Font = new Font("Arial", 10, FontStyle.Bold);
            lbl.ForeColor = Color.Gray;

            p.Controls.Add(lbl);
            return p;
        }

        // ================== IMAGEN SAFE + CACHE =====================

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

                var bmp = new Bitmap(95, 95);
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
    }
    public class CandidataItemHome
    {
        public int IdCandidata { get; set; }
        public string NombreCompleto { get; set; } = "";
        public string Subtitulo { get; set; } = "";
    }
}

