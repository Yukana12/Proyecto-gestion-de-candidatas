using CapadeEntidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace capadePresentacion.Controles
{
    public partial class UcEstudianteVotarReina : UserControl
    {

        private Panel pnlContenedor;
        private Panel pnlHeader;
        private Button btnAtras;
        private Label lblTitulo;
        private Label lblSubtitulo;

        TableLayoutPanel tlpContenido;
        private FlowLayoutPanel flpCandidatasReina;

        private bool layoutCreado = false;
        private bool _yaVoto = false;    
        private static readonly Dictionary<string, Image> _cache = new Dictionary<string, Image>();
        private static readonly object _cacheLock = new object();
        private const string PlaceholderKey = "__placeholder__";

        public event Action SolicitarAtras;
        public event Action<int> SolicitarVotar; // id candidata

        public UcEstudianteVotarReina()
        {
            InitializeComponent();
            this.Load += (s, e) => ConstruirLayout();
            this.Resize += (s, e) => CentrarContenedor();
        }
        public void SetCandidatas(List<CandidataItemEst> candidatas)
        {
            if (!layoutCreado) ConstruirLayout();
            flpCandidatasReina.Controls.Clear();
            if (candidatas == null || candidatas.Count == 0)
            {
                flpCandidatasReina.Controls.Add(CrearCardMensaje("No hay candidatas disponibles para votar."));
                return;
            }
            foreach (var candidata in candidatas)
            {
                flpCandidatasReina.Controls.Add(CrearTarjetas(candidata));
            }
        }
        public void SetEstadoVoto(bool yaVoto)
        {
            _yaVoto = yaVoto;
            if(!layoutCreado) ConstruirLayout();

            // si ya esta registrado el voto, deshabilitar botones de votar
            foreach (Control tarjeta in flpCandidatasReina.Controls)
            {
                var btn = tarjeta.Controls.OfType<Button>().FirstOrDefault(b => b.Text == "Votar" || b.Text == "Votado");
                if(btn != null)
                    AplicarEstadoBotonVotar(btn);
            }
        }
        private void AplicarEstadoBotonVotar(Button btn)
        {
            if (_yaVoto)
            {
                btn.Text = "Votado";
                btn.Enabled = false;
                btn.BackColor = Color.Gainsboro;
                btn.ForeColor = Color.DimGray;
                btn.Cursor = Cursors.Default;
            }
            else
            {
                btn.Text = "Votar";
                btn.BackColor = Color.FromArgb(52, 6, 219);
                btn.Enabled = true;
                btn.ForeColor = Color.White;
                btn.Cursor = Cursors.Hand;
            }
        }
        /// <summary>
        /// layout de la pantalla
        /// </summary>
        private void ConstruirLayout()
        {
            if (layoutCreado) return;
            layoutCreado = true;

            this.Controls.Clear();
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.WhiteSmoke;

            pnlContenedor = new Panel
            {
                Anchor = AnchorStyles.None,
                BackColor = Color.White,
                Size = new Size(1000, 700)
            };

            pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 100,
                BackColor = Color.White,
               // Padding = new Padding(28, 14, 18, 10)
            };
            tlpContenido = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(20),
                RowCount = 2,
                ColumnCount = 2
            };
            tlpContenido.Controls.Clear();
            tlpContenido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tlpContenido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

            for (int i = 0; i < 2; i++)
            {
                tlpContenido.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            }
            btnAtras = new Button
            {
                Text = "Atrás",
                Font = new Font("Arial", 10, FontStyle.Bold, GraphicsUnit.Point),
                Size = new Size(90, 40),
                BackColor = Color.FromArgb(220, 220, 220),
                FlatStyle = FlatStyle.Standard,
                ForeColor = Color.FromArgb(20, 20, 20),
                Anchor = AnchorStyles.Left | AnchorStyles.Top,
            };
            btnAtras.Click += (s, e) => SolicitarAtras?.Invoke();
            lblTitulo = new Label
            {
                Text = "Votación de Reina Estudiantil",
                Dock = DockStyle.Fill,
                Font = new Font("Arial", 12, FontStyle.Bold, GraphicsUnit.Point),
                //Anchor = AnchorStyles.Left,
                TextAlign = ContentAlignment.TopLeft
            };
            lblSubtitulo = new Label
            {
                Text = "Seleccione su candidata favorita, solo vota 1 vez.",
                Dock = DockStyle.Fill,
                Font = new Font("Arial", 10, FontStyle.Regular, GraphicsUnit.Point),
                //Anchor = AnchorStyles.Left,
                Margin = new Padding(10, 5, 0, 0),
                TextAlign = ContentAlignment.MiddleCenter,
            };
            tlpContenido.Controls.Add(btnAtras, 0, 0);
            tlpContenido.Controls.Add(lblTitulo, 1, 0);
            tlpContenido.Controls.Add(lblSubtitulo, 0, 1);
            tlpContenido.SetColumnSpan(lblSubtitulo, 2);

            pnlHeader.Controls.Add(tlpContenido);

            //listado de candidatas
            flpCandidatasReina = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(20),
                BackColor = Color.White,
                WrapContents = true,
                FlowDirection = FlowDirection.LeftToRight,
                AutoScrollMargin = new Size(10, 10)
            };
            pnlContenedor.Controls.Add(flpCandidatasReina);
            pnlContenedor.Controls.Add(pnlHeader);
            this.Controls.Add(pnlContenedor);

            SetCandidatas(new List<CandidataItemEst>());
            CentrarContenedor(); 

        }
        private void CentrarContenedor()
        {
            if (pnlContenedor == null || this.Parent == null) return; 
            Rectangle area = this.Parent.DisplayRectangle;
            pnlContenedor.Left  = area.Left + Math.Max(0, (area.Width - pnlContenedor.Width) / 2);

            int marginTop = 20;
            pnlContenedor.Top = area.Top +  marginTop + Math.Max(0, (area.Height - pnlContenedor.Height) / 2);
        }

        ///-------------------------------
        ///--------- TARJETAS -------------
        ///-------------------------------
        
        private Panel CrearTarjetas(CandidataItemEst candidata)
        {
            Panel tarjeta = new Panel
            {
                Size = new Size(210, 300),
                BackColor = Color.White,
                Margin = new Padding(10),
                BorderStyle = BorderStyle.FixedSingle,
            };
            Panel pnlImagen = new Panel
            {
                Size = new Size(170, 170),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(240, 242, 245),
            };
            PictureBox pbFoto = new PictureBox
            {
                SizeMode = PictureBoxSizeMode.StretchImage,
                Dock = DockStyle.Fill,
               Image = LoadImageCached(candidata.RutaFotoPrincipal)
            };
            pnlImagen.Controls.Add(pbFoto);
            //centrar imagen
            pnlImagen.Left = (tarjeta.Width - pnlImagen.Width) / 2;
            pnlImagen.Top = 15;

            // Nombre y apellido en dos líneas
            // ===== Nombre =====
            Label lblNombre = new Label
            {
                AutoSize = false,
                Width = tarjeta.Width,
                Height = 22,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Arial", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(20, 35, 70),
                Top = pnlImagen.Bottom + 10,
                Left = 0,
                Text = candidata.Nombre
            };

            // ===== Apellido =====
            Label lblApellido = new Label
            {
                AutoSize = false,
                Width = tarjeta.Width,
                Height = 22,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Arial", 10, FontStyle.Regular),
                ForeColor = Color.FromArgb(60, 60, 60),
                Top = lblNombre.Bottom + 2,
                Left = 0,
                Text = candidata.Apellido
            };
            Button btnVotar = new Button
            {
                Text = "Votar",
                Font = new Font("Arial", 10, FontStyle.Bold),
                Width = 100,
                Height = 36,
                BackColor = Color.FromArgb(52, 6, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Standard,
                Cursor = Cursors.Hand,
                Top = lblApellido.Bottom + 8
            };
            btnVotar.Left = (tarjeta.Width - btnVotar.Width) / 2;
            btnVotar.Click += (s, e) =>
            {
                SolicitarVotar?.Invoke(candidata.CandidataID);
            };
            AplicarEstadoBotonVotar(btnVotar);
            // efectos hover tarjeta
            tarjeta.MouseEnter += (s, e) => tarjeta.BackColor = Color.AliceBlue;
            tarjeta.MouseLeave += (s, e) => tarjeta.BackColor = Color.White;

            /// agregar controles a la tarjeta
            /// 
            tarjeta.Controls.Add(pnlImagen);
            tarjeta.Controls.Add(lblNombre);
            tarjeta.Controls.Add(lblApellido);  
            tarjeta.Controls.Add(btnVotar);

            return tarjeta; 
        }
        private Panel CrearCardMensaje(string mensaje)
        {
            Panel tarjeta = new Panel
            {
                Size = new Size(500, 80),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(0, 0, 18, 18)
            };
            Label lblMensaje = new Label
            {

                Text = mensaje,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Arial", 11, FontStyle.Bold),
                ForeColor = Color.Gray
            };
            tarjeta.Controls.Add(lblMensaje);
            return tarjeta;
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
        private void UcEstudianteVotarReina_Load(object sender, EventArgs e)
        {

        }
    }
}
