using System;
using trabajo_practico_banco.CapaDatos;

namespace PruebaConexionMySQL
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CD_ConexionPrueba prueba = new CD_ConexionPrueba();

            string resultado = prueba.ProbarConexion();

            Console.WriteLine(resultado);

            Console.ReadKey();
        }
    }
}
