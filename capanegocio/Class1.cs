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

            return datos.IniciarSesion(usuario);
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
    }
}
