using System;

namespace trabajo_practico_banco.CapaEntidad
{
    public class Usuario
    {
        public string Nombre { get; set; }
        public string Clave { get; set; }
    }

    public class Movimiento
    {
        public int Id { get; set; }
        public string Tipo { get; set; }
        public string Categoria { get; set; }
        public string Descripcion { get; set; }
        public decimal Monto { get; set; }
        public DateTime Fecha { get; set; }
    }
}
