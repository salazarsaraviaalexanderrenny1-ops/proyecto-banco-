using System;
using System.Collections.Generic;
using System.Configuration;
using MySql.Data.MySqlClient;
using trabajo_practico_banco.CapaEntidad;

namespace trabajo_practico_banco.CapaDatos
{
    public static class Db
    {
        public static string Cadena
        {
            get
            {
                ConnectionStringSettings config = ConfigurationManager.ConnectionStrings["BancoMySql"];
                if (config == null)
                    throw new ConfigurationErrorsException("Falta la cadena de conexión BancoMySql en App.config.");

                return config.ConnectionString;
            }
        }
    }

    public class CD_Usuario
    {
        public bool IniciarSesion(Usuario usuario)
        {
            const string sql = "SELECT COUNT(*) FROM usuarios WHERE name = @name AND pass = @pass";

            using (MySqlConnection conexion = new MySqlConnection(Db.Cadena))
            using (MySqlCommand comando = new MySqlCommand(sql, conexion))
            {
                comando.Parameters.AddWithValue("@name", usuario.Nombre);
                comando.Parameters.AddWithValue("@pass", usuario.Clave);
                conexion.Open();

                object resultado = comando.ExecuteScalar();
                if (resultado == null || resultado == DBNull.Value)
                    return false;

                return Convert.ToInt32(resultado) == 1;
            }
        }
    }

    public class CD_Movimiento
    {
        private static void AsegurarTabla(MySqlConnection conexion)
        {
            const string sql = @"CREATE TABLE IF NOT EXISTS movimientos (
                id INT UNSIGNED NOT NULL AUTO_INCREMENT,
                usuario VARCHAR(100) NOT NULL,
                tipo ENUM('Ingreso','Gasto') NOT NULL,
                categoria VARCHAR(60) NOT NULL,
                descripcion VARCHAR(255) NULL,
                monto DECIMAL(12,2) NOT NULL,
                fecha DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                PRIMARY KEY (id),
                INDEX ix_movimientos_usuario_fecha (usuario, fecha)
            ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4";

            using (MySqlCommand comando = new MySqlCommand(sql, conexion))
                comando.ExecuteNonQuery();
        }

        public void Registrar(string usuario, Movimiento movimiento)
        {
            using (MySqlConnection conexion = new MySqlConnection(Db.Cadena))
            {
                conexion.Open();
                AsegurarTabla(conexion);

                const string sql = @"INSERT INTO movimientos
                    (usuario, tipo, categoria, descripcion, monto, fecha)
                    VALUES (@usuario, @tipo, @categoria, @descripcion, @monto, CURRENT_TIMESTAMP)";

                using (MySqlCommand comando = new MySqlCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@usuario", usuario);
                    comando.Parameters.AddWithValue("@tipo", movimiento.Tipo);
                    comando.Parameters.AddWithValue("@categoria", movimiento.Categoria);
                    comando.Parameters.AddWithValue("@descripcion",
                        string.IsNullOrWhiteSpace(movimiento.Descripcion)
                            ? (object)DBNull.Value
                            : movimiento.Descripcion.Trim());
                    comando.Parameters.AddWithValue("@monto", movimiento.Monto);
                    comando.ExecuteNonQuery();
                }
            }
        }

        public List<Movimiento> Listar(string usuario)
        {
            List<Movimiento> movimientos = new List<Movimiento>();

            using (MySqlConnection conexion = new MySqlConnection(Db.Cadena))
            {
                conexion.Open();
                AsegurarTabla(conexion);

                const string sql = @"SELECT id, tipo, categoria, descripcion, monto, fecha
                    FROM movimientos
                    WHERE usuario = @usuario
                    ORDER BY fecha DESC, id DESC";

                using (MySqlCommand comando = new MySqlCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@usuario", usuario);

                    using (MySqlDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            movimientos.Add(new Movimiento
                            {
                                Id = Convert.ToInt32(lector["id"]),
                                Tipo = Convert.ToString(lector["tipo"]),
                                Categoria = Convert.ToString(lector["categoria"]),
                                Descripcion = lector["descripcion"] == DBNull.Value
                                    ? ""
                                    : Convert.ToString(lector["descripcion"]),
                                Monto = Convert.ToDecimal(lector["monto"]),
                                Fecha = Convert.ToDateTime(lector["fecha"])
                            });
                        }
                    }
                }
            }

            return movimientos;
        }

        public decimal ObtenerSaldo(string usuario)
        {
            using (MySqlConnection conexion = new MySqlConnection(Db.Cadena))
            {
                conexion.Open();
                AsegurarTabla(conexion);

                const string sql = @"SELECT COALESCE(
                    SUM(CASE WHEN tipo = 'Ingreso' THEN monto ELSE -monto END), 0)
                    FROM movimientos
                    WHERE usuario = @usuario";

                using (MySqlCommand comando = new MySqlCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@usuario", usuario);
                    return Convert.ToDecimal(comando.ExecuteScalar());
                }
            }
        }
    }
}
