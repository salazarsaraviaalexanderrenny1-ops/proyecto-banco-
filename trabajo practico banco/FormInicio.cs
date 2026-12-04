using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using trabajo_practico_banco.CapaEntidad;
using trabajo_practico_banco.CapaNegocio;

namespace trabajo_practico_banco
{
    public partial class FormInicio : Form
    {
        private readonly string usuario;
        private readonly CN_Movimiento movimientosServicio = new CN_Movimiento();
        private readonly CN_Presupuesto presupuestoServicio = new CN_Presupuesto();
        private int periodoPresupuestoId;
        private ComboBox cmbTipo;
        private ComboBox cmbCategoria;
        private TextBox txtDescripcion;
        private NumericUpDown nudMonto;
        private DataGridView dgvMovimientos;
        private Label lblSaldo;
        private Label lblResumen;
        private DateTimePicker dtpDesde;
        private DateTimePicker dtpHasta;
        private NumericUpDown nudPresupuesto;
        private TextBox txtGastoDescripcion;
        private NumericUpDown nudGasto;
        private DataGridView dgvGastos;
        private Label lblResumenPresupuesto;

        public FormInicio() : this(string.Empty)
        {
        }

        public FormInicio(string usuario)
        {
            this.usuario = usuario;
            InitializeComponent();
            lblBienvenida.Text = "Hola, " + usuario;
            Load += FormInicio_Load;
        }

        private void BtnActualizar_Click(object sender, EventArgs e)
        {
            CargarMovimientos();
        }

        private void CmbTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarCategorias();
        }

        private void CargarCategorias()
        {
            if (cmbCategoria == null || cmbTipo == null || cmbTipo.SelectedItem == null)
                return;

            cmbCategoria.Items.Clear();

            if (Convert.ToString(cmbTipo.SelectedItem) == "Ingreso")
                cmbCategoria.Items.AddRange(new object[] { "Sueldo", "Becas", "Ventas", "Otros" });
            else
                cmbCategoria.Items.AddRange(new object[] { "Alimentación", "Transporte", "Servicios", "Otros" });

            cmbCategoria.SelectedIndex = 0;
        }

        private void FormInicio_Load(object sender, EventArgs e)
        {
            if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            try
            {
                CargarMovimientos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo cargar el historial. Revisa la base de datos.\r\n\r\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            try
            {
                CargarPresupuesto();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo cargar el presupuesto. Revisa la base de datos.\r\n\r\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarPresupuesto()
        {
            PresupuestoPeriodo periodo = presupuestoServicio.ObtenerPeriodo(usuario);
            if (periodo != null)
            {
                periodoPresupuestoId = periodo.Id;
                dtpDesde.Value = periodo.Desde;
                dtpHasta.Value = periodo.Hasta;
                nudPresupuesto.Value = Math.Min(nudPresupuesto.Maximum, periodo.MontoTotal);
            }

            CargarGastosPresupuesto();
        }

        private void BtnGuardarPresupuesto_Click(object sender, EventArgs e)
        {
            try
            {
                periodoPresupuestoId = presupuestoServicio.GuardarPeriodo(
                    usuario, dtpDesde.Value.Date, dtpHasta.Value.Date, nudPresupuesto.Value);
                CargarGastosPresupuesto();
                MessageBox.Show("Presupuesto guardado.", "Guardado",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "No se pudo guardar",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRegistrarGasto_Click(object sender, EventArgs e)
        {
            try
            {
                presupuestoServicio.RegistrarGasto(
                    periodoPresupuestoId, txtGastoDescripcion.Text, nudGasto.Value);
                txtGastoDescripcion.Clear();
                nudGasto.Value = 0;
                CargarGastosPresupuesto();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "No se pudo registrar el gasto",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEliminarGasto_Click(object sender, EventArgs e)
        {
            if (dgvGastos.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un gasto de la lista.", "Dato requerido",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int id = Convert.ToInt32(dgvGastos.CurrentRow.Cells["gastoId"].Value);
            if (MessageBox.Show("¿Eliminar el gasto seleccionado?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                presupuestoServicio.EliminarGasto(id);
                CargarGastosPresupuesto();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "No se pudo eliminar",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarGastosPresupuesto()
        {
            List<GastoPresupuesto> gastos = presupuestoServicio.ListarGastos(periodoPresupuestoId);
            decimal gastado = 0;

            dgvGastos.Rows.Clear();
            foreach (GastoPresupuesto gasto in gastos)
            {
                gastado += gasto.Monto;
                dgvGastos.Rows.Add(
                    gasto.Id,
                    gasto.Descripcion,
                    gasto.Monto.ToString("N2"),
                    gasto.Fecha.ToString("dd/MM/yyyy HH:mm"));
            }

            decimal disponible = nudPresupuesto.Value - gastado;
            lblResumenPresupuesto.Text = "Presupuesto: Bs. " + nudPresupuesto.Value.ToString("N2")
                + "     Gastado: Bs. " + gastado.ToString("N2")
                + "     Disponible: Bs. " + disponible.ToString("N2");
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (nudMonto.Value <= 0)
            {
                MessageBox.Show("Escribe un monto mayor que cero.", "Dato requerido",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                Movimiento movimiento = new Movimiento
                {
                    Tipo = Convert.ToString(cmbTipo.SelectedItem),
                    Categoria = Convert.ToString(cmbCategoria.SelectedItem),
                    Descripcion = txtDescripcion.Text.Trim(),
                    Monto = nudMonto.Value,
                    Fecha = DateTime.Now
                };

                movimientosServicio.Registrar(usuario, movimiento);
                txtDescripcion.Clear();
                nudMonto.Value = 0;
                CargarMovimientos();

                MessageBox.Show("El movimiento se guardó correctamente.", "Guardado",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo guardar el movimiento.\r\n\r\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarMovimientos()
        {
            List<Movimiento> lista = movimientosServicio.Listar(usuario);
            decimal ingresos = 0;
            decimal gastos = 0;

            dgvMovimientos.Rows.Clear();

            foreach (Movimiento movimiento in lista)
            {
                if (movimiento.Tipo == "Ingreso")
                    ingresos += movimiento.Monto;
                else
                    gastos += movimiento.Monto;

                dgvMovimientos.Rows.Add(
                    movimiento.Id,
                    movimiento.Tipo,
                    movimiento.Categoria,
                    movimiento.Descripcion,
                    movimiento.Monto.ToString("N2"),
                    movimiento.Fecha == DateTime.MinValue
                        ? "Sin fecha"
                        : movimiento.Fecha.ToString("dd/MM/yyyy HH:mm"));
            }

            decimal saldo = movimientosServicio.ObtenerSaldo(usuario);
            lblSaldo.Text = "Saldo disponible: Bs. " + saldo.ToString("N2");
            lblResumen.Text = "Ingresos: Bs. " + ingresos.ToString("N2")
                + "     Gastos: Bs. " + gastos.ToString("N2");
        }
    }
}
