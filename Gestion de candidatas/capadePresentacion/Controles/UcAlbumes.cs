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
    public partial class UcAlbumes : UserControl
    {
        public event Action<int, string> AbrirAlbumPersonal;

        private bool _layoutCreado = false;

        // creamos controles
        private Panel pnlContenedorAlbum;
        private Panel pnlCrearBoton;
        private FlowLayoutPanel flpAlbumes;

        public event Action SolicitarEditarAlbum;
        public event Action AbrirAlbumVirtualReina;
        public event Action AbrirAlbumVirtualFotogenia;


        private Button btnEditarAlbum; 
        public UcAlbumes()
        {
            InitializeComponent();
            this.Load += UcAlbumes_Load;
            this.Resize += (s, e) => CentrarPanel();
        }
        private void CargarLayout()
        {
            if (_layoutCreado) return;
            _layoutCreado = true;

            this.Controls.Clear(); // importante por si acaso
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.WhiteSmoke;

            pnlContenedorAlbum = new Panel();
            pnlContenedorAlbum.Size = new Size(950, 700);
            pnlContenedorAlbum.BackColor = Color.White;
            //pnlContenedorAlbum.BorderStyle = BorderStyle.; 
            pnlContenedorAlbum.Anchor = AnchorStyles.None; 

            pnlCrearBoton = new Panel();
            pnlCrearBoton.Dock = DockStyle.Top;
            pnlCrearBoton.BackColor = Color.White; 
            //pnlCrearBoton.Anchor = AnchorStyles.Top;
            pnlCrearBoton.Height = 100; 
            pnlCrearBoton.Width = pnlContenedorAlbum.Width;

            btnEditarAlbum = new Button();
            btnEditarAlbum.Text = "Editar Album";
            btnEditarAlbum.Font = new Font("Arial", 10, FontStyle.Bold); 
            btnEditarAlbum  .BackColor = Color.FromArgb(52, 6, 219);
            btnEditarAlbum.ForeColor = Color.White; 
            btnEditarAlbum.AutoSize = true;
            btnEditarAlbum.TextAlign = ContentAlignment.MiddleCenter;
            btnEditarAlbum.Size = new Size(150, 50);
            btnEditarAlbum.Location = new Point( 20, (pnlCrearBoton.Height - btnEditarAlbum.Height) /2); 
            btnEditarAlbum.FlatStyle = FlatStyle.Standard;
            btnEditarAlbum.Cursor = Cursors.Hand;
            btnEditarAlbum.Resize += (s, e) =>
            {
                btnEditarAlbum.Location = new Point(20, (pnlCrearBoton.Height - btnEditarAlbum.Height) / 2);
            };

            //flowLayoutPanel 
            flpAlbumes = new FlowLayoutPanel();
            flpAlbumes.Dock = DockStyle.Fill;
            //flpAlbumes.Width = pnlContenedorAlbum.Width; 
            flpAlbumes.BackColor = Color.White;
            flpAlbumes.AutoScroll = true;
            flpAlbumes.WrapContents = true;
            flpAlbumes.Padding = new Padding(5);

            FotoBLL fotoBLL = new FotoBLL();

            string portadaReina = fotoBLL.ObtenerUltimaFotoGlobalPorDignidadBLL((int)Dignidad.Reina);
            string portadaFotogenia = fotoBLL.ObtenerUltimaFotoGlobalPorDignidadBLL((int)Dignidad.Fotogenia);

            Panel cardReina = CrearCardVirtual("Reinas FCMF", portadaReina, AbrirReina);
            Panel cardFotogenia = CrearCardVirtual("Miss Fotogenia", portadaFotogenia, AbrirFotogenia);

            pnlCrearBoton.Controls.Add(btnEditarAlbum);
            pnlContenedorAlbum.Controls.Add(flpAlbumes);
            pnlContenedorAlbum.Controls.Add(pnlCrearBoton);

            flpAlbumes.Controls.Add(cardReina);
            flpAlbumes.Controls.Add(cardFotogenia);

            AlbumBLL albumBLL = new AlbumBLL();
            var personales = albumBLL.ObtenerAlbumesPersonalesConPortadaBLL();
            foreach (var album in personales)
            {
                string titulo = string.IsNullOrWhiteSpace(album.Titulo)
                    ? ("Álbum: " + album.NombreCompleto)
                    : album.Titulo;
                Panel tarjetaPersonal = CrearCardVirtual(titulo, album.RutaPortada, (s, e) =>
                {
                    AbrirAlbumPersonal?.Invoke(album.AlbumID, titulo);
                });
                flpAlbumes.Controls.Add(tarjetaPersonal);
            }

            this.Controls.AddRange(new Control[]
            {
                pnlContenedorAlbum
            });
        }

        private void AbrirReina(object sender, EventArgs e)
        {
            MessageBox.Show(AbrirAlbumVirtualReina == null ? "EVENTO NULL" : "EVENTO OK");
            AbrirAlbumVirtualReina?.Invoke();
        }

        private void AbrirFotogenia(object sender, EventArgs e)
        {
            AbrirAlbumVirtualFotogenia?.Invoke();
        }


        private Panel CrearCardVirtual(string titulo, string rutaPortada, EventHandler clickHandler)
        {
            Panel tarjeta = new Panel();
            tarjeta.Width = 200; // ancho fijo para cada tarjeta
            tarjeta.Height = 250;   //| alto fijo para cada tarjeta
            tarjeta.BackColor = Color.White; // color de fondo blanco
            tarjeta.BorderStyle = BorderStyle.FixedSingle;      // borde simple
            tarjeta.Margin = new Padding(10); // espaciado entre tarjetas
            tarjeta.Cursor = Cursors.Hand;

            PictureBox picture = new PictureBox();
            picture.Width = 180;
            picture.Height = 180;
            picture.Left = 10; // margen izquierdo
            picture.Top = 10; // margen superior
            picture.SizeMode = PictureBoxSizeMode.StretchImage; // ajustar imagen al tamaño del PictureBox
            picture.Cursor = Cursors.Hand; // cambiar cursor al pasar sobre la imagen

            if (!string.IsNullOrWhiteSpace(rutaPortada) && File.Exists(rutaPortada))
            {
                try
                {
                    using (var fs = new FileStream(rutaPortada, FileMode.Open, FileAccess.Read))
                    {
                        using (var imgTemp = Image.FromStream(fs))
                        {
                            picture.Image = new Bitmap(imgTemp);
                        }
                    }
                }
                catch
                {
                    picture.Image = null;
                }
            }

            Label lblTitulo = new Label();
            lblTitulo.Text = titulo;
            lblTitulo.Width = 160;
            lblTitulo.Height = 30;
            lblTitulo.Left = 20;
            lblTitulo.Top = 200;
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter; // centrar texto
            lblTitulo.Font = new Font("Arial", 10, FontStyle.Bold);
            lblTitulo.ForeColor = Color.DarkSlateBlue;

            tarjeta.Click += clickHandler;
            picture.Click += clickHandler;
            lblTitulo.Click += clickHandler;

            tarjeta.Controls.Add(lblTitulo);
            tarjeta.Controls.Add(picture);

            return tarjeta;
        }

        private void CentrarPanel()
        {
            if (pnlContenedorAlbum == null || this.Parent == null) return;

            Rectangle area = this.Parent.DisplayRectangle; 

            pnlContenedorAlbum.Left = area.Left + (area.Width - pnlContenedorAlbum.Width) / 2;
            pnlContenedorAlbum.Top = area.Top + (area.Height - pnlContenedorAlbum.Height) / 2;
        }
        private void UcAlbumes_Load(object sender, EventArgs e)
        {
            CargarLayout();
            // centrar cuando ya terminó el layout real
            this.BeginInvoke(new Action(() => CentrarPanel()));
        }
    }
}
