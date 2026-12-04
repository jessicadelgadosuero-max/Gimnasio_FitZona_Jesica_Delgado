using System;
using System.Windows.Forms;

namespace Inscripcion_en_el_gimnasio_FitZona
{
    public partial class Form1 : Form
    {
        // Precios de los planes
        const decimal basico = 1200;
        const decimal estandar = 1800;
        const decimal premium = 2500;

        // Precios de los servicios
        const decimal entrenador = 1000;
        const decimal casillero = 300;
        const decimal spinning = 500;

        public Form1()
        {
            InitializeComponent();

            grpServicios.Enabled = false;
            pnlResumen.Visible = false;

            btnCalcular.Click += btnCalcular_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            btnSalir.Click += btnSalir_Click;

            rbBasico.CheckedChanged += Plan_CheckedChanged;
            rbEstandar.CheckedChanged += Plan_CheckedChanged;
            rbPremium.CheckedChanged += Plan_CheckedChanged;
        }

        // Habilitar los servicios al seleccionar un plan
        private void Plan_CheckedChanged(object sender, EventArgs e)
        {
            if (rbBasico.Checked || rbEstandar.Checked || rbPremium.Checked)
            {
                grpServicios.Enabled = true;
            }
            else
            {
                grpServicios.Enabled = false;
                chkEntrenador.Checked = false;
                chkCasillero.Checked = false;
                chkSpinning.Checked = false;
            }
        }

        // Calcular el pago de la inscripción
        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text.Trim() == "")
            {
                MessageBox.Show("Debe ingresar el nombre del cliente.");
                txtNombre.Focus();
                return;
            }

            if (txtTelefono.Text.Trim() == "")
            {
                MessageBox.Show("Debe ingresar el teléfono del cliente.");
                txtTelefono.Focus();
                return;
            }

            if (!rbBasico.Checked && !rbEstandar.Checked && !rbPremium.Checked)
            {
                MessageBox.Show("Debe seleccionar un plan.");
                return;
            }

            if (!rbEfectivo.Checked && !rbTarjeta.Checked && !rbTransferencia.Checked)
            {
                MessageBox.Show("Debe seleccionar una forma de pago.");
                return;
            }

            decimal precioPlan = 0;
            decimal subtotal;
            decimal descuento = 0;
            decimal recargo = 0;
            decimal total;

            // Obtener el precio del plan
            if (rbBasico.Checked)
            {
                precioPlan = basico;
            }
            else if (rbEstandar.Checked)
            {
                precioPlan = estandar;
            }
            else if (rbPremium.Checked)
            {
                precioPlan = premium;
            }

            // Sumar los servicios seleccionados
            subtotal = precioPlan;

            if (chkEntrenador.Checked)
            {
                subtotal += entrenador;
            }

            if (chkCasillero.Checked)
            {
                subtotal += casillero;
            }

            if (chkSpinning.Checked)
            {
                subtotal += spinning;
            }

            // Aplicar descuento o recargo
            if (rbEfectivo.Checked)
            {
                descuento = subtotal * 0.05m;
            }
            else if (rbTarjeta.Checked)
            {
                recargo = subtotal * 0.03m;
            }

            // Calcular el total
            total = subtotal - descuento + recargo;

            // Mostrar los resultados
            lblSubtotal.Text = "RD$ " + subtotal.ToString("N2");
            lblDescuento.Text = "RD$ " + descuento.ToString("N2");
            lblRecargo.Text = "RD$ " + recargo.ToString("N2");
            lblTotal.Text = "RD$ " + total.ToString("N2");

            pnlResumen.Visible = true;

            MessageBox.Show("El cálculo se realizó correctamente.");
        }

        // Limpiar el formulario
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtTelefono.Clear();

            nudEdad.Value = nudEdad.Minimum;

            rbBasico.Checked = false;
            rbEstandar.Checked = false;
            rbPremium.Checked = false;

            chkEntrenador.Checked = false;
            chkCasillero.Checked = false;
            chkSpinning.Checked = false;

            rbEfectivo.Checked = false;
            rbTarjeta.Checked = false;
            rbTransferencia.Checked = false;

            grpServicios.Enabled = false;
            pnlResumen.Visible = false;

            lblSubtotal.Text = "RD$ 0.00";
            lblDescuento.Text = "RD$ 0.00";
            lblRecargo.Text = "RD$ 0.00";
            lblTotal.Text = "RD$ 0.00";

            txtNombre.Focus();

            MessageBox.Show("El formulario se ha limpiado correctamente.");
        }

        // Salir del programa
        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de que desea salir del programa?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        // Eventos creados por el diseñador

        private void grpCliente_Enter(object sender, EventArgs e)
        {
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
        }
    }
} 
