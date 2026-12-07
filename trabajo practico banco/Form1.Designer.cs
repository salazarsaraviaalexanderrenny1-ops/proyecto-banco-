namespace trabajo_practico_banco
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label etiquetaTitulo;
        private System.Windows.Forms.Label etiquetaUsuario;
        private System.Windows.Forms.TextBox cuadroTextoUsuario;
        private System.Windows.Forms.Label etiquetaClave;
        private System.Windows.Forms.TextBox cuadroTextoClave;
        private System.Windows.Forms.Button botonIngresar;
        private System.Windows.Forms.Label etiquetaEstado;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            this.etiquetaTitulo = new System.Windows.Forms.Label();
            this.etiquetaUsuario = new System.Windows.Forms.Label();
            this.cuadroTextoUsuario = new System.Windows.Forms.TextBox();
            this.etiquetaClave = new System.Windows.Forms.Label();
            this.cuadroTextoClave = new System.Windows.Forms.TextBox();
            this.botonIngresar = new System.Windows.Forms.Button();
            this.etiquetaEstado = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // etiquetaTitulo
            // 
            this.etiquetaTitulo.AutoSize = true;
            this.etiquetaTitulo.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.etiquetaTitulo.Location = new System.Drawing.Point(105, 25);
            this.etiquetaTitulo.Name = "etiquetaTitulo";
            this.etiquetaTitulo.Size = new System.Drawing.Size(165, 32);
            this.etiquetaTitulo.TabIndex = 0;
            this.etiquetaTitulo.Text = "Iniciar sesión";
            // 
            // etiquetaUsuario
            // 
            this.etiquetaUsuario.AutoSize = true;
            this.etiquetaUsuario.Location = new System.Drawing.Point(45, 88);
            this.etiquetaUsuario.Name = "etiquetaUsuario";
            this.etiquetaUsuario.Size = new System.Drawing.Size(43, 13);
            this.etiquetaUsuario.TabIndex = 1;
            this.etiquetaUsuario.Text = "Usuario";
            // 
            // cuadroTextoUsuario
            // 
            this.cuadroTextoUsuario.Location = new System.Drawing.Point(45, 110);
            this.cuadroTextoUsuario.Name = "cuadroTextoUsuario";
            this.cuadroTextoUsuario.Size = new System.Drawing.Size(290, 20);
            this.cuadroTextoUsuario.TabIndex = 2;
            // 
            // etiquetaClave
            // 
            this.etiquetaClave.AutoSize = true;
            this.etiquetaClave.Location = new System.Drawing.Point(45, 148);
            this.etiquetaClave.Name = "etiquetaClave";
            this.etiquetaClave.Size = new System.Drawing.Size(61, 13);
            this.etiquetaClave.TabIndex = 3;
            this.etiquetaClave.Text = "Contraseña";
            // 
            // cuadroTextoClave
            // 
            this.cuadroTextoClave.Location = new System.Drawing.Point(45, 170);
            this.cuadroTextoClave.Name = "cuadroTextoClave";
            this.cuadroTextoClave.Size = new System.Drawing.Size(290, 20);
            this.cuadroTextoClave.TabIndex = 4;
            this.cuadroTextoClave.UseSystemPasswordChar = true;
            // 
            // botonIngresar
            // 
            this.botonIngresar.Location = new System.Drawing.Point(125, 210);
            this.botonIngresar.Name = "botonIngresar";
            this.botonIngresar.Size = new System.Drawing.Size(130, 32);
            this.botonIngresar.TabIndex = 5;
            this.botonIngresar.Text = "Ingresar";
            this.botonIngresar.UseVisualStyleBackColor = true;
            this.botonIngresar.Click += new System.EventHandler(this.BotonIngresar_Click);
            // 
            // etiquetaEstado
            // 
            this.etiquetaEstado.AutoSize = true;
            this.etiquetaEstado.ForeColor = System.Drawing.Color.Firebrick;
            this.etiquetaEstado.Location = new System.Drawing.Point(45, 250);
            this.etiquetaEstado.Name = "etiquetaEstado";
            this.etiquetaEstado.Size = new System.Drawing.Size(0, 13);
            this.etiquetaEstado.TabIndex = 6;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(125, 261);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(130, 23);
            this.button1.TabIndex = 7;
            this.button1.Text = "Registrar usuario";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Form1
            // 
            this.AcceptButton = this.botonIngresar;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(380, 296);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.etiquetaEstado);
            this.Controls.Add(this.botonIngresar);
            this.Controls.Add(this.cuadroTextoClave);
            this.Controls.Add(this.etiquetaClave);
            this.Controls.Add(this.cuadroTextoUsuario);
            this.Controls.Add(this.etiquetaUsuario);
            this.Controls.Add(this.etiquetaTitulo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Inicio de sesión - Banco";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
    }
}

