using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace capadePresentacion.Controles
{
    public partial class UcTarjetaAlbumes : UserControl
    {
        // creamos controles
        private PictureBox pbPortadaAlbum;
        private Label lblNombreAlbum;
        private Button btnVerDetalles;

        public event Action<string> SolicitarAbrirAlbum; 
        public string NombreAlbum
        {
            get => lblNombreAlbum.Text; 
            set => lblNombreAlbum.Text = value;
        }

        public UcTarjetaAlbumes()
        {
            InitializeComponent();
            ContruirLayout(); 
        }
        private void ContruirLayout()
        {
            //creamos el panel con el mismo tamaño que el diseño de la imagen
            this.Size = new Size(200, 200);
            this.BackColor = Color.FromArgb(240, 242, 245);
            this.Margin = new Padding(5);
            this.Cursor = Cursors.Hand; //accion que indica que es clickeable
            this.Margin = new Padding(15);


            lblNombreAlbum = new Label();
            lblNombreAlbum.Text = "Nombre del Album";
            lblNombreAlbum.Font = new Font("Arial", 9, FontStyle.Bold);
            lblNombreAlbum.AutoSize = true;
            lblNombreAlbum.Dock = DockStyle.None;
            //lblNombreAlbum.Top = 10;
            lblNombreAlbum.Padding = new Padding(10, 10, 0, 0); 
            lblNombreAlbum.TextAlign = ContentAlignment.MiddleCenter;

            pbPortadaAlbum = new PictureBox();
            pbPortadaAlbum.BackColor = Color.Green;
            pbPortadaAlbum.BorderStyle = BorderStyle.FixedSingle;
            pbPortadaAlbum.SizeMode = PictureBoxSizeMode.CenterImage;
            pbPortadaAlbum.Height = 160;
            pbPortadaAlbum.Image = SystemIcons.Information.ToBitmap(); //  
            pbPortadaAlbum.Dock = DockStyle.Bottom;
            pbPortadaAlbum.Cursor = Cursors.Hand;
            pbPortadaAlbum.Click += (s, e) => SolicitarAbrirAlbum?.Invoke(NombreAlbum);
          
            this.Controls.AddRange(new Control[]
            {
                lblNombreAlbum, 
                pbPortadaAlbum
            });
        }
        private void UcTarjetaAlbumes_Load(object sender, EventArgs e)
        {

        }
    }
}
