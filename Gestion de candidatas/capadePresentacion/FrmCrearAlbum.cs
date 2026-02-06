using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace capadePresentacion.Resources
{
    public partial class FrmCrearAlbum : Form
    {
        public string NombreAlbum { get; private set; } = ""; 
        // creamos botones 
        Button btnCancelar;
        Button btnGuardar;

        TextBox txtNombreAlbum;
        public FrmCrearAlbum()
        {
            InitializeComponent();
            ConstruirLayaut();
        }
        private void ConstruirLayaut()
        {
            this.Size = new Size(400, 200);
            this.BackColor = Color.Red;
            this.FormBorderStyle = FormBorderStyle.None; // sin bordes
            this.StartPosition = FormStartPosition.CenterScreen;
            //this.BorderStyle = BorderStyle.FixedSingle;
            

            // titulo
            Label lblTitulo = new Label();
            lblTitulo.Text = "Nuevo Álbum";
            lblTitulo.Font = new Font("Arial", 12, FontStyle.Regular);
            lblTitulo.AutoSize = true;
            lblTitulo.Top = 10;
            lblTitulo.Left = (this.Width - lblTitulo.Width) / 2; // centrado horizontalmente
            lblTitulo.TextAlign = ContentAlignment.MiddleLeft;

            txtNombreAlbum = new TextBox();
            txtNombreAlbum.Size = new Size(300, 30);
            txtNombreAlbum.Top = lblTitulo.Bottom + 20;
            txtNombreAlbum.Left = (this.Width - txtNombreAlbum.Width) / 2; // centrado horizontalmente
            txtNombreAlbum.Font = new Font("Arial", 10, FontStyle.Regular);
            txtNombreAlbum.ForeColor = Color.Gray;
            txtNombreAlbum.Multiline = true;
            txtNombreAlbum.Text = "Nombre del Álbum";
            txtNombreAlbum.GotFocus += (s, e) =>
            {
                if (txtNombreAlbum.Text == "Nombre del Álbum")
                {
                    txtNombreAlbum.Text = "";
                    txtNombreAlbum.ForeColor = Color.Black;
                }
            };
            txtNombreAlbum.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtNombreAlbum.Text))
                {
                    txtNombreAlbum.Text = "Nombre del Álbum";
                    txtNombreAlbum.ForeColor = Color.Gray;
                }
            };

            // botones 
            btnCancelar = new Button();
            btnCancelar.Text = "Cancelar";
            btnCancelar.Size = new Size(100, 40);
            btnCancelar.Top = txtNombreAlbum.Bottom + 30;
            btnCancelar.Left = 15;
            btnCancelar.Font = new Font("Arial", 10, FontStyle.Regular);
            btnCancelar.TextAlign = ContentAlignment.MiddleCenter;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Cursor = Cursors.Hand;
            btnCancelar.Click += (s, e) =>
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }; 

            btnGuardar = new Button();
            btnGuardar.Text = "Guardar";
            btnGuardar.Size = new Size(100, 40);
            btnGuardar.Top = txtNombreAlbum.Bottom + 30;
            btnGuardar.Left = this.Width - btnGuardar.Width - 30;
            btnGuardar.Font = new Font("Arial", 10, FontStyle.Regular);
            btnGuardar.TextAlign = ContentAlignment.MiddleCenter;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Cursor = Cursors.Hand;
            btnGuardar.Click += BtnGuardar_Clik;

            this.Controls.AddRange(new Control[] {
                lblTitulo,
                txtNombreAlbum,
                btnCancelar,
                btnGuardar
            });
        }

        private void BtnGuardar_Clik(object sender, EventArgs e)
        {
            try
            {
                string nombreAlbum = txtNombreAlbum.Text.Trim();
                if (string.IsNullOrWhiteSpace(nombreAlbum))
                {
                    MessageBox.Show("Ingrese un nombre para crear un Álbum");
                    return; 
                }
                if(nombreAlbum.Length > 100)
                {
                    MessageBox.Show("El nombre no puede tener mas de 100 caracteres");
                    return; 
                }
                NombreAlbum = nombreAlbum;
                this.DialogResult = DialogResult.OK;
                this.Close(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void FrmCrearAlbum_Load(object sender, EventArgs e)
        {

        }
    }
}
