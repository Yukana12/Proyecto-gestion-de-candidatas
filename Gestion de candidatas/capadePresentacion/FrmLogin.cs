using capadePresentacion.Controles;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using CapadeNegocios;
using CapadeEntidades; 

namespace capadePresentacion
{
    public partial class FrmLogin : Form
    {
        Panel pnlContenedorMain; 
        Panel pnlHeaderLogin;
        Panel pnlOpciones; 

        private TextBox txtUsuario; 
        private TextBox txtContrasena;


        public FrmLogin()
        {
            //InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.FromArgb(245, 246, 250); // gris clarito
            this.MinimumSize = new Size(900, 700);

            this.Load += FrmLogin_Load; 

            //this.Shown += (s, e) => CentrarContenidoMain(); 
        }   
        private void CargarLayout()
        {
            //this.Controls.Clear(); 
            this.SuspendLayout(); 

            //creamos el panel contenedor principal
            pnlContenedorMain = new Panel();
            pnlContenedorMain.Size = new Size (360, 520);
            pnlContenedorMain.BackColor = Color.White; 
            pnlContenedorMain.Anchor = AnchorStyles.None;  // sirve para no usar dock y centrarlo manualmente  
            pnlContenedorMain.Padding = new Padding(10); // espacio interno para que no quede pegados
            this.Controls.Add(pnlContenedorMain); // agregamos el contenedor al formulario

            //// creamos el panel del formulario del login
            //pnlFormularioLogin = new Panel();
            //pnlFormularioLogin.BackColor = Color.Red;
            //pnlFormularioLogin.Dock = DockStyle.Fill;
            ////pnlHeaderLogin.Padding = new Padding(50); 
            //pnlContenedorMain.Controls.Add(pnlFormularioLogin);
            CrearContenidoLogin();

            // creamos el panel del header del login 
            pnlHeaderLogin = new Panel();
            pnlHeaderLogin.BackColor = Color.FromArgb(37, 99, 235);
            pnlHeaderLogin.Height = 140;
            pnlHeaderLogin.Dock = DockStyle.Top;
            pnlContenedorMain.Controls.Add(pnlHeaderLogin);
            //pnlHeaderLogin.Padding = new Padding(50);
            CrearContenidoHeaderLogin();

            CrearContenidoLogin();
            //pnlFormularioLogin.PerformLayout();
            //pnlFormularioLogin.Refresh();
            this.ResumeLayout();
        }

        private void CrearContenidoHeaderLogin()
        {
            // Aquí puedes agregar controles al panel del header del login
            Label lblBienvenido = new Label();
            lblBienvenido.Text = "Bienvenido";
            lblBienvenido.ForeColor = Color.White;
            lblBienvenido.Font = new Font("Arial",22 , FontStyle.Bold);
            lblBienvenido.AutoSize = true;
            lblBienvenido.Location = new Point(20, 20); 
            //texto.Padding = new Padding(0, 50, 0, 0); //espacio de los elementos dentro de un contenedor.
            //texto.Location = new Point ((pnlHeaderLogin.Width - texto.Width) / 2, (pnlHeaderLogin.Height - texto.Height) / 2);
           
            Label lblGestion = new Label();
            lblGestion.Text = "Gestión de candidatas 👑";
            lblGestion.AutoSize = true;
            lblGestion.Font = new Font ("Arial", 16, FontStyle.Bold);
            lblGestion.ForeColor = Color.White;
            lblGestion.Location = new Point (20, 60);

            //agregamos los contenidos al panel
            pnlHeaderLogin.Controls.Add(lblBienvenido);
            pnlHeaderLogin.Controls.Add(lblGestion); 
        }

        private void CrearContenidoLogin()
        {
            //variable para controlar la posicion vertical
            int top = 160; 

            // titulo del login 
            Label lblTitulo = new Label();
            lblTitulo.Text = "Login";  // texto visible en el formulario
            lblTitulo.Font = new Font("Arial", 14, FontStyle.Regular); // fuente del texto
            lblTitulo .ForeColor = Color.Black;
            lblTitulo.AutoSize = true;  // ajusta el tamaño del texto
            lblTitulo.Location = new Point(20, top);  // posicion dentro del panel
            lblTitulo.Visible = true; 
            //agregamos dentro del formulario
            pnlContenedorMain.Controls.Add(lblTitulo);
            top += 50; //bajamos para el siguiente control

            // --------------- campo usuario -------------//
            txtUsuario = new TextBox();
            txtUsuario.Font = new Font ("Arial", 10, FontStyle.Regular);
            txtUsuario.Location = new Point (20, top);
            txtUsuario.BorderStyle = BorderStyle.Fixed3D; // bordes del campo de texto
            txtUsuario.Width = Math.Max(200, pnlContenedorMain.ClientSize.Width - 40);
            txtUsuario.Height = 35;
            txtUsuario.TextAlign = HorizontalAlignment.Left;
            txtUsuario.Multiline = true; 
            txtUsuario.BackColor = Color.FromArgb(249, 250, 251);
            txtUsuario.ForeColor = Color.Gray;
            txtUsuario.BorderStyle = BorderStyle.FixedSingle; 
            txtUsuario.Text = "Usuario";
            txtUsuario.GotFocus += (s, e) =>
            {
                if (txtUsuario.Text == "Usuario")
                {
                    txtUsuario.Text = "";
                    txtUsuario.ForeColor = Color.Black; 
                }
            };
            txtUsuario.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtUsuario.Text))
                {
                    txtUsuario.Text = "Usuario";
                    txtUsuario.ForeColor = Color.Gray;
                }
            };
            pnlContenedorMain.Controls.Add(txtUsuario); //ingresamos al panel
            top += 60;

            //------------campo contraseña-----------//
            txtContrasena = new TextBox();
            txtContrasena.Font = new Font("Arial", 10, FontStyle.Regular);
            txtContrasena.Location = new Point(20, top);
            txtContrasena.BorderStyle = BorderStyle.Fixed3D; // bordes del campo de texto
            txtContrasena.Width = Math.Max(200, pnlContenedorMain.ClientSize.Width - 40);
            txtContrasena.Height = 35;  
            txtContrasena.BackColor = Color.FromArgb(249, 250, 251);
            txtContrasena.TextAlign = HorizontalAlignment.Left;
            //txtContrasena.TextAlign = (HorizontalAlignment)VerticalAlignment.Top; 
            txtContrasena.Multiline = true;
            txtContrasena.ForeColor = Color.Gray;
            txtContrasena.BorderStyle = BorderStyle.FixedSingle; 
            txtContrasena.Text = "Contraseña";
            txtContrasena.UseSystemPasswordChar = false; 
            txtContrasena.GotFocus += (s, e) =>
            {
                if (txtContrasena.Text == "Contraseña")
                {
                    txtContrasena.Text = "";
                    // ocultamos caracteres modo contraseña 
                    txtContrasena.UseSystemPasswordChar = true;
                    txtContrasena.ForeColor = Color.Black;
                }
            };
            txtContrasena.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtContrasena.Text))
                {
                    txtContrasena.Text = "Contraseña";
                    txtContrasena.UseSystemPasswordChar = false;
                    txtContrasena.ForeColor = Color.Gray;
                }
            };
            pnlContenedorMain.Controls.Add(txtContrasena); //ingresamos al panel
            top += 60;

            //opciones
            CrearOpciones(top); 
            top += 50;

            //----------- boton login -----------//
            Button btnIniciar = new Button();
            btnIniciar.Text = "Iniciar";
            btnIniciar.Cursor = Cursors.Hand; 
            btnIniciar.Width = pnlContenedorMain.Width - 40; // toma el ancho del panel y le resta 40 a sus 2 lados
            btnIniciar.Height = 50; 
            btnIniciar.Location = new Point(20, top + 20);
            // estilos del boton
            btnIniciar.BackColor = Color.FromArgb(37, 99, 235);
            btnIniciar.ForeColor = Color.White; 
            btnIniciar.FlatStyle = FlatStyle.Flat;
            btnIniciar.FlatAppearance.BorderSize = 0;
            btnIniciar.Font = new Font("Arial", 14, FontStyle.Bold);
            btnIniciar.Visible = true;
            pnlContenedorMain.Controls.Add(btnIniciar);
            top += 60;
            btnIniciar.Click += BtnIniciar_Click;


            // link crear una cuenta 
            LinkLabel linlCrearCuenta = new LinkLabel();
            linlCrearCuenta.Text = "Registrese Aqui";
            linlCrearCuenta.Font = new Font("Arial", 10, FontStyle.Regular); 
            linlCrearCuenta.ForeColor = Color.FromArgb(37, 99, 235); 
            linlCrearCuenta.AutoSize = true; 
            //centramos el link horizontalmente
            linlCrearCuenta.Location = new Point((pnlContenedorMain.Width - linlCrearCuenta.Width ) / 2, top + 30 );
            linlCrearCuenta.Visible = true;
            linlCrearCuenta.Click += LinkCrearCuenta_Clik; 
            pnlContenedorMain.Controls.Add(linlCrearCuenta); 
            

            //agregamos bringToFront
            txtUsuario.BringToFront();
            txtContrasena.BringToFront();
            linlCrearCuenta.BringToFront(); 
            btnIniciar .BringToFront();

            pnlContenedorMain.PerformLayout();
        }

        // panel recordar contraseña
        private void CrearOpciones (int top)
        {
            // panel para agrupar chek box y link 
            pnlOpciones = new Panel();
            pnlOpciones.Width = pnlContenedorMain.Width - 40;
            pnlOpciones.Height = 40; 
            pnlOpciones.Location = new Point(20, top + 10);

            // chek box recordarme contraseña
            CheckBox recordarContraseña = new CheckBox();
            recordarContraseña.Text = "Recordarme"; 
            recordarContraseña.ForeColor = Color.FromArgb(37, 99, 235); 
            recordarContraseña.AutoSize = true; 
            recordarContraseña.ForeColor = Color.Gray;

            //----link olvido su contraseña-----///
            LinkLabel linkOlvidemiContrasena = new LinkLabel();
            linkOlvidemiContrasena.Text = "Olvide mi contraseña";
            linkOlvidemiContrasena.Font = new Font("Arial", 9, FontStyle.Regular); 
            linkOlvidemiContrasena.AutoSize = true; 
            linkOlvidemiContrasena.Visible = true;
            linkOlvidemiContrasena.Location = new Point((pnlOpciones.Width - 40) - (linkOlvidemiContrasena.Width), 5 );
            //agregamos dentro del panel de opciones
            pnlOpciones.Controls.Add(recordarContraseña);
            pnlOpciones.Controls.Add( linkOlvidemiContrasena ); 
           
            pnlContenedorMain.Controls.Add( pnlOpciones );  
        }

        private void CentrarContenidoMain()
        {
            // centrar el contenido principal
            if (pnlContenedorMain != null)
            {
                pnlContenedorMain.Location = new Point(
                    Math.Max(0, (this.ClientSize.Width - pnlContenedorMain.Width) / 2),
                    Math.Max(0, (this.ClientSize.Height - pnlContenedorMain.Height) / 2)
                    ); 
            }
        }
        private void FrmLogin_Load(object sender, EventArgs e)
        {
            this.Controls.Clear();  // limpiamos la pantalla
            CargarLayout(); 
            // centrar el contenido principal
            CentrarContenidoMain(); 
        }

        private void BtnIniciar_Click(object sender, EventArgs e)
        {
            try
            {
                string usuario = txtUsuario.Text.Trim();
                string contrasena = txtContrasena.Text.Trim();
                if (usuario == "Usuario") usuario = "";
                if (contrasena == "Contraseña") contrasena = "";

                if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(contrasena))
                {
                    MessageBox.Show("Ingrese usuario y contraseña", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                LoginBLL loginBLL = new LoginBLL();
                Persona persona = loginBLL.IniciarSesion(usuario, contrasena);
                if (persona == null)
                {
                    MessageBox.Show("Credenciales incorrectas", "Login",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return; 
                }

                SesionActual.PersonaActual = persona;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex) 
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LinkCrearCuenta_Clik(object sender, EventArgs e)
        {
            using (var frmRegistro = new FrmRegistroUsuario())
            {
                frmRegistro.StartPosition = FormStartPosition.CenterScreen;
                frmRegistro.ShowDialog(this);
            }
            this.Activate();
        }
    }
}
