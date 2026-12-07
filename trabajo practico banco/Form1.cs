using System;
using System.Windows.Forms;
using trabajo_practico_banco.CapaNegocio;

namespace trabajo_practico_banco
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void BotonIngresar_Click(object sender, EventArgs e)
        {
            string usuario = cuadroTextoUsuario.Text.Trim();
            string clave = cuadroTextoClave.Text;

            if (usuario.Length == 0 || clave.Length == 0)
            {
                etiquetaEstado.Text = "Escribe tu usuario y contraseña.";
                return;
            }

            botonIngresar.Enabled = false;
            etiquetaEstado.Text = "Verificando...";

            try
            {
                CN_Usuario servicio = new CN_Usuario();

                if (servicio.IniciarSesion(usuario, clave))
                {
                    FormInicio formulario = new FormInicio(usuario);
                    formulario.FormClosed += delegate { Close(); };
                    formulario.Show();
                    Hide();
                }
                else
                {
                    etiquetaEstado.Text = "Usuario o contraseña incorrectos.";
                    cuadroTextoClave.Clear();
                    cuadroTextoClave.Focus();
                }
            }
            catch (Exception ex)
            {
                etiquetaEstado.Text = "No se pudo comprobar el acceso.";
                MessageBox.Show("Revisa la conexión con MySQL.\r\n\r\n" + ex.Message,
                    "Error de conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                botonIngresar.Enabled = true;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FrmRegistrar formulario = new FrmRegistrar();
            formulario.ShowDialog();
        }
    }
}

