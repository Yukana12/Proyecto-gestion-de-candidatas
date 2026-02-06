using CapadeNegocios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapadeEntidades;
using System.Windows.Media.Animation;

namespace capadePresentacion.Controles
{
    public partial class UcListadoCandidatas : UserControl
    {
        //paneles 
        private Panel pnlContenedor;
        private FlowLayoutPanel flpContenedor;
        // Mantener referencia al Timer para evitar CallbackOnCollectedDelegate
        private System.Windows.Forms.Timer _animTimer;

        public UcListadoCandidatas()
        {
            InitializeComponent();
            ConstruirLayout();
            CentrarPanel();
            //cargarTarjetas(); 
        }
        private void ConstruirLayout()
        {
            this.Dock = DockStyle.Fill;

            pnlContenedor = new Panel();
            pnlContenedor.Size = new Size(1050, 700);
            pnlContenedor.BackColor = Color.White;
            pnlContenedor.Anchor = AnchorStyles.None;
            //pnlContenedor.Padding = new Padding(20);


            flpContenedor = new FlowLayoutPanel();
            flpContenedor.Dock = DockStyle.Fill;
            flpContenedor.AutoScroll = true;
            flpContenedor.WrapContents = true;
            flpContenedor.FlowDirection = FlowDirection.LeftToRight;

            flpContenedor.BringToFront();

            this.Controls.Add(pnlContenedor); 
            pnlContenedor.Controls.Add(flpContenedor);

            this.Resize += (s, e) => CentrarPanel();
            cargarTarjetas(); 
        }
        private void CentrarPanel()
        {
            if (pnlContenedor == null || this.Parent == null) return;

            Rectangle area = this.Parent.DisplayRectangle;
            pnlContenedor.Left = area.Left + Math.Max(0, (area.Width - pnlContenedor.Width) / 2);

            int offsetTop = 10;
            pnlContenedor.Top = area.Top + offsetTop + Math.Max(0, (area.Height - pnlContenedor.Height) / 2);
        }
        private void cargarTarjetas()
        {
            if(flpContenedor == null) return;
            flpContenedor.Controls.Clear();

            CandidataBLL candidataBLL = new CandidataBLL(); 
            List<ListadoCandidatas> listaCandidatas = candidataBLL.ObtenerListadoCandidatasConFotoBLL();

            foreach (var candidata in listaCandidatas)
            {
                UcTarjetasListadoCandidatas tarjetas = new UcTarjetasListadoCandidatas();
                tarjetas.SetDatos(
                    candidata.CandidataID,
                    candidata.NombreCompleto, 
                    candidata.Carrera, 
                    candidata.SemestreActual, 
                    candidata.RutaFoto);

                //eventos
                tarjetas.solicitarEliminarCandidata += (id) =>
                {
                    DialogResult resultado = MessageBox.Show("¿Seguro que desea eliminar a esta candidata?",
                        "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (resultado == DialogResult.Yes)
                    {
                        try
                        {
                            bool ok = candidataBLL.EliminarCandidataBLL(id);
                            MessageBox.Show("Candidata eliminada correctamente.");
                            AnimarEliminarControl(tarjetas);
                            //cargarTarjetas();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }

                };
                tarjetas.solicitarEditarCandidata += (id) => AbrirEditar(id); 

                flpContenedor.Controls.Add(tarjetas);
            }
        }
        private void AbrirEditar(int candidataID)
        {
            pnlContenedor.Controls.Clear();
            var ucFormularioCandidata = new UcFormularioCandidata1();
            ucFormularioCandidata.Dock = DockStyle.Fill;
            pnlContenedor.Controls.Add(ucFormularioCandidata);
            ucFormularioCandidata.CargarFormularioParaEditar(candidataID);
        }
        private void AnimarEliminarControl(Control ctrl, Action onFinish = null)
        {
            if (ctrl == null) return;

            Control parent = ctrl.Parent;
            if (parent == null) return;

            // Guardar estado inicial
            int x0 = ctrl.Left;
            int y0 = ctrl.Top;
            int w0 = ctrl.Width;
            int h0 = ctrl.Height;

            // Config animación
            int pasos = 18;        // 15-25 se ve bien
            int intervalo = 15;    // ms
            int slidePx = 80;      // cuánto se “va” a la derecha

            int paso = 0;

            // Highlight rojo suave
            Color colorInicio = ctrl.BackColor;
            Color colorFin = Color.FromArgb(255, 230, 230);

            parent.SuspendLayout(); // evita reacomodos bruscos durante la animación

            // Asegurar que el timer se refiere desde el campo de instancia
            if (_animTimer != null)
            {
                try
                {
                    _animTimer.Stop();
                    _animTimer.Dispose();
                }
                catch { }
                _animTimer = null;
            }

            _animTimer = new System.Windows.Forms.Timer();
            _animTimer.Interval = intervalo;

            _animTimer.Tick += (s, e) =>
            {
                paso++;
                double t = (double)paso / pasos;  // 0..1

                // easing suave (cubic)
                double ease = 1 - Math.Pow(1 - t, 3);

                // 1) Slide a la derecha
                ctrl.Left = x0 + (int)(slidePx * ease);

                // 2) Shrink (reduce altura)
                int nuevoAlto = (int)(h0 * (1 - ease));
                ctrl.Height = Math.Max(0, nuevoAlto);

                // 3) Highlight rojo (interpolación simple)
                int r = (int)(colorInicio.R + (colorFin.R - colorInicio.R) * ease);
                int g = (int)(colorInicio.G + (colorFin.G - colorInicio.G) * ease);
                int b = (int)(colorInicio.B + (colorFin.B - colorInicio.B) * ease);
                ctrl.BackColor = Color.FromArgb(r, g, b);

                // opcional: también reducir ancho un poquito (da efecto "desaparece")
                ctrl.Width = Math.Max(0, (int)(w0 * (1 - (ease * 0.25))));

                if (paso >= pasos || ctrl.Height <= 0)
                {
                    // parar y limpiar timer de forma segura
                    try
                    {
                        _animTimer.Stop();
                        _animTimer.Dispose();
                    }
                    catch { }
                    _animTimer = null;

                    // Quitar del contenedor
                    parent.Controls.Remove(ctrl);
                    ctrl.Dispose();

                    parent.ResumeLayout(true);

                    onFinish?.Invoke();
                }
            };

            _animTimer.Start();
        }

        private void UcListadoCandidatas_Load(object sender, EventArgs e)
        {

        }
    }
}
