using System;
using System.Collections.Generic;
using trabajo_practico_banco.CapaEntidad;
using trabajo_practico_banco.CapaDatos;

namespace trabajo_practico_banco.CapaNegocio
{
    public class CN_Usuario
    {
        private readonly CD_Usuario datos = new CD_Usuario();

        public bool IniciarSesion(string nombre, string clave)
        {
            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(clave))
                return false;

            Usuario usuario = new Usuario
            {
                Nombre = nombre.Trim(),
                Clave = clave
            };

            Usuario usuarioEncontrado = datos.BuscarUsuario(usuario);
            return usuarioEncontrado != null;
        }
    }

    public class CN_Movimiento
    {
        private readonly CD_Movimiento datos = new CD_Movimiento();

        public void Registrar(string usuario, Movimiento movimiento)
        {
            if (string.IsNullOrWhiteSpace(usuario))
                throw new ArgumentException("No se identificó al usuario.");

            if (movimiento == null)
                throw new ArgumentNullException("movimiento");

            if (movimiento.Tipo != "Ingreso" && movimiento.Tipo != "Gasto")
                throw new ArgumentException("El tipo debe ser Ingreso o Gasto.");

            if (string.IsNullOrWhiteSpace(movimiento.Categoria))
                throw new ArgumentException("Selecciona una categoría.");

            if (movimiento.Monto <= 0)
                throw new ArgumentException("El monto debe ser mayor que cero.");

            datos.Registrar(usuario, movimiento);
        }

        public List<Movimiento> Listar(string usuario)
        {
            return datos.Listar(usuario);
        }

        public decimal ObtenerSaldo(string usuario)
        {
            return datos.ObtenerSaldo(usuario);
        }

        public List<Movimiento> Buscar(string usuario, DateTime? desde, DateTime? hasta, string categoria)
        {
            if (string.IsNullOrWhiteSpace(usuario))
                throw new ArgumentException("No se identificó al usuario.");

            if (desde.HasValue && hasta.HasValue && hasta.Value.Date < desde.Value.Date)
                throw new ArgumentException("La fecha final no puede ser menor que la fecha inicial.");

            return datos.Buscar(usuario, desde, hasta, categoria);
        }
    }

    public class CN_Presupuesto
    {
        private readonly CD_Presupuesto datos = new CD_Presupuesto();

        public PresupuestoPeriodo ObtenerPeriodo(string usuario)
        {
            if (string.IsNullOrWhiteSpace(usuario))
                throw new ArgumentException("Usuario requerido.");

            return datos.ObtenerPeriodo(usuario.Trim());
        }

        public int GuardarPeriodo(string usuario, DateTime desde, DateTime hasta, decimal montoTotal)
        {
            if (string.IsNullOrWhiteSpace(usuario))
                throw new ArgumentException("Usuario requerido.");

            if (hasta.Date < desde.Date)
                throw new ArgumentException("La fecha final debe ser posterior a la inicial.");

            if (montoTotal <= 0)
                throw new ArgumentException("El presupuesto debe ser mayor que cero.");

            return datos.GuardarPeriodo(usuario.Trim(), desde.Date, hasta.Date, montoTotal);
        }

        public List<GastoPresupuesto> ListarGastos(int periodoId)
        {
            return datos.ListarGastos(periodoId);
        }

        public void RegistrarGasto(int periodoId, string descripcion, decimal monto)
        {
            if (periodoId <= 0)
                throw new ArgumentException("Primero guarda el presupuesto.");

            if (string.IsNullOrWhiteSpace(descripcion))
                throw new ArgumentException("Escribe una descripción del gasto.");

            if (monto <= 0)
                throw new ArgumentException("El gasto debe ser mayor que cero.");

            datos.RegistrarGasto(periodoId, descripcion.Trim(), monto, DateTime.Now);
        }

        public void EliminarGasto(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Gasto no válido.");

            datos.EliminarGasto(id);
        }
    }
}

