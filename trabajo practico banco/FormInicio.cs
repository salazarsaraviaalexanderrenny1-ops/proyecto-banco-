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
        private ComboBox listaTipo;
        private ComboBox listaCategoria;
        private TextBox cuadroTextoDescripcion;
        private NumericUpDown selectorNumericoMonto;
        private DataGridView tablaMovimientos;
        private Label etiquetaSaldo;
        private Label etiquetaResumen;
        private DateTimePicker selectorFechaDesde;
        private DateTimePicker selectorFechaHasta;
        private NumericUpDown selectorNumericoPresupuesto;
        private TextBox cuadroTextoGastoDescripcion;
        private NumericUpDown selectorNumericoGasto;
        private DataGridView tablaGastos;
        private Label etiquetaResumenPresupuesto;

        public FormInicio() : this(string.Empty)
        {
        }

        public FormInicio(string usuario)
        {
            this.usuario = usuario;
            InitializeComponent();
            etiquetaBienvenida.Text = "Hola, " + usuario;
            Load += FormInicio_Load;
        }

        private void BotonActualizar_Click(object sender, EventArgs e)
        {
            CargarMovimientos();
        }

        private void ListaTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarCategorias();
        }

        private void CargarCategorias()
        {
            if (listaCategoria == null || listaTipo == null || listaTipo.SelectedItem == null)
                return;

            listaCategoria.Items.Clear();

            if (Convert.ToString(listaTipo.SelectedItem) == "Ingreso")
                listaCategoria.Items.AddRange(new object[] { "Sueldo", "Becas", "Ventas", "Otros" });
            else
                listaCategoria.Items.AddRange(new object[] { "Alimentación", "Transporte", "Servicios", "Otros" });

            listaCategoria.SelectedIndex = 0;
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
                selectorFechaDesde.Value = periodo.Desde;
                selectorFechaHasta.Value = periodo.Hasta;
                selectorNumericoPresupuesto.Value = Math.Min(selectorNumericoPresupuesto.Maximum, periodo.MontoTotal);
            }

            CargarGastosPresupuesto();
        }

        private void BotonGuardarPresupuesto_Click(object sender, EventArgs e)
        {
            try
            {
                periodoPresupuestoId = presupuestoServicio.GuardarPeriodo(
                    usuario, selectorFechaDesde.Value.Date, selectorFechaHasta.Value.Date, selectorNumericoPresupuesto.Value);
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

        private void BotonRegistrarGasto_Click(object sender, EventArgs e)
        {
            try
            {
                presupuestoServicio.RegistrarGasto(
                    periodoPresupuestoId, cuadroTextoGastoDescripcion.Text, selectorNumericoGasto.Value);
                cuadroTextoGastoDescripcion.Clear();
                selectorNumericoGasto.Value = 0;
                CargarGastosPresupuesto();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "No se pudo registrar el gasto",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BotonEliminarGasto_Click(object sender, EventArgs e)
        {
            if (tablaGastos.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un gasto de la lista.", "Dato requerido",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int id = Convert.ToInt32(tablaGastos.CurrentRow.Cells["gastoIdentificador"].Value);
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

            tablaGastos.Rows.Clear();
            foreach (GastoPresupuesto gasto in gastos)
            {
                gastado += gasto.Monto;
                tablaGastos.Rows.Add(
                    gasto.Id,
                    gasto.Descripcion,
                    gasto.Monto.ToString("N2"),
                    gasto.Fecha.ToString("dd/MM/yyyy HH:mm"));
            }

            decimal disponible = selectorNumericoPresupuesto.Value - gastado;
            etiquetaResumenPresupuesto.Text = "Presupuesto: Bs. " + selectorNumericoPresupuesto.Value.ToString("N2")
                + "     Gastado: Bs. " + gastado.ToString("N2")
                + "     Disponible: Bs. " + disponible.ToString("N2");
        }

        private void BotonGuardarMovimiento_Click(object sender, EventArgs e)
        {
            if (selectorNumericoMonto.Value <= 0)
            {
                MessageBox.Show("Escribe un monto mayor que cero.", "Dato requerido",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                Movimiento movimiento = new Movimiento
                {
                    Tipo = Convert.ToString(listaTipo.SelectedItem),
                    Categoria = Convert.ToString(listaCategoria.SelectedItem),
                    Descripcion = cuadroTextoDescripcion.Text.Trim(),
                    Monto = selectorNumericoMonto.Value,
                    Fecha = DateTime.Now
                };

                movimientosServicio.Registrar(usuario, movimiento);
                cuadroTextoDescripcion.Clear();
                selectorNumericoMonto.Value = 0;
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

            tablaMovimientos.Rows.Clear();

            foreach (Movimiento movimiento in lista)
            {
                if (movimiento.Tipo == "Ingreso")
                    ingresos += movimiento.Monto;
                else
                    gastos += movimiento.Monto;

                tablaMovimientos.Rows.Add(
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
            etiquetaSaldo.Text = "Saldo disponible: Bs. " + saldo.ToString("N2");
            etiquetaResumen.Text = "Ingresos: Bs. " + ingresos.ToString("N2")
                + "     Gastos: Bs. " + gastos.ToString("N2");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
        "¿Desea cerrar sesión?",
        "Cerrar sesión",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question
    );

            if (respuesta == DialogResult.Yes)
            {
                Form1 login = new Form1();
                login.Show();

                this.Close();
            }

        }
    }
}

