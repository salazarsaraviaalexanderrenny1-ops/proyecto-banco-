namespace trabajo_practico_banco
{
    partial class FormInicio
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label etiquetaBienvenida;
        private System.Windows.Forms.TabControl controlPestanas;
        private System.Windows.Forms.TabPage pestanaRegistro;
        private System.Windows.Forms.TabPage pestanaHistorial;
        private System.Windows.Forms.TabPage pestanaPresupuesto;
        private System.Windows.Forms.Label etiquetaTipo;
        private System.Windows.Forms.Label etiquetaCategoria;
        private System.Windows.Forms.Label etiquetaDescripcion;
        private System.Windows.Forms.Label etiquetaMonto;
        private System.Windows.Forms.Button botonGuardarMovimiento;
        private System.Windows.Forms.Button botonActualizar;
        private System.Windows.Forms.GroupBox grupoPeriodo;
        private System.Windows.Forms.Label etiquetaDesde;
        private System.Windows.Forms.Label etiquetaHasta;
        private System.Windows.Forms.Label etiquetaMontoTotal;
        private System.Windows.Forms.Button botonGuardarPresupuesto;
        private System.Windows.Forms.Label etiquetaGastoDescripcion;
        private System.Windows.Forms.Label etiquetaGastoMonto;
        private System.Windows.Forms.Button botonRegistrarGasto;
        private System.Windows.Forms.Button botonEliminarGasto;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnaMovimientoIdentificador;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnaMovimientoTipo;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnaMovimientoCategoria;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnaMovimientoDescripcion;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnaMovimientoMonto;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnaMovimientoFecha;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnaGastoIdentificador;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnaGastoDescripcion;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnaGastoMonto;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnaGastoFecha;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            this.etiquetaBienvenida = new System.Windows.Forms.Label();
            this.etiquetaSaldo = new System.Windows.Forms.Label();
            this.controlPestanas = new System.Windows.Forms.TabControl();
            this.pestanaRegistro = new System.Windows.Forms.TabPage();
            this.etiquetaTipo = new System.Windows.Forms.Label();
            this.listaTipo = new System.Windows.Forms.ComboBox();
            this.etiquetaCategoria = new System.Windows.Forms.Label();
            this.listaCategoria = new System.Windows.Forms.ComboBox();
            this.etiquetaDescripcion = new System.Windows.Forms.Label();
            this.cuadroTextoDescripcion = new System.Windows.Forms.TextBox();
            this.etiquetaMonto = new System.Windows.Forms.Label();
            this.selectorNumericoMonto = new System.Windows.Forms.NumericUpDown();
            this.botonGuardarMovimiento = new System.Windows.Forms.Button();
            this.pestanaHistorial = new System.Windows.Forms.TabPage();
            this.etiquetaResumen = new System.Windows.Forms.Label();
            this.botonActualizar = new System.Windows.Forms.Button();
            this.tablaMovimientos = new System.Windows.Forms.DataGridView();
            this.movimientoIdentificador = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.movimientoTipo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.movimientoCategoria = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.movimientoDescripcion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.movimientoMonto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.movimientoFecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pestanaPresupuesto = new System.Windows.Forms.TabPage();
            this.grupoPeriodo = new System.Windows.Forms.GroupBox();
            this.etiquetaDesde = new System.Windows.Forms.Label();
            this.selectorFechaDesde = new System.Windows.Forms.DateTimePicker();
            this.etiquetaHasta = new System.Windows.Forms.Label();
            this.selectorFechaHasta = new System.Windows.Forms.DateTimePicker();
            this.etiquetaMontoTotal = new System.Windows.Forms.Label();
            this.selectorNumericoPresupuesto = new System.Windows.Forms.NumericUpDown();
            this.botonGuardarPresupuesto = new System.Windows.Forms.Button();
            this.etiquetaGastoDescripcion = new System.Windows.Forms.Label();
            this.cuadroTextoGastoDescripcion = new System.Windows.Forms.TextBox();
            this.etiquetaGastoMonto = new System.Windows.Forms.Label();
            this.selectorNumericoGasto = new System.Windows.Forms.NumericUpDown();
            this.botonRegistrarGasto = new System.Windows.Forms.Button();
            this.tablaGastos = new System.Windows.Forms.DataGridView();
            this.gastoIdentificador = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gastoDescripcion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gastoMonto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gastoFecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.botonEliminarGasto = new System.Windows.Forms.Button();
            this.etiquetaResumenPresupuesto = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.controlPestanas.SuspendLayout();
            this.pestanaRegistro.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.selectorNumericoMonto)).BeginInit();
            this.pestanaHistorial.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tablaMovimientos)).BeginInit();
            this.pestanaPresupuesto.SuspendLayout();
            this.grupoPeriodo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.selectorNumericoPresupuesto)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.selectorNumericoGasto)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tablaGastos)).BeginInit();
            this.SuspendLayout();
            // 
            // etiquetaBienvenida
            // 
            this.etiquetaBienvenida.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.etiquetaBienvenida.Location = new System.Drawing.Point(20, 15);
            this.etiquetaBienvenida.Name = "etiquetaBienvenida";
            this.etiquetaBienvenida.Size = new System.Drawing.Size(370, 34);
            this.etiquetaBienvenida.TabIndex = 0;
            this.etiquetaBienvenida.Text = "Hola";
            this.etiquetaBienvenida.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // etiquetaSaldo
            // 
            this.etiquetaSaldo.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.etiquetaSaldo.Location = new System.Drawing.Point(430, 15);
            this.etiquetaSaldo.Name = "etiquetaSaldo";
            this.etiquetaSaldo.Size = new System.Drawing.Size(445, 34);
            this.etiquetaSaldo.TabIndex = 1;
            this.etiquetaSaldo.Text = "Saldo disponible: Bs. 0.00";
            this.etiquetaSaldo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // controlPestanas
            // 
            this.controlPestanas.Controls.Add(this.pestanaRegistro);
            this.controlPestanas.Controls.Add(this.pestanaHistorial);
            this.controlPestanas.Controls.Add(this.pestanaPresupuesto);
            this.controlPestanas.Location = new System.Drawing.Point(20, 60);
            this.controlPestanas.Name = "controlPestanas";
            this.controlPestanas.SelectedIndex = 0;
            this.controlPestanas.Size = new System.Drawing.Size(855, 520);
            this.controlPestanas.TabIndex = 2;
            // 
            // pestanaRegistro
            // 
            this.pestanaRegistro.Controls.Add(this.etiquetaTipo);
            this.pestanaRegistro.Controls.Add(this.listaTipo);
            this.pestanaRegistro.Controls.Add(this.etiquetaCategoria);
            this.pestanaRegistro.Controls.Add(this.listaCategoria);
            this.pestanaRegistro.Controls.Add(this.etiquetaDescripcion);
            this.pestanaRegistro.Controls.Add(this.cuadroTextoDescripcion);
            this.pestanaRegistro.Controls.Add(this.etiquetaMonto);
            this.pestanaRegistro.Controls.Add(this.selectorNumericoMonto);
            this.pestanaRegistro.Controls.Add(this.botonGuardarMovimiento);
            this.pestanaRegistro.Location = new System.Drawing.Point(4, 22);
            this.pestanaRegistro.Name = "pestanaRegistro";
            this.pestanaRegistro.Padding = new System.Windows.Forms.Padding(3);
            this.pestanaRegistro.Size = new System.Drawing.Size(847, 494);
            this.pestanaRegistro.TabIndex = 0;
            this.pestanaRegistro.Text = "Registrar ingreso o gasto";
            this.pestanaRegistro.UseVisualStyleBackColor = true;
            // 
            // etiquetaTipo
            // 
            this.etiquetaTipo.Location = new System.Drawing.Point(28, 30);
            this.etiquetaTipo.Name = "etiquetaTipo";
            this.etiquetaTipo.Size = new System.Drawing.Size(175, 24);
            this.etiquetaTipo.TabIndex = 0;
            this.etiquetaTipo.Text = "Tipo:";
            // 
            // listaTipo
            // 
            this.listaTipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.listaTipo.Items.AddRange(new object[] {
            "Ingreso",
            "Gasto"});
            this.listaTipo.Location = new System.Drawing.Point(210, 26);
            this.listaTipo.Name = "listaTipo";
            this.listaTipo.Size = new System.Drawing.Size(250, 21);
            this.listaTipo.TabIndex = 1;
            this.listaTipo.SelectedIndexChanged += new System.EventHandler(this.ListaTipo_SelectedIndexChanged);
            // 
            // etiquetaCategoria
            // 
            this.etiquetaCategoria.Location = new System.Drawing.Point(28, 78);
            this.etiquetaCategoria.Name = "etiquetaCategoria";
            this.etiquetaCategoria.Size = new System.Drawing.Size(175, 24);
            this.etiquetaCategoria.TabIndex = 2;
            this.etiquetaCategoria.Text = "Categoría:";
            // 
            // listaCategoria
            // 
            this.listaCategoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.listaCategoria.Items.AddRange(new object[] {
            "Sueldo",
            "Becas",
            "Ventas",
            "Otros"});
            this.listaCategoria.Location = new System.Drawing.Point(210, 74);
            this.listaCategoria.Name = "listaCategoria";
            this.listaCategoria.Size = new System.Drawing.Size(250, 21);
            this.listaCategoria.TabIndex = 3;
            // 
            // etiquetaDescripcion
            // 
            this.etiquetaDescripcion.Location = new System.Drawing.Point(28, 126);
            this.etiquetaDescripcion.Name = "etiquetaDescripcion";
            this.etiquetaDescripcion.Size = new System.Drawing.Size(175, 24);
            this.etiquetaDescripcion.TabIndex = 4;
            this.etiquetaDescripcion.Text = "Descripción (opcional):";
            // 
            // cuadroTextoDescripcion
            // 
            this.cuadroTextoDescripcion.Location = new System.Drawing.Point(210, 122);
            this.cuadroTextoDescripcion.MaxLength = 255;
            this.cuadroTextoDescripcion.Name = "cuadroTextoDescripcion";
            this.cuadroTextoDescripcion.Size = new System.Drawing.Size(420, 20);
            this.cuadroTextoDescripcion.TabIndex = 5;
            // 
            // etiquetaMonto
            // 
            this.etiquetaMonto.Location = new System.Drawing.Point(28, 174);
            this.etiquetaMonto.Name = "etiquetaMonto";
            this.etiquetaMonto.Size = new System.Drawing.Size(175, 24);
            this.etiquetaMonto.TabIndex = 6;
            this.etiquetaMonto.Text = "Monto (Bs.):";
            // 
            // selectorNumericoMonto
            // 
            this.selectorNumericoMonto.DecimalPlaces = 2;
            this.selectorNumericoMonto.Location = new System.Drawing.Point(210, 170);
            this.selectorNumericoMonto.Maximum = new decimal(new int[] {
            1410065407,
            2,
            0,
            0});
            this.selectorNumericoMonto.Name = "selectorNumericoMonto";
            this.selectorNumericoMonto.Size = new System.Drawing.Size(250, 20);
            this.selectorNumericoMonto.TabIndex = 7;
            this.selectorNumericoMonto.ThousandsSeparator = true;
            // 
            // botonGuardarMovimiento
            // 
            this.botonGuardarMovimiento.Location = new System.Drawing.Point(210, 220);
            this.botonGuardarMovimiento.Name = "botonGuardarMovimiento";
            this.botonGuardarMovimiento.Size = new System.Drawing.Size(180, 38);
            this.botonGuardarMovimiento.TabIndex = 8;
            this.botonGuardarMovimiento.Text = "Guardar movimiento";
            this.botonGuardarMovimiento.UseVisualStyleBackColor = true;
            this.botonGuardarMovimiento.Click += new System.EventHandler(this.BotonGuardarMovimiento_Click);
            // 
            // pestanaHistorial
            // 
            this.pestanaHistorial.Controls.Add(this.etiquetaResumen);
            this.pestanaHistorial.Controls.Add(this.botonActualizar);
            this.pestanaHistorial.Controls.Add(this.tablaMovimientos);
            this.pestanaHistorial.Location = new System.Drawing.Point(4, 22);
            this.pestanaHistorial.Name = "pestanaHistorial";
            this.pestanaHistorial.Padding = new System.Windows.Forms.Padding(3);
            this.pestanaHistorial.Size = new System.Drawing.Size(847, 494);
            this.pestanaHistorial.TabIndex = 1;
            this.pestanaHistorial.Text = "Movimientos";
            this.pestanaHistorial.UseVisualStyleBackColor = true;
            // 
            // etiquetaResumen
            // 
            this.etiquetaResumen.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.etiquetaResumen.Location = new System.Drawing.Point(22, 18);
            this.etiquetaResumen.Name = "etiquetaResumen";
            this.etiquetaResumen.Size = new System.Drawing.Size(600, 30);
            this.etiquetaResumen.TabIndex = 0;
            this.etiquetaResumen.Text = "Ingresos: Bs. 0.00     Gastos: Bs. 0.00";
            // 
            // botonActualizar
            // 
            this.botonActualizar.Location = new System.Drawing.Point(700, 15);
            this.botonActualizar.Name = "botonActualizar";
            this.botonActualizar.Size = new System.Drawing.Size(120, 32);
            this.botonActualizar.TabIndex = 1;
            this.botonActualizar.Text = "Actualizar";
            this.botonActualizar.UseVisualStyleBackColor = true;
            this.botonActualizar.Click += new System.EventHandler(this.BotonActualizar_Click);
            // 
            // tablaMovimientos
            // 
            this.tablaMovimientos.AllowUserToAddRows = false;
            this.tablaMovimientos.AllowUserToDeleteRows = false;
            this.tablaMovimientos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.tablaMovimientos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.tablaMovimientos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.movimientoIdentificador,
            this.movimientoTipo,
            this.movimientoCategoria,
            this.movimientoDescripcion,
            this.movimientoMonto,
            this.movimientoFecha});
            this.tablaMovimientos.Location = new System.Drawing.Point(15, 58);
            this.tablaMovimientos.Name = "tablaMovimientos";
            this.tablaMovimientos.ReadOnly = true;
            this.tablaMovimientos.RowHeadersVisible = false;
            this.tablaMovimientos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.tablaMovimientos.Size = new System.Drawing.Size(805, 410);
            this.tablaMovimientos.TabIndex = 2;
            // 
            // movimientoIdentificador
            // 
            this.movimientoIdentificador.FillWeight = 35F;
            this.movimientoIdentificador.HeaderText = "N.º";
            this.movimientoIdentificador.Name = "movimientoIdentificador";
            this.movimientoIdentificador.ReadOnly = true;
            // 
            // movimientoTipo
            // 
            this.movimientoTipo.FillWeight = 65F;
            this.movimientoTipo.HeaderText = "Tipo";
            this.movimientoTipo.Name = "movimientoTipo";
            this.movimientoTipo.ReadOnly = true;
            // 
            // movimientoCategoria
            // 
            this.movimientoCategoria.FillWeight = 90F;
            this.movimientoCategoria.HeaderText = "Categoría";
            this.movimientoCategoria.Name = "movimientoCategoria";
            this.movimientoCategoria.ReadOnly = true;
            // 
            // movimientoDescripcion
            // 
            this.movimientoDescripcion.FillWeight = 130F;
            this.movimientoDescripcion.HeaderText = "Descripción";
            this.movimientoDescripcion.Name = "movimientoDescripcion";
            this.movimientoDescripcion.ReadOnly = true;
            // 
            // movimientoMonto
            // 
            this.movimientoMonto.FillWeight = 80F;
            this.movimientoMonto.HeaderText = "Monto (Bs.)";
            this.movimientoMonto.Name = "movimientoMonto";
            this.movimientoMonto.ReadOnly = true;
            // 
            // movimientoFecha
            // 
            this.movimientoFecha.FillWeight = 95F;
            this.movimientoFecha.HeaderText = "Fecha";
            this.movimientoFecha.Name = "movimientoFecha";
            this.movimientoFecha.ReadOnly = true;
            // 
            // pestanaPresupuesto
            // 
            this.pestanaPresupuesto.Controls.Add(this.grupoPeriodo);
            this.pestanaPresupuesto.Controls.Add(this.etiquetaGastoDescripcion);
            this.pestanaPresupuesto.Controls.Add(this.cuadroTextoGastoDescripcion);
            this.pestanaPresupuesto.Controls.Add(this.etiquetaGastoMonto);
            this.pestanaPresupuesto.Controls.Add(this.selectorNumericoGasto);
            this.pestanaPresupuesto.Controls.Add(this.botonRegistrarGasto);
            this.pestanaPresupuesto.Controls.Add(this.tablaGastos);
            this.pestanaPresupuesto.Controls.Add(this.botonEliminarGasto);
            this.pestanaPresupuesto.Controls.Add(this.etiquetaResumenPresupuesto);
            this.pestanaPresupuesto.Location = new System.Drawing.Point(4, 22);
            this.pestanaPresupuesto.Name = "pestanaPresupuesto";
            this.pestanaPresupuesto.Padding = new System.Windows.Forms.Padding(3);
            this.pestanaPresupuesto.Size = new System.Drawing.Size(847, 494);
            this.pestanaPresupuesto.TabIndex = 2;
            this.pestanaPresupuesto.Text = "Presupuesto";
            this.pestanaPresupuesto.UseVisualStyleBackColor = true;
            // 
            // grupoPeriodo
            // 
            this.grupoPeriodo.Controls.Add(this.etiquetaDesde);
            this.grupoPeriodo.Controls.Add(this.selectorFechaDesde);
            this.grupoPeriodo.Controls.Add(this.etiquetaHasta);
            this.grupoPeriodo.Controls.Add(this.selectorFechaHasta);
            this.grupoPeriodo.Controls.Add(this.etiquetaMontoTotal);
            this.grupoPeriodo.Controls.Add(this.selectorNumericoPresupuesto);
            this.grupoPeriodo.Controls.Add(this.botonGuardarPresupuesto);
            this.grupoPeriodo.Location = new System.Drawing.Point(14, 12);
            this.grupoPeriodo.Name = "grupoPeriodo";
            this.grupoPeriodo.Size = new System.Drawing.Size(810, 118);
            this.grupoPeriodo.TabIndex = 0;
            this.grupoPeriodo.TabStop = false;
            this.grupoPeriodo.Text = "Presupuesto del período";
            // 
            // etiquetaDesde
            // 
            this.etiquetaDesde.Location = new System.Drawing.Point(16, 32);
            this.etiquetaDesde.Name = "etiquetaDesde";
            this.etiquetaDesde.Size = new System.Drawing.Size(60, 24);
            this.etiquetaDesde.TabIndex = 0;
            this.etiquetaDesde.Text = "Desde:";
            // 
            // selectorFechaDesde
            // 
            this.selectorFechaDesde.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.selectorFechaDesde.Location = new System.Drawing.Point(80, 26);
            this.selectorFechaDesde.Name = "selectorFechaDesde";
            this.selectorFechaDesde.Size = new System.Drawing.Size(135, 20);
            this.selectorFechaDesde.TabIndex = 1;
            // 
            // etiquetaHasta
            // 
            this.etiquetaHasta.Location = new System.Drawing.Point(235, 32);
            this.etiquetaHasta.Name = "etiquetaHasta";
            this.etiquetaHasta.Size = new System.Drawing.Size(60, 24);
            this.etiquetaHasta.TabIndex = 2;
            this.etiquetaHasta.Text = "Hasta:";
            // 
            // selectorFechaHasta
            // 
            this.selectorFechaHasta.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.selectorFechaHasta.Location = new System.Drawing.Point(300, 26);
            this.selectorFechaHasta.Name = "selectorFechaHasta";
            this.selectorFechaHasta.Size = new System.Drawing.Size(135, 20);
            this.selectorFechaHasta.TabIndex = 3;
            // 
            // etiquetaMontoTotal
            // 
            this.etiquetaMontoTotal.Location = new System.Drawing.Point(455, 32);
            this.etiquetaMontoTotal.Name = "etiquetaMontoTotal";
            this.etiquetaMontoTotal.Size = new System.Drawing.Size(135, 24);
            this.etiquetaMontoTotal.TabIndex = 4;
            this.etiquetaMontoTotal.Text = "Monto total (Bs.):";
            // 
            // selectorNumericoPresupuesto
            // 
            this.selectorNumericoPresupuesto.DecimalPlaces = 2;
            this.selectorNumericoPresupuesto.Location = new System.Drawing.Point(590, 26);
            this.selectorNumericoPresupuesto.Maximum = new decimal(new int[] {
            1410065407,
            2,
            0,
            0});
            this.selectorNumericoPresupuesto.Name = "selectorNumericoPresupuesto";
            this.selectorNumericoPresupuesto.Size = new System.Drawing.Size(190, 20);
            this.selectorNumericoPresupuesto.TabIndex = 5;
            this.selectorNumericoPresupuesto.ThousandsSeparator = true;
            // 
            // botonGuardarPresupuesto
            // 
            this.botonGuardarPresupuesto.Location = new System.Drawing.Point(590, 68);
            this.botonGuardarPresupuesto.Name = "botonGuardarPresupuesto";
            this.botonGuardarPresupuesto.Size = new System.Drawing.Size(190, 32);
            this.botonGuardarPresupuesto.TabIndex = 6;
            this.botonGuardarPresupuesto.Text = "Guardar presupuesto";
            this.botonGuardarPresupuesto.UseVisualStyleBackColor = true;
            this.botonGuardarPresupuesto.Click += new System.EventHandler(this.BotonGuardarPresupuesto_Click);
            // 
            // etiquetaGastoDescripcion
            // 
            this.etiquetaGastoDescripcion.Location = new System.Drawing.Point(18, 148);
            this.etiquetaGastoDescripcion.Name = "etiquetaGastoDescripcion";
            this.etiquetaGastoDescripcion.Size = new System.Drawing.Size(87, 24);
            this.etiquetaGastoDescripcion.TabIndex = 1;
            this.etiquetaGastoDescripcion.Text = "Descripción:";
            // 
            // cuadroTextoGastoDescripcion
            // 
            this.cuadroTextoGastoDescripcion.Location = new System.Drawing.Point(105, 144);
            this.cuadroTextoGastoDescripcion.MaxLength = 150;
            this.cuadroTextoGastoDescripcion.Name = "cuadroTextoGastoDescripcion";
            this.cuadroTextoGastoDescripcion.Size = new System.Drawing.Size(265, 20);
            this.cuadroTextoGastoDescripcion.TabIndex = 2;
            // 
            // etiquetaGastoMonto
            // 
            this.etiquetaGastoMonto.Location = new System.Drawing.Point(380, 148);
            this.etiquetaGastoMonto.Name = "etiquetaGastoMonto";
            this.etiquetaGastoMonto.Size = new System.Drawing.Size(105, 24);
            this.etiquetaGastoMonto.TabIndex = 3;
            this.etiquetaGastoMonto.Text = "Monto (Bs.):";
            // 
            // selectorNumericoGasto
            // 
            this.selectorNumericoGasto.DecimalPlaces = 2;
            this.selectorNumericoGasto.Location = new System.Drawing.Point(485, 144);
            this.selectorNumericoGasto.Maximum = new decimal(new int[] {
            1410065407,
            2,
            0,
            0});
            this.selectorNumericoGasto.Name = "selectorNumericoGasto";
            this.selectorNumericoGasto.Size = new System.Drawing.Size(125, 20);
            this.selectorNumericoGasto.TabIndex = 4;
            this.selectorNumericoGasto.ThousandsSeparator = true;
            // 
            // botonRegistrarGasto
            // 
            this.botonRegistrarGasto.Location = new System.Drawing.Point(630, 142);
            this.botonRegistrarGasto.Name = "botonRegistrarGasto";
            this.botonRegistrarGasto.Size = new System.Drawing.Size(160, 32);
            this.botonRegistrarGasto.TabIndex = 5;
            this.botonRegistrarGasto.Text = "Registrar gasto";
            this.botonRegistrarGasto.UseVisualStyleBackColor = true;
            this.botonRegistrarGasto.Click += new System.EventHandler(this.BotonRegistrarGasto_Click);
            // 
            // tablaGastos
            // 
            this.tablaGastos.AllowUserToAddRows = false;
            this.tablaGastos.AllowUserToDeleteRows = false;
            this.tablaGastos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.tablaGastos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.tablaGastos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.gastoIdentificador,
            this.gastoDescripcion,
            this.gastoMonto,
            this.gastoFecha});
            this.tablaGastos.Location = new System.Drawing.Point(14, 188);
            this.tablaGastos.MultiSelect = false;
            this.tablaGastos.Name = "tablaGastos";
            this.tablaGastos.ReadOnly = true;
            this.tablaGastos.RowHeadersVisible = false;
            this.tablaGastos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.tablaGastos.Size = new System.Drawing.Size(810, 238);
            this.tablaGastos.TabIndex = 6;
            // 
            // gastoIdentificador
            // 
            this.gastoIdentificador.HeaderText = "Id";
            this.gastoIdentificador.Name = "gastoIdentificador";
            this.gastoIdentificador.ReadOnly = true;
            this.gastoIdentificador.Visible = false;
            // 
            // gastoDescripcion
            // 
            this.gastoDescripcion.FillWeight = 180F;
            this.gastoDescripcion.HeaderText = "Descripción";
            this.gastoDescripcion.Name = "gastoDescripcion";
            this.gastoDescripcion.ReadOnly = true;
            // 
            // gastoMonto
            // 
            this.gastoMonto.FillWeight = 80F;
            this.gastoMonto.HeaderText = "Monto (Bs.)";
            this.gastoMonto.Name = "gastoMonto";
            this.gastoMonto.ReadOnly = true;
            // 
            // gastoFecha
            // 
            this.gastoFecha.FillWeight = 90F;
            this.gastoFecha.HeaderText = "Fecha";
            this.gastoFecha.Name = "gastoFecha";
            this.gastoFecha.ReadOnly = true;
            // 
            // botonEliminarGasto
            // 
            this.botonEliminarGasto.Location = new System.Drawing.Point(14, 434);
            this.botonEliminarGasto.Name = "botonEliminarGasto";
            this.botonEliminarGasto.Size = new System.Drawing.Size(145, 30);
            this.botonEliminarGasto.TabIndex = 7;
            this.botonEliminarGasto.Text = "Eliminar gasto";
            this.botonEliminarGasto.UseVisualStyleBackColor = true;
            this.botonEliminarGasto.Click += new System.EventHandler(this.BotonEliminarGasto_Click);
            // 
            // etiquetaResumenPresupuesto
            // 
            this.etiquetaResumenPresupuesto.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.etiquetaResumenPresupuesto.Location = new System.Drawing.Point(175, 434);
            this.etiquetaResumenPresupuesto.Name = "etiquetaResumenPresupuesto";
            this.etiquetaResumenPresupuesto.Size = new System.Drawing.Size(640, 32);
            this.etiquetaResumenPresupuesto.TabIndex = 8;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(444, 23);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(89, 23);
            this.button1.TabIndex = 3;
            this.button1.Text = "Cerrar Session";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // FormInicio
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 610);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.etiquetaBienvenida);
            this.Controls.Add(this.etiquetaSaldo);
            this.Controls.Add(this.controlPestanas);
            this.MinimumSize = new System.Drawing.Size(760, 540);
            this.Name = "FormInicio";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Control de ingresos y gastos";
            this.controlPestanas.ResumeLayout(false);
            this.pestanaRegistro.ResumeLayout(false);
            this.pestanaRegistro.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.selectorNumericoMonto)).EndInit();
            this.pestanaHistorial.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.tablaMovimientos)).EndInit();
            this.pestanaPresupuesto.ResumeLayout(false);
            this.pestanaPresupuesto.PerformLayout();
            this.grupoPeriodo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.selectorNumericoPresupuesto)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.selectorNumericoGasto)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tablaGastos)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridViewTextBoxColumn movimientoIdentificador;
        private System.Windows.Forms.DataGridViewTextBoxColumn movimientoTipo;
        private System.Windows.Forms.DataGridViewTextBoxColumn movimientoCategoria;
        private System.Windows.Forms.DataGridViewTextBoxColumn movimientoDescripcion;
        private System.Windows.Forms.DataGridViewTextBoxColumn movimientoMonto;
        private System.Windows.Forms.DataGridViewTextBoxColumn movimientoFecha;
        private System.Windows.Forms.DataGridViewTextBoxColumn gastoIdentificador;
        private System.Windows.Forms.DataGridViewTextBoxColumn gastoDescripcion;
        private System.Windows.Forms.DataGridViewTextBoxColumn gastoMonto;
        private System.Windows.Forms.DataGridViewTextBoxColumn gastoFecha;
        private System.Windows.Forms.Button button1;
    }
}

