using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace capadePresentacion.Controles
{
    public partial class UcOpcionesCandidata : UserControl
    {
        private Panel pnlContendor;
        private FlowLayoutPanel flpOpciones; 

        public event Action SolicitarRegistroCandidata;
        public event Action SolicitarListadoCandidatas;
        public event Action SolicitarGaleriaCandidatas;

        public UcOpcionesCandidata()
        {
            InitializeComponent();
            ConstruirLayout(); 
        }
        private void ConstruirLayout()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.WhiteSmoke;
            // Configurar el Panel contenedor
            pnlContendor = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Size = new Size(700, 600),
                Anchor = AnchorStyles.None
            }; 
            // Configurar el FlowLayoutPanel para las opciones
            flpOpciones = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,   
                AutoScroll = true,
                Padding = new Padding(20),
            };
            // Agregar el FlowLayoutPanel al Panel contenedor

           
            pnlContendor.Controls.Add(flpOpciones);
            flpOpciones.Controls.Add(CrearTarjetaOpciones("Registrar",
                "Registrar una nueva candidata con su fotografía, dignidad y álbum personal.",
                "Registrar", BtnRegistrar_Click ));
            flpOpciones.Controls.Add(CrearTarjetaOpciones("Listado de candidatas",
                "Visualizar el listado general de candidatas registradas, con acceso rápido para editar información o eliminar registros existentes.",
                "Ver candidatas", BtnListadoCandidatas_Click));
            flpOpciones.Controls.Add(CrearTarjetaOpciones("Galería",
            "Explorar las galerías fotográficas de las candidatas, incluyendo álbumes personales y álbumes virtuales por dignidad.",
            "Abrir", BtnGaleriaCandidatas_Click));
            //flpOpciones.Controls.Add(CrearTarjetaOpciones("Listado de candidatas",
            //    "Visualizar el listado general de candidatas registradas, con acceso rápido para editar información o eliminar registros existentes.",
            //    "Buscar"));

            // Agregar el Panel contenedor al UserControl
            this.Controls.Add(pnlContendor);

            this.Resize += (s, e) => CentrarPanel(); 
        }   
        private void BtnRegistrar_Click(object sender, EventArgs e)
        {
            SolicitarRegistroCandidata?.Invoke();
        }
        private void BtnListadoCandidatas_Click(object sender, EventArgs e)
        {
            SolicitarListadoCandidatas?.Invoke();
        }
        private void BtnGaleriaCandidatas_Click(object sender, EventArgs e)
        {
            SolicitarGaleriaCandidatas?.Invoke();
        }

        private Panel CrearTarjetaOpciones(string titulo, string descripcion, string opcion, EventHandler clikHandler)
        {
            Panel tarjeta = new Panel
            {
                Width = 240,
                Height = 180,
                BackColor = Color.White,
                Margin = new Padding(20)
            };
            Panel pnlTitulo = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = Color.FromArgb(25, 42, 86),
            };
            Label lblTitulo = new Label
            {
                Text = titulo,
                Font = new Font("Arial", 12, FontStyle.Bold),
                AutoSize = false,
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill 
            };
            pnlTitulo.Controls.Add(lblTitulo);

            Panel pnlDescripcion = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(240, 242, 245)
            };

            Label lblDescripcion = new Label
            {
                Text = descripcion,
                Font = new Font("Arial", 10, FontStyle.Regular),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.Black,
                Dock = DockStyle.Fill
            };
            pnlDescripcion.Controls.Add(lblDescripcion);

            Button btnAccion = new Button
            {
                BackColor = Color.FromArgb(52, 6, 219),
                Font = new Font("Arial", 10, FontStyle.Bold),   
                ForeColor = Color.White,
                Text = opcion,
                Dock = DockStyle.Bottom,
                Cursor = Cursors.Hand,
                Height = 40, 
                TextAlign = ContentAlignment.MiddleCenter
            }; 
            btnAccion.Click += clikHandler;
            tarjeta.Controls.Add(pnlDescripcion);
            tarjeta.Controls.Add(pnlTitulo);
            tarjeta.Controls.Add(btnAccion); 

            return tarjeta; 
        }

        private void CentrarPanel()
        {
            pnlContendor.Left = (this.ClientSize.Width - pnlContendor.ClientSize.Width) / 2; 
            pnlContendor.Top = (this.ClientSize.Height - pnlContendor.ClientSize.Height) / 2;
        }

        private void UcOpcionesCandidata_Load(object sender, EventArgs e)
        {

        }
    }
}
