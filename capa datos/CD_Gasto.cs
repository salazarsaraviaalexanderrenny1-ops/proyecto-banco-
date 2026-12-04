using System;
using MySql.Data.MySqlClient;

namespace trabajo_practico_banco.CapaDatos
{
    public class CD_Gasto
    {
        public bool EliminarGasto(int idGasto, int idUsuario)
        {
            using (MySqlConnection conexion = new MySqlConnection(Db.Cadena))
            {
                string sql = @"DELETE FROM gastos
                               WHERE id_gasto = @idGasto
                               AND id_usuario = @idUsuario";

                using (MySqlCommand comando = new MySqlCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@idGasto", idGasto);
                    comando.Parameters.AddWithValue("@idUsuario", idUsuario);

                    conexion.Open();
                    return comando.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool ClasificarGasto(int idGasto, int idUsuario, int idCategoria)
        {
            using (MySqlConnection conexion = new MySqlConnection(Db.Cadena))
            {
                string sql = @"UPDATE gastos
                               SET id_categoria = @idCategoria
                               WHERE id_gasto = @idGasto
                               AND id_usuario = @idUsuario";

                using (MySqlCommand comando = new MySqlCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@idCategoria", idCategoria);
                    comando.Parameters.AddWithValue("@idGasto", idGasto);
                    comando.Parameters.AddWithValue("@idUsuario", idUsuario);

                    conexion.Open();
                    return comando.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}