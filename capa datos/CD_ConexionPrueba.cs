using System;
using MySql.Data.MySqlClient;

namespace trabajo_practico_banco.CapaDatos
{
    public class CD_ConexionPrueba
    {
        public string ProbarConexion()
        {
            try
            {
                using (MySqlConnection conexion = new MySqlConnection(Db.Cadena))
                {
                    conexion.Open();

                    return "Conexión exitosa con MySQL.";
                }
            }
            catch (Exception ex)
            {
                return "Error de conexión: " + ex.Message;
            }
        }
    }
}