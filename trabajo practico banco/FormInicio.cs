using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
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

        // Controles RF 14: Buscar movimientos
        private CheckBox checkFiltrarFechas;
        private DateTimePicker filtroFechaDesde;
        private DateTimePicker filtroFechaHasta;
        private ComboBox filtroCategoria;
        private Button botonBuscarMovimientos;
        private Button botonLimpiarFiltros;

        // Controles RF 16: Generar reportes
        private TabPage pestanaReportes;
        private ComboBox comboTipoReporte;
        private ComboBox comboMesReporte;
        private NumericUpDown numericAnioReporte;
        private Button botonGenerarReporte;
        private Button botonExportarReporte;
        private Label etiquetaResumenReporte;
        private DataGridView tablaReporte;
        private List<Movimiento> movimientosReporteActual = new List<Movimiento>();

        public FormInicio() : this(string.Empty)
        {
        }

        public FormInicio(string usuario)
        {
            this.usuario = usuario;
            InitializeComponent();
            ConfigurarModuloMovimientosYReportes();
            etiquetaBienvenida.Text = "Hola, " + usuario;
            Load += FormInicio_Load;
        }

        private void ConfigurarModuloMovimientosYReportes()
        {
            // --- RF 14: Controles de búsqueda en pestanaHistorial ---
            checkFiltrarFechas = new CheckBox
            {
                Text = "Filtrar por fechas:",
                Location = new Point(20, 46),
                AutoSize = true
            };

            filtroFechaDesde = new DateTimePicker
            {
                Format = DateTimePickerFormat.Short,
                Location = new Point(145, 43),
                Size = new Size(105, 23),
                Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1)
            };

            Label lblAl = new Label
            {
                Text = "al",
                Location = new Point(256, 47),
                AutoSize = true
            };

            filtroFechaHasta = new DateTimePicker
            {
                Format = DateTimePickerFormat.Short,
                Location = new Point(276, 43),
                Size = new Size(105, 23),
                Value = DateTime.Now
            };

            Label lblCat = new Label
            {
                Text = "Categoría:",
                Location = new Point(395, 47),
                AutoSize = true
            };

            filtroCategoria = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(460, 43),
                Size = new Size(135, 23)
            };
            filtroCategoria.Items.AddRange(new object[]
            {
                "Todas", "Sueldo", "Becas", "Ventas", "Alimentación", "Transporte", "Servicios", "Otros"
            });
            filtroCategoria.SelectedIndex = 0;

            botonBuscarMovimientos = new Button
            {
                Text = "Buscar",
                Location = new Point(605, 41),
                Size = new Size(85, 27)
            };
            botonBuscarMovimientos.Click += BotonBuscarMovimientos_Click;

            botonLimpiarFiltros = new Button
            {
                Text = "Ver todos",
                Location = new Point(698, 41),
                Size = new Size(85, 27)
            };
            botonLimpiarFiltros.Click += BotonLimpiarFiltros_Click;

            pestanaHistorial.Controls.Add(checkFiltrarFechas);
            pestanaHistorial.Controls.Add(filtroFechaDesde);
            pestanaHistorial.Controls.Add(lblAl);
            pestanaHistorial.Controls.Add(filtroFechaHasta);
            pestanaHistorial.Controls.Add(lblCat);
            pestanaHistorial.Controls.Add(filtroCategoria);
            pestanaHistorial.Controls.Add(botonBuscarMovimientos);
            pestanaHistorial.Controls.Add(botonLimpiarFiltros);

            if (tablaMovimientos.Top < 78)
            {
                int desplazamiento = 78 - tablaMovimientos.Top;
                tablaMovimientos.Top = 78;
                tablaMovimientos.Height = Math.Max(150, tablaMovimientos.Height - desplazamiento);
            }

            // --- RF 16: Nueva pestaña de Reportes ---
            pestanaReportes = new TabPage("Reportes");
            pestanaReportes.BackColor = Color.White;

            Label lblPeriodo = new Label
            {
                Text = "Tipo de reporte:",
                Location = new Point(20, 20),
                AutoSize = true
            };

            comboTipoReporte = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(120, 17),
                Size = new Size(115, 23)
            };
            comboTipoReporte.Items.AddRange(new object[] { "Mensual", "Anual" });
            comboTipoReporte.SelectedIndex = 0;
            comboTipoReporte.SelectedIndexChanged += (s, e) =>
            {
                comboMesReporte.Enabled = (comboTipoReporte.SelectedIndex == 0);
            };

            Label lblMes = new Label
            {
                Text = "Mes:",
                Location = new Point(250, 20),
                AutoSize = true
            };

            comboMesReporte = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(288, 17),
                Size = new Size(120, 23)
            };
            comboMesReporte.Items.AddRange(new object[]
            {
                "Enero", "Febrero", "Marzo", "Abril", "Mayo", "Junio",
                "Julio", "Agosto", "Septiembre", "Octubre", "Noviembre", "Diciembre"
            });
            comboMesReporte.SelectedIndex = DateTime.Now.Month - 1;

            Label lblAnio = new Label
            {
                Text = "Año:",
                Location = new Point(422, 20),
                AutoSize = true
            };

            numericAnioReporte = new NumericUpDown
            {
                Location = new Point(458, 17),
                Size = new Size(75, 23),
                Minimum = 2000,
                Maximum = 2100,
                Value = DateTime.Now.Year
            };

            botonGenerarReporte = new Button
            {
                Text = "Generar reporte",
                Location = new Point(550, 15),
                Size = new Size(125, 27)
            };
            botonGenerarReporte.Click += BotonGenerarReporte_Click;

            botonExportarReporte = new Button
            {
                Text = "Descargar CSV",
                Location = new Point(685, 15),
                Size = new Size(120, 27)
            };
            botonExportarReporte.Click += BotonExportarReporte_Click;

            etiquetaResumenReporte = new Label
            {
                Text = "Selecciona un período y presiona 'Generar reporte'.",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Location = new Point(20, 55),
                AutoSize = true
            };

            tablaReporte = new DataGridView
            {
                Location = new Point(20, 85),
                Size = new Size(820, 320),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White
            };
            tablaReporte.Columns.Add("repFecha", "Fecha");
            tablaReporte.Columns.Add("repTipo", "Tipo");
            tablaReporte.Columns.Add("repCategoria", "Categoría");
            tablaReporte.Columns.Add("repDescripcion", "Descripción");
            tablaReporte.Columns.Add("repMonto", "Monto (Bs.)");

            pestanaReportes.Controls.Add(lblPeriodo);
            pestanaReportes.Controls.Add(comboTipoReporte);
            pestanaReportes.Controls.Add(lblMes);
            pestanaReportes.Controls.Add(comboMesReporte);
            pestanaReportes.Controls.Add(lblAnio);
            pestanaReportes.Controls.Add(numericAnioReporte);
            pestanaReportes.Controls.Add(botonGenerarReporte);
            pestanaReportes.Controls.Add(botonExportarReporte);
            pestanaReportes.Controls.Add(etiquetaResumenReporte);
            pestanaReportes.Controls.Add(tablaReporte);

            controlPestanas.TabPages.Add(pestanaReportes);
        }

        private void BotonBuscarMovimientos_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime? desde = checkFiltrarFechas.Checked ? filtroFechaDesde.Value.Date : (DateTime?)null;
                DateTime? hasta = checkFiltrarFechas.Checked ? filtroFechaHasta.Value.Date : (DateTime?)null;
                string categoria = Convert.ToString(filtroCategoria.SelectedItem);

                List<Movimiento> filtrados = movimientosServicio.Buscar(usuario, desde, hasta, categoria);
                MostrarListaEnTablaMovimientos(filtrados);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al buscar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BotonLimpiarFiltros_Click(object sender, EventArgs e)
        {
            checkFiltrarFechas.Checked = false;
            filtroCategoria.SelectedIndex = 0;
            CargarMovimientos();
        }

        private void BotonGenerarReporte_Click(object sender, EventArgs e)
        {
            try
            {
                int anio = (int)numericAnioReporte.Value;
                DateTime desde;
                DateTime hasta;

                if (comboTipoReporte.SelectedIndex == 0)
                {
                    int mes = comboMesReporte.SelectedIndex + 1;
                    desde = new DateTime(anio, mes, 1);
                    hasta = new DateTime(anio, mes, DateTime.DaysInMonth(anio, mes));
                }
                else
                {
                    desde = new DateTime(anio, 1, 1);
                    hasta = new DateTime(anio, 12, 31);
                }

                movimientosReporteActual = movimientosServicio.Buscar(usuario, desde, hasta, "Todas");
                tablaReporte.Rows.Clear();

                decimal totalIngresos = 0;
                decimal totalGastos = 0;

                foreach (Movimiento mov in movimientosReporteActual)
                {
                    if (mov.Tipo == "Ingreso")
                        totalIngresos += mov.Monto;
                    else
                        totalGastos += mov.Monto;

                    tablaReporte.Rows.Add(
                        mov.Fecha.ToString("dd/MM/yyyy HH:mm"),
                        mov.Tipo,
                        mov.Categoria,
                        mov.Descripcion,
                        mov.Monto.ToString("N2"));
                }

                decimal balance = totalIngresos - totalGastos;
                etiquetaResumenReporte.Text = string.Format(
                    "Período: {0:dd/MM/yyyy} al {1:dd/MM/yyyy}   |   Ingresos: Bs. {2:N2}   |   Gastos: Bs. {3:N2}   |   Balance: Bs. {4:N2}",
                    desde, hasta, totalIngresos, totalGastos, balance);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo generar el reporte.\r\n\r\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BotonExportarReporte_Click(object sender, EventArgs e)
        {
            if (movimientosReporteActual == null || movimientosReporteActual.Count == 0)
            {
                MessageBox.Show("Primero genera un reporte con datos para poder descargarlo.",
                    "Sin datos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog dialogoGuardar = new SaveFileDialog())
            {
                dialogoGuardar.Filter = "Archivo CSV (*.csv)|*.csv";
                dialogoGuardar.FileName = "Reporte_Financiero_" + DateTime.Now.ToString("yyyyMMdd") + ".csv";

                if (dialogoGuardar.ShowDialog() == DialogResult.OK)
                {
                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine("Fecha;Tipo;Categoria;Descripcion;Monto");

                    decimal ingresos = 0;
                    decimal gastos = 0;

                    foreach (Movimiento m in movimientosReporteActual)
                    {
                        if (m.Tipo == "Ingreso") ingresos += m.Monto;
                        else gastos += m.Monto;

                        string descLimpia = (m.Descripcion ?? "").Replace(";", ",");
                        sb.AppendLine(string.Format("{0:dd/MM/yyyy HH:mm};{1};{2};{3};{4:F2}",
                            m.Fecha, m.Tipo, m.Categoria, descLimpia, m.Monto));
                    }

                    sb.AppendLine();
                    sb.AppendLine("Total Ingresos;;;;" + ingresos.ToString("F2"));
                    sb.AppendLine("Total Gastos;;;;" + gastos.ToString("F2"));
                    sb.AppendLine("Balance Neto;;;;" + (ingresos - gastos).ToString("F2"));

                    File.WriteAllText(dialogoGuardar.FileName, sb.ToString(), Encoding.UTF8);
                    MessageBox.Show("Reporte guardado correctamente.", "Descarga completada",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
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
            MostrarListaEnTablaMovimientos(lista);
        }

        private void MostrarListaEnTablaMovimientos(List<Movimiento> lista)
        {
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
    }
}