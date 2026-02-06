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

namespace capadePresentacion.Controles
{
    public partial class UcGaleriaC : UserControl
    {
        public bool MostrarBotonSubirFoto { get; set; } = true;
        // ===== Eventos para navegación =====
        public event Action SolicitarAtras;
        public event Action<int, string> SolicitarSubirFoto; // (albumID, titulo)
        public event Action<int, string> SolicitarComentarFoto; 

        // ===== Estado =====
        private int _albumID = 0;
        private string _titulo;

        private bool _layoutCreado = false;

        // ===== Controles =====
        private Panel pnlContenedor;
        private Panel pnlTop;
        private FlowLayoutPanel flpFotos;

        private Button btnAtras;
        private Button btnSubirFoto;
        private Label lblTitulo;

        // ===== Cache de imágenes =====
        private static readonly Dictionary<string, Image> _cache = new Dictionary<string, Image>();
        private static readonly object _cacheLock = new object();
        private const string PlaceholderKey = "__placeholder__";

        public UcGaleriaC()
        {
            InitializeComponent();
            this.Load += UcGaleriaNuevo_Load;
            this.Resize += (s, e) => CentrarPanel();
        }

        // ===== API pública =====
        public void AbrirAlbumPersonal(int albumID, string titulo)
        {
            _albumID = albumID;
            _titulo = titulo ?? "";

            if (!_layoutCreado) CargarLayout();

            lblTitulo.Text = string.IsNullOrWhiteSpace(_titulo) ? "Galería" : _titulo;

            // SIEMPRE recargar fotos al abrir
            CargarFotosDeAlbumPersonal(_albumID);
        }

        // ===== Layout =====
        private void UcGaleriaNuevo_Load(object sender, EventArgs e)
        {
            CargarLayout();
            this.BeginInvoke(new Action(() => CentrarPanel()));
        }

        private void CargarLayout()
        {
            if (_layoutCreado) return;
            _layoutCreado = true;

            this.Controls.Clear();
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.WhiteSmoke;

            pnlContenedor = new Panel();
            pnlContenedor.Size = new Size(950, 700);
            pnlContenedor.BackColor = Color.White;
            pnlContenedor.Anchor = AnchorStyles.None;
            pnlContenedor.Padding = new Padding(0, 30, 0, 0);

            // ===== Panel Top =====
            pnlTop = new Panel();
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Height = 70;
            pnlTop.BackColor = Color.White;
            pnlTop.Padding = new Padding(12, 12, 12, 12);

            // TableLayout para esquinas + centro (robusto)
            var tlp = new TableLayoutPanel();
            tlp.Dock = DockStyle.Fill;
            tlp.RowCount = 1;
            tlp.ColumnCount = 3;
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33f));
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34f));
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33f));

            btnAtras = new Button();
            btnAtras.Text = "Atrás";
            btnAtras.Font = new Font("Arial", 10, FontStyle.Bold); 
            btnAtras.Width = 90;
            btnAtras.Height = 36;
            btnAtras.BackColor = Color.FromArgb(220, 220, 220);
            btnAtras.ForeColor = Color.FromArgb(20, 20, 20); 
            btnAtras.Anchor = AnchorStyles.Left;
            btnAtras.Cursor = Cursors.Hand;
            btnAtras.FlatStyle = FlatStyle.Flat;
            btnAtras.FlatAppearance.BorderSize = 1;
            btnAtras.Click += (s, e) => SolicitarAtras?.Invoke();

            lblTitulo = new Label();
            lblTitulo.Text = "Galería";
            lblTitulo.Dock = DockStyle.Fill;
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            lblTitulo.Font = new Font("Arial", 12, FontStyle.Bold);
            lblTitulo.ForeColor = Color.DarkSlateBlue;

            btnSubirFoto = new Button();
            btnSubirFoto.Text = "Subir foto";
            btnSubirFoto.Font = new Font("Arial", 10, FontStyle.Bold); 
            btnSubirFoto.Width = 110;
            btnSubirFoto.Height = 36;
            btnSubirFoto.BackColor = Color.FromArgb(52, 6, 219);
            btnSubirFoto.ForeColor = Color.White; 
            btnSubirFoto.Anchor = AnchorStyles.Right;
            btnSubirFoto.Cursor = Cursors.Hand;
            btnSubirFoto.FlatStyle = FlatStyle.Flat;
            btnSubirFoto.FlatAppearance.BorderSize = 1;
            btnSubirFoto.Click += (s, e) => SolicitarSubirFoto?.Invoke(_albumID, _titulo);
            btnSubirFoto.Visible = MostrarBotonSubirFoto;
            btnSubirFoto.Enabled = MostrarBotonSubirFoto;
            if (!MostrarBotonSubirFoto)
            {
                // si no hay botón a la derecha, el título se ve más centrado visualmente
                // (no es obligatorio, pero queda más bonito)
                tlp.ColumnStyles[2].Width = 5f;   // achica columna derecha
                tlp.ColumnStyles[1].Width = 62f;  // agranda centro
                tlp.ColumnStyles[0].Width = 33f;  // deja izquierda igual
            }

            tlp.Controls.Add(btnAtras, 0, 0);
            tlp.Controls.Add(lblTitulo, 1, 0);
            tlp.Controls.Add(btnSubirFoto, 2, 0);

            pnlTop.Controls.Add(tlp);

            // ===== FLP fotos =====
            flpFotos = new FlowLayoutPanel();
            flpFotos.Dock = DockStyle.Fill;
            flpFotos.BackColor = Color.White;
            flpFotos.AutoScroll = true;
            flpFotos.WrapContents = true;
            flpFotos.FlowDirection = FlowDirection.LeftToRight;
            flpFotos.Padding = new Padding(12);
            flpFotos.AutoScrollMargin = new Size(10, 10);

            pnlContenedor.Controls.Add(flpFotos);
            pnlContenedor.Controls.Add(pnlTop);

            this.Controls.Add(pnlContenedor);
            if (_albumID > 0)
            {
                CargarFotosDeAlbumPersonal(_albumID);
            }
            else
            {
                //CargarCandidatas();
            }
        }

        private void CentrarPanel()
        {
            if (pnlContenedor == null || this.Parent == null) return;

            Rectangle area = this.Parent.DisplayRectangle;
            pnlContenedor.Left = area.Left + (area.Width - pnlContenedor.Width) / 2;
            pnlContenedor.Top = area.Top + (area.Height - pnlContenedor.Height) / 2;
        }

        // ===== Carga de fotos =====
        public void CargarFotosDeAlbumPersonal(int album_ID)
        {
            if (flpFotos == null) return;
            flpFotos.Controls.Clear();

            FotoBLL fotoBLL = new FotoBLL();
            var fotos = fotoBLL.ObtenerFotosPorAlbumBLL(album_ID);
            int contador = 1;
            foreach (var indice in fotos)
            {
                string nombreCandidata = $"Foto {contador}";
                string rutaArchivo = indice.RutadeArchivo;
                flpFotos.Controls.Add(
                    CrearTarjetaCandidata(nombreCandidata, rutaArchivo, indice.FotoID)
                );
                contador++;
            }
            if (fotos.Count == 0)
            {
                flpFotos.Controls.Add(
                    CrearTarjetaCandidata("No hay fotos en este album", "", 0)
                );
            }

        }
        private Panel CrearTarjetaCandidata(string nombre, string rutadeArchivo, int fotoID)
        {
            Panel tarjeta = new Panel();
            tarjeta.Width = 200; // ancho fijo para cada tarjeta
            tarjeta.Height = 250;   //| alto fijo para cada tarjeta
            tarjeta.BackColor = Color.White; // color de fondo blanco
            tarjeta.BorderStyle = BorderStyle.None;      // borde simple
            tarjeta.Margin = new Padding(10); // espaciado entre tarjetas
            tarjeta.Cursor = Cursors.Hand;

            // creamos eventos para la tarjeta 
            tarjeta.Paint += (s, e) =>
            {
                ControlPaint.DrawBorder(e.Graphics, tarjeta.ClientRectangle,
                    Color.LightGray,
                    ButtonBorderStyle.Solid
                    ); // dibujar borde gris claro
            };


            // codigo para agregar imagen y etiqueta de nombre
            //estilos para la foto
            PictureBox picture = new PictureBox();
            picture.Width = 180;
            picture.Height = 180;
            picture.Left = 10; // margen izquierdo
            picture.Top = 10; // margen superior
            picture.SizeMode = PictureBoxSizeMode.StretchImage; // ajustar imagen al tamaño del PictureBox
            picture.Cursor = Cursors.Hand; // cambiar cursor al pasar sobre la imagen

            //cargar la imagen desde la ruta de archivo
            picture.Image = LoadImageCached(rutadeArchivo);

            // etiqueta para el nombre
            Label lblNombres = new Label();
            lblNombres.Text = nombre;
            lblNombres.Width = 160;
            lblNombres.Height = 30;
            lblNombres.Left = 20;
            lblNombres.Top = 200;
            lblNombres.TextAlign = ContentAlignment.MiddleCenter; // centrar texto
            lblNombres.Font = new Font("Arial", 10, FontStyle.Bold);
            lblNombres.ForeColor = Color.DarkSlateBlue;
            // creamos un evento comun 
            void AbrirCandidata()
            {
                SolicitarComentarFoto?.Invoke(fotoID, rutadeArchivo); 
            }
            //eventos de clicks );
            picture.Click += (s, e) => AbrirCandidata();
            tarjeta.Click += (s, e) => AbrirCandidata();

            //efecto hover cuando el curso pasa por encima 
            tarjeta.MouseEnter += (s, e) =>
            {
                tarjeta.BackColor = Color.AliceBlue; // cambiar color de fondo al pasar el mouse
            };

            tarjeta.MouseLeave += (s, e) =>
            {
                tarjeta.BackColor = Color.White; // restaurar color de fondo al salir el mouse
            };

            // agregar controles a la tarjeta

            tarjeta.Controls.Add(picture); // agregar PictureBox
            tarjeta.Controls.Add(lblNombres); // agregar Label   

            return tarjeta;
        }

        // ===== Imagen segura / cache =====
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

                var bmp = new Bitmap(400, 300);
                using (var g = Graphics.FromImage(bmp))
                {
                    g.Clear(Color.LightGray);
                    using (var pen = new Pen(Color.Gray)) g.DrawRectangle(pen, 0, 0, bmp.Width - 1, bmp.Height - 1);
                    using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                    {
                        g.DrawString("Sin imagen", new Font("Arial", 16, FontStyle.Bold), Brushes.DarkGray,
                            new RectangleF(0, 0, bmp.Width, bmp.Height), sf);
                    }
                }

                _cache[PlaceholderKey] = bmp;
                return bmp;
            }
        }
        private void UcGaleriaC_Load(object sender, EventArgs e)
        {

        }
    }
}
