using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using trabajo_practico_banco.CapaEntidad;
using capanegocio;


namespace trabajo_practico_banco
{
    public partial class FrmRegistrar : Form
    {
        public FrmRegistrar()
        {
            InitializeComponent();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {

            Usuario usuario = new Usuario();

            usuario.Nombre = txtNombre.Text.Trim();
            usuario.Clave = txtClave.Text;

            CN_Usuario negocio = new CN_Usuario();

            bool resultado = negocio.RegistrarUsuario(usuario);

            if (resultado)
            {
                MessageBox.Show("Usuario registrado correctamente.");

                txtNombre.Clear();
                txtClave.Clear();
            }
        }
    }
}
