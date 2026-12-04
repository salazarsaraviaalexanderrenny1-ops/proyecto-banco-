namespace trabajo_practico_banco
{
    partial class FormInicio
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblBienvenida;
        private System.Windows.Forms.TabControl pestanas;
        private System.Windows.Forms.TabPage tabRegistro;
        private System.Windows.Forms.TabPage tabHistorial;
        private System.Windows.Forms.TabPage tabPresupuesto;
        private System.Windows.Forms.Label lblTipo;
        private System.Windows.Forms.Label lblCategoria;
        private System.Windows.Forms.Label lblDescripcion;
        private System.Windows.Forms.Label lblMonto;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.GroupBox grupoPeriodo;
        private System.Windows.Forms.Label lblDesde;
        private System.Windows.Forms.Label lblHasta;
        private System.Windows.Forms.Label lblMontoTotal;
        private System.Windows.Forms.Button btnGuardarPresupuesto;
        private System.Windows.Forms.Label lblGastoDescripcion;
        private System.Windows.Forms.Label lblGastoMonto;
        private System.Windows.Forms.Button btnRegistrarGasto;
        private System.Windows.Forms.Button btnEliminarGasto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMovimientoId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMovimientoTipo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMovimientoCategoria;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMovimientoDescripcion;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMovimientoMonto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMovimientoFecha;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGastoId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGastoDescripcion;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGastoMonto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGastoFecha;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblBienvenida = new System.Windows.Forms.Label();
            this.lblSaldo = new System.Windows.Forms.Label();
            this.pestanas = new System.Windows.Forms.TabControl();
            this.tabRegistro = new System.Windows.Forms.TabPage();
            this.tabHistorial = new System.Windows.Forms.TabPage();
            this.tabPresupuesto = new System.Windows.Forms.TabPage();
            this.lblTipo = new System.Windows.Forms.Label();
            this.cmbTipo = new System.Windows.Forms.ComboBox();
            this.lblCategoria = new System.Windows.Forms.Label();
            this.cmbCategoria = new System.Windows.Forms.ComboBox();
            this.lblDescripcion = new System.Windows.Forms.Label();
            this.txtDescripcion = new System.Windows.Forms.TextBox();
            this.lblMonto = new System.Windows.Forms.Label();
            this.nudMonto = new System.Windows.Forms.NumericUpDown();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.lblResumen = new System.Windows.Forms.Label();
            this.btnActualizar = new System.Windows.Forms.Button();
            this.dgvMovimientos = new System.Windows.Forms.DataGridView();
            this.colMovimientoId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMovimientoTipo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMovimientoCategoria = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMovimientoDescripcion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMovimientoMonto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMovimientoFecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grupoPeriodo = new System.Windows.Forms.GroupBox();
            this.lblDesde = new System.Windows.Forms.Label();
            this.dtpDesde = new System.Windows.Forms.DateTimePicker();
            this.lblHasta = new System.Windows.Forms.Label();
            this.dtpHasta = new System.Windows.Forms.DateTimePicker();
            this.lblMontoTotal = new System.Windows.Forms.Label();
            this.nudPresupuesto = new System.Windows.Forms.NumericUpDown();
            this.btnGuardarPresupuesto = new System.Windows.Forms.Button();
            this.lblGastoDescripcion = new System.Windows.Forms.Label();
            this.txtGastoDescripcion = new System.Windows.Forms.TextBox();
            this.lblGastoMonto = new System.Windows.Forms.Label();
            this.nudGasto = new System.Windows.Forms.NumericUpDown();
            this.btnRegistrarGasto = new System.Windows.Forms.Button();
            this.dgvGastos = new System.Windows.Forms.DataGridView();
            this.colGastoId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGastoDescripcion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGastoMonto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGastoFecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnEliminarGasto = new System.Windows.Forms.Button();
            this.lblResumenPresupuesto = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.nudMonto)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMovimientos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPresupuesto)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudGasto)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGastos)).BeginInit();
            this.pestanas.SuspendLayout();
            this.tabRegistro.SuspendLayout();
            this.tabHistorial.SuspendLayout();
            this.tabPresupuesto.SuspendLayout();
            this.grupoPeriodo.SuspendLayout();
            this.SuspendLayout();
            //
            // lblBienvenida
            //
            this.lblBienvenida.AutoSize = false;
            this.lblBienvenida.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblBienvenida.Location = new System.Drawing.Point(20, 15);
            this.lblBienvenida.Name = "lblBienvenida";
            this.lblBienvenida.Size = new System.Drawing.Size(370, 34);
            this.lblBienvenida.TabIndex = 0;
            this.lblBienvenida.Text = "Hola";
            this.lblBienvenida.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblSaldo
            //
            this.lblSaldo.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblSaldo.Location = new System.Drawing.Point(430, 15);
            this.lblSaldo.Name = "lblSaldo";
            this.lblSaldo.Size = new System.Drawing.Size(445, 34);
            this.lblSaldo.TabIndex = 1;
            this.lblSaldo.Text = "Saldo disponible: Bs. 0.00";
            this.lblSaldo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // pestanas
            //
            this.pestanas.Controls.Add(this.tabRegistro);
            this.pestanas.Controls.Add(this.tabHistorial);
            this.pestanas.Controls.Add(this.tabPresupuesto);
            this.pestanas.Location = new System.Drawing.Point(20, 60);
            this.pestanas.Name = "pestanas";
            this.pestanas.SelectedIndex = 0;
            this.pestanas.Size = new System.Drawing.Size(855, 520);
            this.pestanas.TabIndex = 2;
            //
            // tabRegistro
            //
            this.tabRegistro.Controls.Add(this.lblTipo);
            this.tabRegistro.Controls.Add(this.cmbTipo);
            this.tabRegistro.Controls.Add(this.lblCategoria);
            this.tabRegistro.Controls.Add(this.cmbCategoria);
            this.tabRegistro.Controls.Add(this.lblDescripcion);
            this.tabRegistro.Controls.Add(this.txtDescripcion);
            this.tabRegistro.Controls.Add(this.lblMonto);
            this.tabRegistro.Controls.Add(this.nudMonto);
            this.tabRegistro.Controls.Add(this.btnGuardar);
            this.tabRegistro.Location = new System.Drawing.Point(4, 22);
            this.tabRegistro.Name = "tabRegistro";
            this.tabRegistro.Padding = new System.Windows.Forms.Padding(3);
            this.tabRegistro.Size = new System.Drawing.Size(847, 494);
            this.tabRegistro.TabIndex = 0;
            this.tabRegistro.Text = "Registrar ingreso o gasto";
            this.tabRegistro.UseVisualStyleBackColor = true;
            //
            // lblTipo
            //
            this.lblTipo.Location = new System.Drawing.Point(28, 30);
            this.lblTipo.Name = "lblTipo";
            this.lblTipo.Size = new System.Drawing.Size(175, 24);
            this.lblTipo.TabIndex = 0;
            this.lblTipo.Text = "Tipo:";
            //
            // cmbTipo
            //
            this.cmbTipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipo.Items.AddRange(new object[] { "Ingreso", "Gasto" });
            this.cmbTipo.Location = new System.Drawing.Point(210, 26);
            this.cmbTipo.Name = "cmbTipo";
            this.cmbTipo.Size = new System.Drawing.Size(250, 21);
            this.cmbTipo.TabIndex = 1;
            this.cmbTipo.SelectedIndex = 0;
            this.cmbTipo.SelectedIndexChanged += new System.EventHandler(this.CmbTipo_SelectedIndexChanged);
            //
            // lblCategoria
            //
            this.lblCategoria.Location = new System.Drawing.Point(28, 78);
            this.lblCategoria.Name = "lblCategoria";
            this.lblCategoria.Size = new System.Drawing.Size(175, 24);
            this.lblCategoria.TabIndex = 2;
            this.lblCategoria.Text = "Categoría:";
            //
            // cmbCategoria
            //
            this.cmbCategoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategoria.Items.AddRange(new object[] { "Sueldo", "Becas", "Ventas", "Otros" });
            this.cmbCategoria.Location = new System.Drawing.Point(210, 74);
            this.cmbCategoria.Name = "cmbCategoria";
            this.cmbCategoria.Size = new System.Drawing.Size(250, 21);
            this.cmbCategoria.TabIndex = 3;
            this.cmbCategoria.SelectedIndex = 0;
            //
            // lblDescripcion
            //
            this.lblDescripcion.Location = new System.Drawing.Point(28, 126);
            this.lblDescripcion.Name = "lblDescripcion";
            this.lblDescripcion.Size = new System.Drawing.Size(175, 24);
            this.lblDescripcion.TabIndex = 4;
            this.lblDescripcion.Text = "Descripción (opcional):";
            //
            // txtDescripcion
            //
            this.txtDescripcion.Location = new System.Drawing.Point(210, 122);
            this.txtDescripcion.MaxLength = 255;
            this.txtDescripcion.Name = "txtDescripcion";
            this.txtDescripcion.Size = new System.Drawing.Size(420, 20);
            this.txtDescripcion.TabIndex = 5;
            //
            // lblMonto
            //
            this.lblMonto.Location = new System.Drawing.Point(28, 174);
            this.lblMonto.Name = "lblMonto";
            this.lblMonto.Size = new System.Drawing.Size(175, 24);
            this.lblMonto.TabIndex = 6;
            this.lblMonto.Text = "Monto (Bs.):";
            //
            // nudMonto
            //
            this.nudMonto.DecimalPlaces = 2;
            this.nudMonto.Location = new System.Drawing.Point(210, 170);
            this.nudMonto.Maximum = 9999999999M;
            this.nudMonto.Name = "nudMonto";
            this.nudMonto.Size = new System.Drawing.Size(250, 20);
            this.nudMonto.TabIndex = 7;
            this.nudMonto.ThousandsSeparator = true;
            //
            // btnGuardar
            //
            this.btnGuardar.Location = new System.Drawing.Point(210, 220);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(180, 38);
            this.btnGuardar.TabIndex = 8;
            this.btnGuardar.Text = "Guardar movimiento";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.BtnGuardar_Click);
            //
            // tabHistorial
            //
            this.tabHistorial.Controls.Add(this.lblResumen);
            this.tabHistorial.Controls.Add(this.btnActualizar);
            this.tabHistorial.Controls.Add(this.dgvMovimientos);
            this.tabHistorial.Location = new System.Drawing.Point(4, 22);
            this.tabHistorial.Name = "tabHistorial";
            this.tabHistorial.Padding = new System.Windows.Forms.Padding(3);
            this.tabHistorial.Size = new System.Drawing.Size(847, 494);
            this.tabHistorial.TabIndex = 1;
            this.tabHistorial.Text = "Movimientos";
            this.tabHistorial.UseVisualStyleBackColor = true;
            //
            // lblResumen
            //
            this.lblResumen.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblResumen.Location = new System.Drawing.Point(22, 18);
            this.lblResumen.Name = "lblResumen";
            this.lblResumen.Size = new System.Drawing.Size(600, 30);
            this.lblResumen.TabIndex = 0;
            this.lblResumen.Text = "Ingresos: Bs. 0.00     Gastos: Bs. 0.00";
            //
            // btnActualizar
            //
            this.btnActualizar.Location = new System.Drawing.Point(700, 15);
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Size = new System.Drawing.Size(120, 32);
            this.btnActualizar.TabIndex = 1;
            this.btnActualizar.Text = "Actualizar";
            this.btnActualizar.UseVisualStyleBackColor = true;
            this.btnActualizar.Click += new System.EventHandler(this.BtnActualizar_Click);
            //
            // dgvMovimientos
            //
            this.dgvMovimientos.AllowUserToAddRows = false;
            this.dgvMovimientos.AllowUserToDeleteRows = false;
            this.dgvMovimientos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMovimientos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.colMovimientoId.HeaderText = "N.º";
            this.colMovimientoId.Name = "movimientoId";
            this.colMovimientoId.FillWeight = 35F;
            this.colMovimientoTipo.HeaderText = "Tipo";
            this.colMovimientoTipo.Name = "movimientoTipo";
            this.colMovimientoTipo.FillWeight = 65F;
            this.colMovimientoCategoria.HeaderText = "Categoría";
            this.colMovimientoCategoria.Name = "movimientoCategoria";
            this.colMovimientoCategoria.FillWeight = 90F;
            this.colMovimientoDescripcion.HeaderText = "Descripción";
            this.colMovimientoDescripcion.Name = "movimientoDescripcion";
            this.colMovimientoDescripcion.FillWeight = 130F;
            this.colMovimientoMonto.HeaderText = "Monto (Bs.)";
            this.colMovimientoMonto.Name = "movimientoMonto";
            this.colMovimientoMonto.FillWeight = 80F;
            this.colMovimientoFecha.HeaderText = "Fecha";
            this.colMovimientoFecha.Name = "movimientoFecha";
            this.colMovimientoFecha.FillWeight = 95F;
            this.dgvMovimientos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colMovimientoId, this.colMovimientoTipo, this.colMovimientoCategoria,
                this.colMovimientoDescripcion, this.colMovimientoMonto, this.colMovimientoFecha});
            this.dgvMovimientos.Location = new System.Drawing.Point(15, 58);
            this.dgvMovimientos.Name = "dgvMovimientos";
            this.dgvMovimientos.ReadOnly = true;
            this.dgvMovimientos.RowHeadersVisible = false;
            this.dgvMovimientos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMovimientos.Size = new System.Drawing.Size(805, 410);
            this.dgvMovimientos.TabIndex = 2;
            //
            // tabPresupuesto
            //
            this.tabPresupuesto.Controls.Add(this.grupoPeriodo);
            this.tabPresupuesto.Controls.Add(this.lblGastoDescripcion);
            this.tabPresupuesto.Controls.Add(this.txtGastoDescripcion);
            this.tabPresupuesto.Controls.Add(this.lblGastoMonto);
            this.tabPresupuesto.Controls.Add(this.nudGasto);
            this.tabPresupuesto.Controls.Add(this.btnRegistrarGasto);
            this.tabPresupuesto.Controls.Add(this.dgvGastos);
            this.tabPresupuesto.Controls.Add(this.btnEliminarGasto);
            this.tabPresupuesto.Controls.Add(this.lblResumenPresupuesto);
            this.tabPresupuesto.Location = new System.Drawing.Point(4, 22);
            this.tabPresupuesto.Name = "tabPresupuesto";
            this.tabPresupuesto.Padding = new System.Windows.Forms.Padding(3);
            this.tabPresupuesto.Size = new System.Drawing.Size(847, 494);
            this.tabPresupuesto.TabIndex = 2;
            this.tabPresupuesto.Text = "Presupuesto";
            this.tabPresupuesto.UseVisualStyleBackColor = true;
            //
            // grupoPeriodo
            //
            this.grupoPeriodo.Controls.Add(this.lblDesde);
            this.grupoPeriodo.Controls.Add(this.dtpDesde);
            this.grupoPeriodo.Controls.Add(this.lblHasta);
            this.grupoPeriodo.Controls.Add(this.dtpHasta);
            this.grupoPeriodo.Controls.Add(this.lblMontoTotal);
            this.grupoPeriodo.Controls.Add(this.nudPresupuesto);
            this.grupoPeriodo.Controls.Add(this.btnGuardarPresupuesto);
            this.grupoPeriodo.Location = new System.Drawing.Point(14, 12);
            this.grupoPeriodo.Name = "grupoPeriodo";
            this.grupoPeriodo.Size = new System.Drawing.Size(810, 118);
            this.grupoPeriodo.TabIndex = 0;
            this.grupoPeriodo.TabStop = false;
            this.grupoPeriodo.Text = "Presupuesto del período";
            //
            // lblDesde
            //
            this.lblDesde.Location = new System.Drawing.Point(16, 32);
            this.lblDesde.Name = "lblDesde";
            this.lblDesde.Size = new System.Drawing.Size(60, 24);
            this.lblDesde.TabIndex = 0;
            this.lblDesde.Text = "Desde:";
            //
            // dtpDesde
            //
            this.dtpDesde.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDesde.Location = new System.Drawing.Point(80, 26);
            this.dtpDesde.Name = "dtpDesde";
            this.dtpDesde.Size = new System.Drawing.Size(135, 20);
            this.dtpDesde.TabIndex = 1;
            //
            // lblHasta
            //
            this.lblHasta.Location = new System.Drawing.Point(235, 32);
            this.lblHasta.Name = "lblHasta";
            this.lblHasta.Size = new System.Drawing.Size(60, 24);
            this.lblHasta.TabIndex = 2;
            this.lblHasta.Text = "Hasta:";
            //
            // dtpHasta
            //
            this.dtpHasta.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpHasta.Location = new System.Drawing.Point(300, 26);
            this.dtpHasta.Name = "dtpHasta";
            this.dtpHasta.Size = new System.Drawing.Size(135, 20);
            this.dtpHasta.TabIndex = 3;
            //
            // lblMontoTotal
            //
            this.lblMontoTotal.Location = new System.Drawing.Point(455, 32);
            this.lblMontoTotal.Name = "lblMontoTotal";
            this.lblMontoTotal.Size = new System.Drawing.Size(135, 24);
            this.lblMontoTotal.TabIndex = 4;
            this.lblMontoTotal.Text = "Monto total (Bs.):";
            //
            // nudPresupuesto
            //
            this.nudPresupuesto.DecimalPlaces = 2;
            this.nudPresupuesto.Location = new System.Drawing.Point(590, 26);
            this.nudPresupuesto.Maximum = 9999999999M;
            this.nudPresupuesto.Name = "nudPresupuesto";
            this.nudPresupuesto.Size = new System.Drawing.Size(190, 20);
            this.nudPresupuesto.TabIndex = 5;
            this.nudPresupuesto.ThousandsSeparator = true;
            //
            // btnGuardarPresupuesto
            //
            this.btnGuardarPresupuesto.Location = new System.Drawing.Point(590, 68);
            this.btnGuardarPresupuesto.Name = "btnGuardarPresupuesto";
            this.btnGuardarPresupuesto.Size = new System.Drawing.Size(190, 32);
            this.btnGuardarPresupuesto.TabIndex = 6;
            this.btnGuardarPresupuesto.Text = "Guardar presupuesto";
            this.btnGuardarPresupuesto.UseVisualStyleBackColor = true;
            this.btnGuardarPresupuesto.Click += new System.EventHandler(this.BtnGuardarPresupuesto_Click);
            //
            // lblGastoDescripcion
            //
            this.lblGastoDescripcion.Location = new System.Drawing.Point(18, 148);
            this.lblGastoDescripcion.Name = "lblGastoDescripcion";
            this.lblGastoDescripcion.Size = new System.Drawing.Size(87, 24);
            this.lblGastoDescripcion.TabIndex = 1;
            this.lblGastoDescripcion.Text = "Descripción:";
            //
            // txtGastoDescripcion
            //
            this.txtGastoDescripcion.Location = new System.Drawing.Point(105, 144);
            this.txtGastoDescripcion.MaxLength = 150;
            this.txtGastoDescripcion.Name = "txtGastoDescripcion";
            this.txtGastoDescripcion.Size = new System.Drawing.Size(265, 20);
            this.txtGastoDescripcion.TabIndex = 2;
            //
            // lblGastoMonto
            //
            this.lblGastoMonto.Location = new System.Drawing.Point(380, 148);
            this.lblGastoMonto.Name = "lblGastoMonto";
            this.lblGastoMonto.Size = new System.Drawing.Size(105, 24);
            this.lblGastoMonto.TabIndex = 3;
            this.lblGastoMonto.Text = "Monto (Bs.):";
            //
            // nudGasto
            //
            this.nudGasto.DecimalPlaces = 2;
            this.nudGasto.Location = new System.Drawing.Point(485, 144);
            this.nudGasto.Maximum = 9999999999M;
            this.nudGasto.Name = "nudGasto";
            this.nudGasto.Size = new System.Drawing.Size(125, 20);
            this.nudGasto.TabIndex = 4;
            this.nudGasto.ThousandsSeparator = true;
            //
            // btnRegistrarGasto
            //
            this.btnRegistrarGasto.Location = new System.Drawing.Point(630, 142);
            this.btnRegistrarGasto.Name = "btnRegistrarGasto";
            this.btnRegistrarGasto.Size = new System.Drawing.Size(160, 32);
            this.btnRegistrarGasto.TabIndex = 5;
            this.btnRegistrarGasto.Text = "Registrar gasto";
            this.btnRegistrarGasto.UseVisualStyleBackColor = true;
            this.btnRegistrarGasto.Click += new System.EventHandler(this.BtnRegistrarGasto_Click);
            //
            // dgvGastos
            //
            this.dgvGastos.AllowUserToAddRows = false;
            this.dgvGastos.AllowUserToDeleteRows = false;
            this.dgvGastos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvGastos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.colGastoId.HeaderText = "Id";
            this.colGastoId.Name = "gastoId";
            this.colGastoId.Visible = false;
            this.colGastoDescripcion.HeaderText = "Descripción";
            this.colGastoDescripcion.Name = "gastoDescripcion";
            this.colGastoDescripcion.FillWeight = 180F;
            this.colGastoMonto.HeaderText = "Monto (Bs.)";
            this.colGastoMonto.Name = "gastoMonto";
            this.colGastoMonto.FillWeight = 80F;
            this.colGastoFecha.HeaderText = "Fecha";
            this.colGastoFecha.Name = "gastoFecha";
            this.colGastoFecha.FillWeight = 90F;
            this.dgvGastos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colGastoId, this.colGastoDescripcion, this.colGastoMonto, this.colGastoFecha});
            this.dgvGastos.Location = new System.Drawing.Point(14, 188);
            this.dgvGastos.MultiSelect = false;
            this.dgvGastos.Name = "dgvGastos";
            this.dgvGastos.ReadOnly = true;
            this.dgvGastos.RowHeadersVisible = false;
            this.dgvGastos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvGastos.Size = new System.Drawing.Size(810, 238);
            this.dgvGastos.TabIndex = 6;
            //
            // btnEliminarGasto
            //
            this.btnEliminarGasto.Location = new System.Drawing.Point(14, 434);
            this.btnEliminarGasto.Name = "btnEliminarGasto";
            this.btnEliminarGasto.Size = new System.Drawing.Size(145, 30);
            this.btnEliminarGasto.TabIndex = 7;
            this.btnEliminarGasto.Text = "Eliminar gasto";
            this.btnEliminarGasto.UseVisualStyleBackColor = true;
            this.btnEliminarGasto.Click += new System.EventHandler(this.BtnEliminarGasto_Click);
            //
            // lblResumenPresupuesto
            //
            this.lblResumenPresupuesto.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblResumenPresupuesto.Location = new System.Drawing.Point(175, 434);
            this.lblResumenPresupuesto.Name = "lblResumenPresupuesto";
            this.lblResumenPresupuesto.Size = new System.Drawing.Size(640, 32);
            this.lblResumenPresupuesto.TabIndex = 8;
            //
            // FormInicio
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 610);
            this.Controls.Add(this.lblBienvenida);
            this.Controls.Add(this.lblSaldo);
            this.Controls.Add(this.pestanas);
            this.MinimumSize = new System.Drawing.Size(760, 540);
            this.Name = "FormInicio";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Control de ingresos y gastos";
            ((System.ComponentModel.ISupportInitialize)(this.nudMonto)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMovimientos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPresupuesto)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudGasto)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGastos)).EndInit();
            this.grupoPeriodo.ResumeLayout(false);
            this.pestanas.ResumeLayout(false);
            this.tabRegistro.ResumeLayout(false);
            this.tabRegistro.PerformLayout();
            this.tabHistorial.ResumeLayout(false);
            this.tabPresupuesto.ResumeLayout(false);
            this.tabPresupuesto.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion
    }
}
