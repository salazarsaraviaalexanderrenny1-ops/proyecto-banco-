using trabajo_practico_banco.CapaEntidad;
using trabajo_practico_banco.CapaDatos;

namespace trabajo_practico_banco.CapaNegocio
{
    public class CN_Gasto
    {
        private CD_Gasto datos = new CD_Gasto();

        public string EliminarGasto(int idGasto, int idUsuario)
        {
            if (idGasto <= 0 || idUsuario <= 0)
                return "Los datos del gasto no son válidos.";

            bool eliminado = datos.EliminarGasto(idGasto, idUsuario);

            return eliminado
                ? "Gasto eliminado correctamente."
                : "No se encontró el gasto.";
        }

        public string ClasificarGasto(int idGasto, int idUsuario, int idCategoria)
        {
            if (idGasto <= 0 || idUsuario <= 0 || idCategoria <= 0)
                return "Los datos de clasificación no son válidos.";

            bool clasificado = datos.ClasificarGasto(
                idGasto, idUsuario, idCategoria);

            return clasificado
                ? "Gasto clasificado correctamente."
                : "No se pudo clasificar el gasto.";
        }
    }
}
