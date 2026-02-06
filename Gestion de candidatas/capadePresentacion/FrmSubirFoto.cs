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

namespace capadePresentacion
{
    public partial class FrmSubirFoto : Form
    {
        //picture box para mostrar la fotografia
        PictureBox pbFotografia;
        ComboBox cbAlbumes;

        //botones para el control 
        LinkLabel lkBuscarFoto;
        Button btnSubir;
        Button btnCerrar;

        //dialogo para seleccionar archivos
        OpenFileDialog openFileDialog;

        public FrmSubirFoto()
        {
            InitializeComponent();
            ConstruirLayaut();

        }
        private void ConstruirLayaut()
        {
            //fondo de nuestro modal 
            this.Size = new Size(400, 600);
            this.BackColor = Color.FromArgb(240, 242, 245); 
            this.MaximumSize = new Size (400, 600);
            this.MinimumSize = new Size(400, 600); 

            Panel pnlcontenedor = new Panel();
            pnlcontenedor.Dock = DockStyle.Fill;
            pnlcontenedor.Size = new Size(400, 600);
            pnlcontenedor.BackColor = Color.FromArgb(240, 242, 245);

            //titulo
            Label lblSubirFotografia = new Label();
            lblSubirFotografia.Text = "Subir Fotografía";
            lblSubirFotografia.Font = new Font("Arial", 11, FontStyle.Bold);
            lblSubirFotografia.AutoSize = true;
            lblSubirFotografia.Location = new Point((pnlcontenedor.Width - lblSubirFotografia.Width) / 2);
            lblSubirFotografia.Top = 10;
            lblSubirFotografia.TextAlign = ContentAlignment.MiddleCenter;

            //descripcion
            Label lblDescripcion = new Label();
            lblDescripcion.Text = "Esta foto sera asignada a: ";
            lblDescripcion.Font = new Font("Arial", 10, FontStyle.Regular);
            lblDescripcion.AutoSize = true;
            lblDescripcion.Location = new Point(30, 60);
            lblDescripcion.TextAlign = ContentAlignment.TopLeft;

            //Nombre de la candidata
            Label lblNombre = new Label();
            lblNombre.Text = "Nombre de la Candidata";
            lblNombre.Font = new Font("Arial", 10, FontStyle.Bold);
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(30, 80);
            lblNombre.TextAlign = ContentAlignment.MiddleLeft;

            pbFotografia = new PictureBox();
            pbFotografia.Size = new Size(200, 200);
            pbFotografia.SizeMode = PictureBoxSizeMode.StretchImage;
            pbFotografia.BackColor = Color.WhiteSmoke;
            pbFotografia.BorderStyle = BorderStyle.FixedSingle;
            pbFotografia.Cursor = Cursors.Hand;
            pbFotografia.Left = (this.Width - pbFotografia.Width) / 2; //centrado horizontalmente
            pbFotografia.Top = 110;

            //crear boton buscar y abrir el open file dialog    
            lkBuscarFoto = new LinkLabel();
            lkBuscarFoto.Text = "Buscar Fotografía";
            lkBuscarFoto.Font = new Font("Arial", 10, FontStyle.Regular);
            lkBuscarFoto.Left = (pnlcontenedor.Width - lkBuscarFoto.Width) / 2; //centrado horizontalmente
            lkBuscarFoto.Top = pbFotografia.Bottom + 20; //debajo del picture box
            lkBuscarFoto.Cursor = Cursors.Hand;
            lkBuscarFoto.AutoSize = true;
            lkBuscarFoto.TextAlign = ContentAlignment.MiddleCenter;
            lkBuscarFoto.Click += BtnBuscar_Click;

            Label lblEleguirAlbum = new Label();
            lblEleguirAlbum.Text = "Seleccione Álbum";
            lblEleguirAlbum.Font = new Font("Arial", 10, FontStyle.Regular);
            lblEleguirAlbum.AutoSize = true;
            lblEleguirAlbum.Left = 30;
            lblEleguirAlbum.Top = lkBuscarFoto.Bottom + 20;
            lblEleguirAlbum.TextAlign = ContentAlignment.MiddleLeft;

            cbAlbumes = new ComboBox();
            cbAlbumes.Font = new Font("Arial", 10, FontStyle.Regular);
            cbAlbumes.Size = new Size(200, 25);
            cbAlbumes.Left = 30;
            cbAlbumes.Top = lblEleguirAlbum.Bottom + 10;
            cbAlbumes.DropDownStyle = ComboBoxStyle.DropDownList; // solo seleccion no permite ingresar texto.
            //creamos unos ejemplos de cargas

            Button btnCrearAlbum = new Button();
            btnCrearAlbum.Text = "+ Nuevo";
            btnCrearAlbum.Font = new Font("Arial", 10, FontStyle.Regular);
            btnCrearAlbum.BackColor = Color.Transparent;
            btnCrearAlbum.AutoSize = true;
            btnCrearAlbum.Cursor = Cursors.Hand;
            btnCrearAlbum.FlatStyle = FlatStyle.Standard;
            btnCrearAlbum.TextAlign = ContentAlignment.MiddleCenter;
            btnCrearAlbum.FlatAppearance.BorderSize = 0;
            btnCrearAlbum.Left = cbAlbumes.Right + 40;
            btnCrearAlbum.Top = lblEleguirAlbum.Bottom + 10;
            btnCrearAlbum.Click += (s, e) =>
            {
                FrmCrearAlbum frmCrarAlbum = new FrmCrearAlbum();   
                frmCrarAlbum.ShowDialog();
            }; 

            cbAlbumes.Items.AddRange(new string[]
            {
                "Álbum Primavera 2024",
                "Álbum Verano 2024",
                "Álbum Otoño 2024",
                "Álbum Invierno 2024"
            });

            //boton subir
            btnSubir = new Button();
            btnSubir.Text = "Subir ";
            btnSubir.Font = new Font("Arial", 10, FontStyle.Bold);
            btnSubir.Size = new Size(100, 25);
            btnSubir.Top = 500;
            btnSubir.Left = 220;
            btnSubir.FlatStyle = FlatStyle.Flat;
            btnSubir.Cursor = Cursors.Hand;
            btnSubir.TextAlign = ContentAlignment.MiddleCenter;
            btnSubir.Click += (s, e) =>
            {
                //aqui se guarda la imagen 
                this.Hide(); 
            };

            //crear boton cerrar
            btnCerrar = new Button();
            btnCerrar.Text = "Cerrar ";
            btnCerrar.Font = new Font("Arial", 10, FontStyle.Bold);
            btnCerrar.Size = new Size(100, 25);
            btnCerrar.Top = 500;
            btnCerrar.Left = 40;
            btnCerrar.FlatStyle = FlatStyle.Flat;
            btnCerrar.Cursor = Cursors.Hand;
            btnCerrar.TextAlign = ContentAlignment.MiddleCenter;
            btnCerrar.Click += (s, e) =>
            {
                this.Hide();
            };

            //open file dialog
            openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Seleccione una imagen";
            openFileDialog.Filter = "Archivos de Imagen|*.jpg;*.jpeg;*.png;*.bmp";

            //agregar controles al user control
            this.Controls.Add(pnlcontenedor);
            pnlcontenedor.Controls.AddRange(new Control[]
            {
                                lblSubirFotografia,
                lblDescripcion,
                lblNombre,
                pbFotografia,
                lkBuscarFoto,
                lblEleguirAlbum,
                cbAlbumes,
                btnCrearAlbum,
                btnSubir,
                btnCerrar
            }); 
        }
        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            //show dialog que abre el explorador de archivos
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string rutaArchivo = openFileDialog.FileName;
                //verificamos que el archivo es una imagen y exista
                if (File.Exists(rutaArchivo))
                {
                    //cargamos la imagen en el picture box
                    pbFotografia.Image = Image.FromFile(rutaArchivo); // from file carga la imagen desde la ruta
                }
                else
                {
                    MessageBox.Show("La imagen no existe");
                }
            }
        }
        public void AgregarAlbum(string nombreAlbum)
        {
            if (!string.IsNullOrWhiteSpace(nombreAlbum))
            {
                cbAlbumes.Items.Add(nombreAlbum);
                cbAlbumes.SelectedItem = nombreAlbum;
            }
        }

        private void ucSubirFotografia1_Load(object sender, EventArgs e)
        {

        }

        private void FrmSubirFoto_Load(object sender, EventArgs e)
        {

        }
    }
}
