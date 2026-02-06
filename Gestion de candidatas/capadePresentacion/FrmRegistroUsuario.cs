using capadePresentacion.Resources;
using System;
using System.Drawing;
using System.Windows.Forms;
using CapadeNegocios;
using CapadeEntidades; 

namespace capadePresentacion
{
    public partial class FrmRegistroUsuario : Form
    {
        FrmLogin FrmLogin = new FrmLogin(); 
        //paneles 
        Panel pnlContenedorFormulario;
        Panel pnlInformacion;
        Panel pnlDatosFormulario;

        TableLayoutPanel tlpDatosFormulario;

        Label lblCedula;
        Label lblNombres;
        Label lblApellidos;
        Label lblUsuario;
        Label lblContrasena;
        Label lblRol;
        TextBox txtCedula;
        TextBox txtNombres;
        TextBox txtApellidos;
        TextBox txtUsuario;
        TextBox txtContrasena;

        ComboBox cmbRolUSuario;

        FlowLayoutPanel flpBotones;
        Button btnCancelar;
        Button btnRegistrar;
        public FrmRegistroUsuario()
        {
            InitializeComponent();
            ConstruirLayout();
        }
        private void ConstruirLayout()
        {
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;
            this.MinimumSize = new Size(600, 600);
            this.BackColor = Color.FromArgb(249, 250, 251);
            ;

            pnlContenedorFormulario = new Panel();
            pnlContenedorFormulario.Size = new Size(600, 550);
            pnlContenedorFormulario.BackColor = Color.White; // o Color.FromArgb(255,255,255);
            pnlContenedorFormulario.Anchor = AnchorStyles.None;

            //---- construccion del panel información
            pnlInformacion = new Panel();
            pnlInformacion.Dock = DockStyle.Top;
            pnlInformacion.Height = 100;
            pnlInformacion.Width = pnlContenedorFormulario.Width;
            pnlInformacion.BackColor = Color.FromArgb(25, 42, 86);

            Label lblRegistro = new Label();
            lblRegistro.Text = "Registro";
            lblRegistro.AutoSize = true;
            lblRegistro.Font = new Font("Arial", 20, FontStyle.Bold);
            lblRegistro.ForeColor = Color.White;
            lblRegistro.Left = (pnlInformacion.Width - lblRegistro.Width) / 2;
            lblRegistro.Top = 20;

            Label lblTexto = new Label();
            lblTexto.Text = "Por favor ingrese sus datos";
            lblTexto.AutoSize = true;
            lblTexto.Font = new Font("Arial", 14, FontStyle.Bold);
            lblTexto.ForeColor = Color.Gainsboro; ;
            lblTexto.Left = 190;
            lblTexto.Top = lblRegistro.Bottom + 20;
            lblTexto.TextAlign = ContentAlignment.MiddleCenter;

            //---- paneles datos del formulario ------//
            pnlDatosFormulario = new Panel();
            pnlDatosFormulario.Dock = DockStyle.Fill;
            pnlDatosFormulario.BackColor = Color.White;

            tlpDatosFormulario = new TableLayoutPanel();
            tlpDatosFormulario.Dock = DockStyle.Fill;
            tlpDatosFormulario.BackColor = Color.White;
            tlpDatosFormulario.ColumnCount = 2;
            tlpDatosFormulario.RowCount = 8;
            tlpDatosFormulario.Padding = new Padding(20);

            tlpDatosFormulario.ColumnStyles.Clear();
            tlpDatosFormulario.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            tlpDatosFormulario.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

            tlpDatosFormulario.RowStyles.Clear();
            for (int i = 0; i < 8; i++)
            {
                tlpDatosFormulario.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            }

            // ---- controles para el ingreso de la cedula -----//
            lblCedula = CrearLabel("Cedula: ");
            //lblCedula.Margin = new Padding(0, 100, 0, 0);

            Panel pnlCedula = new Panel();
            pnlCedula = CrearPanel();
            txtCedula = CrearTextBox("Cedula");

            tlpDatosFormulario.Controls.Add(lblCedula, 0, 0);
            tlpDatosFormulario.SetColumnSpan(lblCedula, 2);

            tlpDatosFormulario.Controls.Add(pnlCedula, 0, 1);
            tlpDatosFormulario.SetColumnSpan(pnlCedula, 2);
            pnlCedula.Controls.Add(txtCedula);

            //---- controles para el ingreso de nombres ------//
            lblNombres = CrearLabel("Nombres: ");

            Panel pnlNombres = new Panel();
            pnlNombres = CrearPanel();
            txtNombres = CrearTextBox("Nombres");

            tlpDatosFormulario.Controls.Add(lblNombres, 0, 2);
            tlpDatosFormulario.Controls.Add(pnlNombres, 0, 3);
            pnlNombres.Controls.Add(txtNombres);

            //-------Controles para el ingreso de Apellido-----///
            lblApellidos = CrearLabel("Apellidos: ");
            Panel pnlApellidos = new Panel();
            pnlApellidos = CrearPanel();
            txtApellidos = CrearTextBox("Apellidos");

            tlpDatosFormulario.Controls.Add(lblApellidos, 1, 2);
            tlpDatosFormulario.Controls.Add(pnlApellidos, 1, 3);
            pnlApellidos.Controls.Add(txtApellidos);

            //----controles para el ingreso del usuario -----///
            lblUsuario = CrearLabel("Usuario: ");
            Panel pnlUsuario = new Panel();
            pnlUsuario = CrearPanel();
            txtUsuario = CrearTextBox("Usuario");

            tlpDatosFormulario.Controls.Add(lblUsuario, 0, 4);
            tlpDatosFormulario.Controls.Add(pnlUsuario, 0, 5);
            pnlUsuario.Controls.Add(txtUsuario);

            //----- controles para el ingreso de contraseña-----///
            lblContrasena = CrearLabel("Contraseña: ");
            Panel pnlContrasena = new Panel();
            pnlContrasena = CrearPanel();
            txtContrasena = CrearTextBox("Contraseña");

            tlpDatosFormulario.Controls.Add(lblContrasena, 1, 4);
            tlpDatosFormulario.Controls.Add(pnlContrasena, 1, 5);
            pnlContrasena.Controls.Add(txtContrasena);

            //---- controles para crear el combo box ---///
            lblRol = CrearLabel("Seleccione Rol");

            tlpDatosFormulario.Controls.Add(lblRol, 0, 6);

            cmbRolUSuario = new ComboBox();
            cmbRolUSuario.Font = new Font("Arial", 10, FontStyle.Regular);
            cmbRolUSuario.Size = new Size(250, 30);
            cmbRolUSuario.DropDownStyle = ComboBoxStyle.DropDownList; // solo seleccion no permite ingresar texto.

            tlpDatosFormulario.Controls.Add(cmbRolUSuario, 0, 7);

            ///----------------------///
            ///---- controles para los botones----///
            flpBotones = new FlowLayoutPanel();
            flpBotones.Dock = DockStyle.Bottom;
            flpBotones.BackColor = Color.White;
            flpBotones.Height = 100;
            flpBotones.FlowDirection = FlowDirection.LeftToRight;

            btnCancelar = new Button();
            btnCancelar.Text = "Cancelar";
            btnCancelar.Size = new Size(150, 50);
            btnCancelar.Font = new Font("Arial", 10, FontStyle.Bold);
            btnCancelar.FlatStyle = FlatStyle.Standard;
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.Cursor = Cursors.Hand;
            btnCancelar.BackColor = Color.FromArgb(220, 220, 220);
            btnCancelar.ForeColor = Color.FromArgb(20, 20, 20);
            btnCancelar.Margin = new Padding(50, 30, 140, 30);
            btnCancelar.Click += BtnCancelar_Click;

            btnRegistrar = new Button();
            btnRegistrar.Text = "Registrar";
            btnRegistrar.Font = new Font("Arial", 10, FontStyle.Bold);
            btnRegistrar.Size = new Size(150, 50);
            btnRegistrar.FlatAppearance.BorderSize = 0;
            btnRegistrar.FlatStyle = FlatStyle.Standard;
            btnRegistrar.Cursor = Cursors.Hand;
            btnRegistrar.BackColor = Color.FromArgb(133, 243, 129);
            btnRegistrar.ForeColor = Color.Black;
            btnRegistrar.Margin = new Padding(50, 30, 0, 30);
            btnRegistrar.Click += BtnRegistrar_Click;
            flpBotones.Controls.AddRange(new Control[]
            {
                btnCancelar,
                btnRegistrar
            });

            ///---------------------///
            pnlContenedorFormulario.Controls.Add(pnlDatosFormulario);
            pnlContenedorFormulario.Controls.Add(pnlInformacion);
            pnlInformacion.Controls.Add(lblRegistro);
            pnlInformacion.Controls.Add(lblTexto);
            pnlDatosFormulario.Controls.Add(flpBotones);
            pnlDatosFormulario.Controls.Add(tlpDatosFormulario);

            this.Controls.Add(pnlContenedorFormulario);

            this.Resize += (s, e) => CentrarPanel();

        }

        private Label CrearLabel(string texto)
        {
            Label lbl = new Label();
            lbl.Text = texto; 
            lbl.Font = new Font("Arial", 10, FontStyle.Bold);
            lbl.AutoSize = true;
            lbl.ForeColor = Color.FromArgb(33, 37, 41);
            lbl.Margin = new Padding(0, 10, 0, 10);

            return lbl; 
        }
        private Panel CrearPanel()
        {
            Panel pnl = new Panel();
            pnl.Dock = DockStyle.Top;
            pnl.Height = 40; 

            return pnl;
        }
        private TextBox CrearTextBox(string texto)
        {
            TextBox txt = new TextBox();
            txt.Multiline = true;
            txt.Font = new Font("Arial", 10, FontStyle.Regular); 
            txt.Height = 30;
            txt.Width = 250;
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.Text = texto;
            txt.ForeColor = Color.Gray;
            txt.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txt.Text))
                {
                    txt.ForeColor = Color.Gray;
                    txt.Text = texto;
                }
            };
            txt.GotFocus += (s, e) =>
            {
                if (txt.Text == texto)
                {
                    txt.Text = "";
                    txt.ForeColor = Color.Black;
                }
            };
            return txt; 
        }
        private void CentrarPanel()
        {
            pnlContenedorFormulario.Left = (this.ClientRectangle.Width - pnlContenedorFormulario.ClientSize.Width) / 2; 
            pnlContenedorFormulario.Top = (this.ClientRectangle.Height - pnlContenedorFormulario.ClientSize.Height) / 2;
        }

        //------------ FUNCIONALIDADES DE BOTONES------///
        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void BtnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                Persona persona = new Persona
                {
                    CedulaPersona = txtCedula.Text.Trim(),
                    Nombres = txtNombres.Text.Trim(),
                    Apellidos = txtApellidos.Text.Trim(),
                    Usuario = txtUsuario.Text.Trim(),
                    Contrasena = txtContrasena.Text.Trim()
                };

                // Validar rol
                if (cmbRolUSuario.SelectedIndex <= 0)
                {
                    MessageBox.Show("Debe seleccionar un rol");
                    return;
                }

                persona.Rol = (Persona.RolPersona)cmbRolUSuario.SelectedItem;

                PersonaBLL personaBLL = new PersonaBLL();
                personaBLL.CrearPersona(persona);

                MessageBox.Show("Cuenta creada exitosamente.");

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void FrmRegistroUsuario_Load(object sender, EventArgs e)
        {
            cmbRolUSuario.Items.Clear();
            cmbRolUSuario.Items.Add("-- Seleccione un rol --");
            cmbRolUSuario.Items.Add(Persona.RolPersona.Estudiante);
            cmbRolUSuario.Items.Add(Persona.RolPersona.Administrador);
            cmbRolUSuario.SelectedIndex = 0; // vacío por defecto
        }
    }
}
