using System;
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
        private ComboBox cmbTipo;
        private ComboBox cmbCategoria;
        private TextBox txtDescripcion;
        private NumericUpDown nudMonto;
        private DataGridView dgvMovimientos;
        private Label lblSaldo;
        private Label lblResumen;

        public FormInicio(string usuario)
        {
            this.usuario = usuario;
            InitializeComponent();
            CrearInterfaz();
            Load += FormInicio_Load;
        }

        private void CrearInterfaz()
        {
            Text = "Control de ingresos y gastos";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(900, 610);
            MinimumSize = new Size(760, 540);

            Label bienvenida = new Label();
            bienvenida.Text = "Hola, " + usuario;
            bienvenida.Font = new Font("Segoe UI", 15, FontStyle.Bold);
            bienvenida.Location = new Point(20, 15);
            bienvenida.Size = new Size(370, 34);
            Controls.Add(bienvenida);

            lblSaldo = new Label();
            lblSaldo.Text = "Saldo disponible: Bs. 0.00";
            lblSaldo.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            lblSaldo.TextAlign = ContentAlignment.MiddleRight;
            lblSaldo.Location = new Point(430, 15);
            lblSaldo.Size = new Size(445, 34);
            Controls.Add(lblSaldo);

            TabControl pestanas = new TabControl();
            pestanas.Location = new Point(20, 60);
            pestanas.Size = new Size(855, 520);
            Controls.Add(pestanas);

            TabPage tabRegistro = new TabPage("Registrar ingreso o gasto");
            TabPage tabHistorial = new TabPage("Movimientos");
            pestanas.TabPages.Add(tabRegistro);
            pestanas.TabPages.Add(tabHistorial);

            AgregarEtiqueta(tabRegistro, "Tipo:", 28, 30);
            cmbTipo = new ComboBox();
            cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipo.Items.AddRange(new object[] { "Ingreso", "Gasto" });
            cmbTipo.SelectedIndex = 0;
            cmbTipo.Location = new Point(210, 26);
            cmbTipo.Size = new Size(250, 28);
            cmbTipo.SelectedIndexChanged += CmbTipo_SelectedIndexChanged;
            tabRegistro.Controls.Add(cmbTipo);

            AgregarEtiqueta(tabRegistro, "Categoría:", 28, 78);
            cmbCategoria = new ComboBox();
            cmbCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategoria.Location = new Point(210, 74);
            cmbCategoria.Size = new Size(250, 28);
            tabRegistro.Controls.Add(cmbCategoria);
            CargarCategorias();

            AgregarEtiqueta(tabRegistro, "Descripción (opcional):", 28, 126);
            txtDescripcion = new TextBox();
            txtDescripcion.MaxLength = 255;
            txtDescripcion.Location = new Point(210, 122);
            txtDescripcion.Size = new Size(420, 27);
            tabRegistro.Controls.Add(txtDescripcion);

            AgregarEtiqueta(tabRegistro, "Monto (Bs.):", 28, 174);
            nudMonto = new NumericUpDown();
            nudMonto.DecimalPlaces = 2;
            nudMonto.Maximum = 9999999999m;
            nudMonto.ThousandsSeparator = true;
            nudMonto.Location = new Point(210, 170);
            nudMonto.Size = new Size(250, 27);
            tabRegistro.Controls.Add(nudMonto);

            Button btnGuardar = new Button();
            btnGuardar.Text = "Guardar movimiento";
            btnGuardar.Location = new Point(210, 220);
            btnGuardar.Size = new Size(180, 38);
            btnGuardar.Click += BtnGuardar_Click;
            tabRegistro.Controls.Add(btnGuardar);

            lblResumen = new Label();
            lblResumen.Text = "Ingresos: Bs. 0.00     Gastos: Bs. 0.00";
            lblResumen.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblResumen.Location = new Point(22, 18);
            lblResumen.Size = new Size(600, 30);
            tabHistorial.Controls.Add(lblResumen);

            Button btnActualizar = new Button();
            btnActualizar.Text = "Actualizar";
            btnActualizar.Location = new Point(700, 15);
            btnActualizar.Size = new Size(120, 32);
            btnActualizar.Click += delegate { CargarMovimientos(); };
            tabHistorial.Controls.Add(btnActualizar);

            dgvMovimientos = new DataGridView();
            dgvMovimientos.Location = new Point(15, 58);
            dgvMovimientos.Size = new Size(805, 410);
            dgvMovimientos.ReadOnly = true;
            dgvMovimientos.AllowUserToAddRows = false;
            dgvMovimientos.AllowUserToDeleteRows = false;
            dgvMovimientos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMovimientos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMovimientos.RowHeadersVisible = false;
            dgvMovimientos.Columns.Add("id", "N.º");
            dgvMovimientos.Columns.Add("tipo", "Tipo");
            dgvMovimientos.Columns.Add("categoria", "Categoría");
            dgvMovimientos.Columns.Add("descripcion", "Descripción");
            dgvMovimientos.Columns.Add("monto", "Monto (Bs.)");
            dgvMovimientos.Columns.Add("fecha", "Fecha");
            dgvMovimientos.Columns[0].FillWeight = 35;
            dgvMovimientos.Columns[1].FillWeight = 65;
            dgvMovimientos.Columns[2].FillWeight = 90;
            dgvMovimientos.Columns[3].FillWeight = 130;
            dgvMovimientos.Columns[4].FillWeight = 80;
            dgvMovimientos.Columns[5].FillWeight = 95;
            tabHistorial.Controls.Add(dgvMovimientos);
        }

        private static void AgregarEtiqueta(Control contenedor, string texto, int x, int y)
        {
            Label etiqueta = new Label();
            etiqueta.Text = texto;
            etiqueta.Location = new Point(x, y + 4);
            etiqueta.Size = new Size(175, 24);
            contenedor.Controls.Add(etiqueta);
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
            try
            {
                CargarMovimientos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo cargar el historial. Revisa la base de datos.\r\n\r\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
