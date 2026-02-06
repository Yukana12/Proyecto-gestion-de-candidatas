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
using static CapadeEntidades.DignidadCandidata;

namespace capadePresentacion.Controles
{
    public partial class UcGaleriaVirtual : UserControl
    {
        private readonly Dignidad dignidad;

        private Panel pnlContenedor;      // 
        private FlowLayoutPanel flpFotos; // cards

        private bool _layoutCreado = false;

        public UcGaleriaVirtual(Dignidad dignidad)
        {
            InitializeComponent();
            this.dignidad = dignidad;

            this.Load += (s, e) =>
            {
                ConstruirLayout();
                CargarGaleriaVirtual();
                BeginInvoke(new Action(CentrarContenedor));
            };

            this.Resize += (s, e) => CentrarContenedor();
        }

        private void ConstruirLayout()
        {
            if (_layoutCreado) return;
            _layoutCreado = true;

            this.Controls.Clear();
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.WhiteSmoke;

            // Título
            Label lblTitulo = new Label();
            lblTitulo.Text = dignidad == Dignidad.Reina ? "Álbum Virtual: Reina" : "Álbum Virtual: Fotogenia";
            lblTitulo.Font = new Font("Arial", 14, FontStyle.Bold);
            lblTitulo.Height = 60;
            lblTitulo.Dock = DockStyle.Top;
            lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
            lblTitulo.Padding = new Padding(20, 0, 0, 0);

            // CONTENEDOR centrado
            pnlContenedor = new Panel();
            pnlContenedor.Size = new Size(900, 600);   
            pnlContenedor.BackColor = Color.White;
            pnlContenedor.Anchor = AnchorStyles.None;

            // FlowLayoutPanel dentro del contenedor
            flpFotos = new FlowLayoutPanel();
            flpFotos.Dock = DockStyle.Fill;
            flpFotos.AutoScroll = true;
            flpFotos.WrapContents = true;
            flpFotos.Padding = new Padding(20);
            flpFotos.BackColor = Color.White;

            pnlContenedor.Controls.Add(flpFotos);

            this.Controls.Add(pnlContenedor);
            this.Controls.Add(lblTitulo);
        }

        private void CentrarContenedor()
        {
            if (pnlContenedor == null || this.Parent == null) return;

            Rectangle area = this.DisplayRectangle;
            int topOffset = 60;

            int usableHeight = area.Height - topOffset;
            if (usableHeight < 0) usableHeight = 0;

            pnlContenedor.Left = area.Left + (area.Width - pnlContenedor.Width) / 2;
            pnlContenedor.Top = area.Top + topOffset + (usableHeight - pnlContenedor.Height) / 2;
        }

        private void CargarGaleriaVirtual()
        {
            FotoBLL fotoBLL = new FotoBLL();
            List<FotoVirtualDTO> fotos = fotoBLL.ObtenerUltimaFotoPorDignidadBLL((int)dignidad);

            flpFotos.Controls.Clear();

            foreach (var item in fotos)
            {
                string titulo = string.IsNullOrWhiteSpace(item.NombreCompleto)
                    ? $"Candidata #{item.CandidataID}"
                    : item.NombreCompleto;

                Panel card = CrearCardVirtual(titulo, item.RutadeArchivo, (s, e) => { });

                flpFotos.Controls.Add(card);
            }
        }

        private Panel CrearCardVirtual(string titulo, string rutaPortada, EventHandler clickHandler)
        {
            Panel tarjeta = new Panel();
            tarjeta.Width = 200; // ancho fijo para cada tarjeta
            tarjeta.Height = 250;   //| alto fijo para cada tarjeta
            tarjeta.BackColor = Color.White; // color de fondo blanco
            tarjeta.BorderStyle = BorderStyle.None;      // borde simple
            tarjeta.Margin = new Padding(10); // espaciado entre tarjetas
            tarjeta.Cursor = Cursors.Hand;

            PictureBox picture = new PictureBox();
            picture.Width = 180;
            picture.Height = 180;
            picture.Left = 10; // margen izquierdo
            picture.Top = 10; // margen superior
            picture.SizeMode = PictureBoxSizeMode.StretchImage; // ajustar imagen al tamaño del PictureBox
            picture.Cursor = Cursors.Hand; // cambiar cursor al pasar sobre la imagen

            Label lblNombres = new Label();
            lblNombres.Text = titulo;
            lblNombres.Width = 160;
            lblNombres.Height = 30;
            lblNombres.Left = 20;
            lblNombres.Top = 200;
            lblNombres.TextAlign = ContentAlignment.MiddleCenter; // centrar texto
            lblNombres.Font = new Font("Arial", 10, FontStyle.Bold);
            lblNombres.ForeColor = Color.DarkSlateBlue;

            //Panel card = new Panel();
            //card.Size = new Size(200, 250);
            //card.BackColor = Color.White;
            //card.BorderStyle = BorderStyle.FixedSingle;
            //card.Margin = new Padding(10);
            //card.Cursor = Cursors.Hand;

            //PictureBox pb = new PictureBox();
            //pb.Dock = DockStyle.Top;
            //pb.Height = 180; 
            //pb.Margin = new Padding(10); 
            //pb.BackColor = Color.Gainsboro;
            //pb.SizeMode = PictureBoxSizeMode.StretchImage;
            //pb.Cursor = Cursors.Hand;

            if (!string.IsNullOrWhiteSpace(rutaPortada) && File.Exists(rutaPortada))
            {
                using (var fs = new FileStream(rutaPortada, FileMode.Open, FileAccess.Read))
                using (var imgTemp = Image.FromStream(fs))
                    picture.Image = new Bitmap(imgTemp);
            }

            //Label lbl = new Label();
            //lbl.Text = titulo;
            //lbl.Dock = DockStyle.Fill;
            //lbl.Font = new Font("Arial", 10, FontStyle.Bold);
            //lbl.TextAlign = ContentAlignment.MiddleCenter;
            //lbl.Cursor = Cursors.Hand;

            tarjeta.Click += clickHandler;
            picture.Click += clickHandler;
            lblNombres.Click += clickHandler;

            tarjeta.Controls.Add(lblNombres);
            tarjeta.Controls.Add(picture);

            return tarjeta;
        }
        private void UcGaleriaVirtual_Load(object sender, EventArgs e)
        {

        }
    }
}
