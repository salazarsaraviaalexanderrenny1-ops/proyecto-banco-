using System;
using MySql.Data.MySqlClient;

namespace trabajo_practico_banco.CapaDatos
{
    public class CD_Ingreso
    {
        public bool EliminarIngreso(int idIngreso, int idUsuario)
        {
            using (MySqlConnection conexion = new MySqlConnection(Db.Cadena))
            {
                string sql = @"DELETE FROM ingresos
                               WHERE id_ingreso = @idIngreso
                               AND id_usuario = @idUsuario";

                using (MySqlCommand comando = new MySqlCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@idIngreso", idIngreso);
                    comando.Parameters.AddWithValue("@idUsuario", idUsuario);

                    conexion.Open();
                    return comando.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool ClasificarIngreso(int idIngreso, int idUsuario, int idCategoria)
        {
            using (MySqlConnection conexion = new MySqlConnection(Db.Cadena))
            {
                string sql = @"UPDATE ingresos
                               SET id_categoria = @idCategoria
                               WHERE id_ingreso = @idIngreso
                               AND id_usuario = @idUsuario";

                using (MySqlCommand comando = new MySqlCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@idCategoria", idCategoria);
                    comando.Parameters.AddWithValue("@idIngreso", idIngreso);
                    comando.Parameters.AddWithValue("@idUsuario", idUsuario);

                    conexion.Open();
                    return comando.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}
