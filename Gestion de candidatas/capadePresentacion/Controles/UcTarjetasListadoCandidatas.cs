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
using System.Windows.Media.Animation;

namespace capadePresentacion.Controles
{
    public partial class UcTarjetasListadoCandidatas : UserControl
    {
        private int _candidataID;   
        //paneles 
        private Panel pnlFoto;
        private Panel pnlDatos;
        private FlowLayoutPanel flpBotones;
        private Label lblNombre; 
        private Label lblCarrera;
        private Label lblSemestre; 


        //Botones 
        private Button btnEliminar;
        private Button btnEditar;

        //imagen
        private PictureBox pbFotoCandidata;

        public event Action<int> solicitarEliminarCandidata;
        public event Action<int> solicitarEditarCandidata;
        public UcTarjetasListadoCandidatas()
        {
            InitializeComponent();
            ConstruirLayout();
        }
        private void ConstruirLayout()
        {
            this.Size = new Size(450, 200);
            this.BackColor = Color.FromArgb(240, 242, 245);
            this.Margin = new Padding(20);
            //this.Height = 120;
            //this.Width = 420;

            pnlFoto = new Panel();
            pnlFoto.Dock = DockStyle.Left;
            pnlFoto.Width = 160;
            //pnlFoto.Location = new Point(10, (this.Height - pnlFoto.Height) / 2);
            pnlFoto.BorderStyle = BorderStyle.FixedSingle;

            pbFotoCandidata = new PictureBox();
            pbFotoCandidata.Size = new Size(160, 170);
            pbFotoCandidata.Padding = new Padding(10); 
            pbFotoCandidata.SizeMode = PictureBoxSizeMode.StretchImage;
            pbFotoCandidata.Cursor = Cursors.Hand;
            pbFotoCandidata.Click += (s, e) =>
            {
                //evento para ver la imagen en grande 
                if (pbFotoCandidata.Image != null)
                {
                    Form frmImagenGrande = new Form();
                    frmImagenGrande.StartPosition = FormStartPosition.CenterParent;
                    frmImagenGrande.Size = new Size(600, 600);
                    PictureBox pbGrande = new PictureBox();
                    pbGrande.Dock = DockStyle.Fill;
                    pbGrande.Image = pbFotoCandidata.Image;
                    pbGrande.SizeMode = PictureBoxSizeMode.Zoom;
                    frmImagenGrande.Controls.Add(pbGrande);
                    frmImagenGrande.ShowDialog();
                }
            }; 

            pnlDatos = new Panel();
            pnlDatos.Dock = DockStyle.Fill;
            pnlDatos.BackColor = Color.FromArgb(240, 242, 245);

            TableLayoutPanel tlpDatos = new TableLayoutPanel();
            tlpDatos.Dock = DockStyle.Top;
            tlpDatos.Height = 140;
            tlpDatos.ColumnCount = 1;
            tlpDatos.RowCount = 3;

            tlpDatos.ColumnStyles.Clear();
            tlpDatos.Padding = new Padding(10);
            tlpDatos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            tlpDatos.RowStyles.Clear(); // 
            tlpDatos.RowStyles.Add(new RowStyle(SizeType.AutoSize)); //nombres
            tlpDatos.RowStyles.Add(new RowStyle(SizeType.AutoSize)); //carrera
            tlpDatos.RowStyles.Add(new RowStyle(SizeType.AutoSize)); //facultad

            lblNombre = new Label();
            lblNombre.Text = "Nombre candidata";
            lblNombre.Font = new Font("Arial", 12, FontStyle.Regular);
            lblNombre.AutoSize = true;
            lblNombre.Dock = DockStyle.Fill;
            lblNombre.TextAlign = ContentAlignment.MiddleLeft;
            lblNombre.Margin = new Padding(0, 5, 0, 0);
            tlpDatos.Controls.Add(lblNombre, 0, 0);

            lblCarrera = new Label();
            lblCarrera.Text = "carrera";
            lblCarrera.Font = new Font("Arial", 11, FontStyle.Regular);
            lblCarrera.Dock = DockStyle.Fill;
            lblCarrera.TextAlign = ContentAlignment.MiddleLeft;
            lblCarrera.Margin = new Padding(0, 20, 0, 0);
            tlpDatos.Controls.Add(lblCarrera, 0, 1);

            lblSemestre = new Label();
            lblSemestre.Text = "Semestre";
            lblSemestre.Font = new Font("Arial", 11, FontStyle.Regular);
            lblSemestre.AutoSize = true;
            lblSemestre.Dock = DockStyle.Fill;
            lblSemestre.TextAlign = ContentAlignment.MiddleLeft;
            lblSemestre.Margin = new Padding(0, 5, 0, 0);
            tlpDatos.Controls.Add(lblSemestre, 0, 2);

            flpBotones = new FlowLayoutPanel();
            flpBotones.Dock = DockStyle.Bottom;
            flpBotones.BackColor = Color.FromArgb(240, 242, 245);
            flpBotones.Height = 60;
            flpBotones.FlowDirection = FlowDirection.LeftToRight;
            //flpBotones.Padding = new Padding(15);

            btnEliminar = new Button();
            btnEliminar.Text = "Eliminar";
            btnEliminar.Size = new Size(100, 50);
            btnEliminar.Font = new Font("Ariañ", 10, FontStyle.Bold);
            btnEliminar.Cursor = Cursors.Hand;
            btnEliminar.TextAlign = ContentAlignment.MiddleCenter;
            btnEliminar.BackColor = Color.FromArgb(220,220,220);
            btnEliminar.ForeColor = Color.FromArgb(20, 20, 20); 
            btnEliminar.FlatStyle = FlatStyle.Standard;
            //btnVer.FlatAppearance.BorderSize = 0;
            btnEliminar.Margin = new Padding(10, 10, 50, 0);
            btnEliminar.Click += (s, e) => solicitarEliminarCandidata?.Invoke(_candidataID);


            btnEditar = new Button();
            btnEditar.Text = "Editar";
            btnEditar.Size = new Size(100, 50);
            btnEditar.Font = new Font("Arial", 10, FontStyle.Bold);
            btnEditar.FlatStyle = FlatStyle.Standard;
            btnEditar.Cursor = Cursors.Hand;
            btnEditar.TextAlign = ContentAlignment.MiddleCenter;
            btnEditar.BackColor = Color.FromArgb(52, 6, 219);
            btnEditar.ForeColor = Color.White; 
           // btnEditar.FlatAppearance.BorderSize = 0;
            btnEditar.Margin = new Padding(0, 10, 0, 0); 
            btnEditar.Click += (s, e) => solicitarEditarCandidata?.Invoke(_candidataID);

            this.Controls.Add(pnlDatos);
            this.Controls.Add(pnlFoto);
            pnlFoto.Controls.Add(pbFotoCandidata);

            pnlDatos.Controls.Add(flpBotones);
            pnlDatos.Controls.Add(tlpDatos);

            flpBotones.Controls.AddRange(new Control[] 
            {
                btnEliminar, 
                btnEditar
            });
            flpBotones.BringToFront();
        }
        public void SetDatos(int candidataID, string nombreCompleto, string carrera, string semestreActual, string rutaFoto)
        {
            _candidataID = candidataID;

            lblNombre.Text = string.IsNullOrWhiteSpace(nombreCompleto) ? "Sin nombre" : nombreCompleto;
            lblCarrera.Text = string.IsNullOrWhiteSpace(carrera) ? "N/D" : carrera;
            lblSemestre.Text = string.IsNullOrWhiteSpace(semestreActual) ? "N/D" : semestreActual;

            CargarImagen(rutaFoto);
        }

        private void CargarImagen(string rutaFoto)
        {
           //liberar imagen previa para evitar fugas
           if(pbFotoCandidata.Image != null)
            {
                pbFotoCandidata.Image.Dispose(); 
                pbFotoCandidata.Image = null;  // con esto nos aseguramos de liberar la imagen previa
            }
            if (string.IsNullOrWhiteSpace(rutaFoto) || !File.Exists(rutaFoto))
                return;

            //cargar sin bloquear el archivo 
            try
            {
                using (var foto = new FileStream(rutaFoto, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (var imagenTemporal = Image.FromStream(foto))
                {
                    pbFotoCandidata.Image = new Bitmap(imagenTemporal);
                }


            }
            catch
            {
                pbFotoCandidata.Image = null;   
            }

        }
        private void UcTarjetasListadoCandidatas_Load(object sender, EventArgs e)
        {

        }
    }
}
