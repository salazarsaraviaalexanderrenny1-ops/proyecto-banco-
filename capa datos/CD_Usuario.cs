
using System;
using MySql.Data.MySqlClient;
using trabajo_practico_banco.CapaDatos;

namespace capa_datos
{
    public class CD_Usuario
    {
        public bool RegistrarUsuario(
            string nombre, string contrasena)
        {
            using (MySqlConnection cn =
                new MySqlConnection(Db.Cadena))
            {
                cn.Open();

                string sql = "INSERT INTO usuarios (name, pass) " +
                             "VALUES (@name, @pass)";

                using (MySqlCommand cmd =
                    new MySqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@name", nombre);
                    cmd.Parameters.AddWithValue("@pass", contrasena);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}
