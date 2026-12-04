using System;
using System.Windows.Forms;
using trabajo_practico_banco.CapaNegocio;
namespace trabajo_practico_banco

{
    public partial class FormInicio : Form
    {
        public FormInicio()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, System.EventArgs e)
        {
        int idUsuario, idIngreso;

        if (!int.TryParse(txtIdUsuario.Text, out idUsuario) ||
            !int.TryParse(txtIdIngreso.Text, out idIngreso))
        {
            MessageBox.Show("Introduce IDs válidos.");
            return;
        }

        CN_Ingreso negocio = new CN_Ingreso();
        string resultado = negocio.EliminarIngreso(idIngreso, idUsuario);

        MessageBox.Show(resultado);

    }

        private void button2_Click(object sender, EventArgs e)
        {
            int idUsuario, idIngreso, idCategoria;

            if (!int.TryParse(txtIdUsuario.Text, out idUsuario) ||
                !int.TryParse(txtIdIngreso.Text, out idIngreso) ||
                !int.TryParse(txtIdCategoria.Text, out idCategoria))
            {
                MessageBox.Show("Introduce IDs válidos.");
                return;
            }

            CN_Ingreso negocio = new CN_Ingreso();

            string resultado = negocio.ClasificarIngreso(
                idIngreso, idUsuario, idCategoria);

            MessageBox.Show(resultado);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int idUsuario, idGasto;

            if (!int.TryParse(txtIdUsuario.Text, out idUsuario) ||
                !int.TryParse(txtIdGasto.Text, out idGasto))
            {
                MessageBox.Show("Introduce IDs válidos.");
                return;
            }

            CN_Gasto negocio = new CN_Gasto();

            string resultado = negocio.EliminarGasto(idGasto, idUsuario);

            MessageBox.Show(resultado);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            int idUsuario, idGasto, idCategoria;

            if (!int.TryParse(txtIdUsuario.Text, out idUsuario) ||
                !int.TryParse(txtIdGasto.Text, out idGasto) ||
                !int.TryParse(txtIdCategoria.Text, out idCategoria))
            {
                MessageBox.Show("Introduce IDs válidos.");
                return;
            }

            CN_Gasto negocio = new CN_Gasto();

            string resultado = negocio.ClasificarGasto(
                idGasto, idUsuario, idCategoria);

            MessageBox.Show(resultado);
        }
    }
}
