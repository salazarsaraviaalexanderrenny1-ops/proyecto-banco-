using trabajo_practico_banco.CapaEntidad;
using trabajo_practico_banco.CapaDatos;

namespace trabajo_practico_banco.CapaNegocio
{
    public class CN_Ingreso
    {
        private CD_Ingreso datos = new CD_Ingreso();

        public string EliminarIngreso(int idIngreso, int idUsuario)
        {
            if (idIngreso <= 0 || idUsuario <= 0)
                return "Los datos del ingreso no son válidos.";

            bool eliminado = datos.EliminarIngreso(idIngreso, idUsuario);

            return eliminado
                ? "Ingreso eliminado correctamente."
                : "No se encontró el ingreso.";
        }

        public string ClasificarIngreso(int idIngreso, int idUsuario, int idCategoria)
        {
            if (idIngreso <= 0 || idUsuario <= 0 || idCategoria <= 0)
                return "Los datos de clasificación no son válidos.";

            bool clasificado = datos.ClasificarIngreso(
                idIngreso, idUsuario, idCategoria);

            return clasificado
                ? "Ingreso clasificado correctamente."
                : "No se pudo clasificar el ingreso.";
        }
    }
}