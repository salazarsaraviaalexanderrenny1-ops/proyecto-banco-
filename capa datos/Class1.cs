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
        public Usuario BuscarUsuario(Usuario usuario)
        {
            const string sql = "SELECT name FROM usuarios WHERE name = @name AND pass = @pass LIMIT 1";

            using (MySqlConnection conexion = new MySqlConnection(Db.Cadena))
            {
                conexion.Open();

                using (MySqlCommand comando = new MySqlCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@name", usuario.Nombre);
                    comando.Parameters.AddWithValue("@pass", usuario.Clave);

                    using (MySqlDataReader lector = comando.ExecuteReader())
                    {
                        if (lector.Read())
                        {
                            Usuario usuarioEncontrado = new Usuario();
                            usuarioEncontrado.Nombre = Convert.ToString(lector["name"]);
                            return usuarioEncontrado;
                        }
                    }
                }
            }

            return null;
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
                //AsegurarTabla(conexion);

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
                //AsegurarTabla(conexion);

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
                //AsegurarTabla(conexion);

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
        public List<Movimiento> Buscar(string usuario, DateTime? desde, DateTime? hasta, string categoria)
        {
            List<Movimiento> movimientos = new List<Movimiento>();

            using (MySqlConnection conexion = new MySqlConnection(Db.Cadena))
            {
                conexion.Open();

                string sql = @"SELECT id, tipo, categoria, descripcion, monto, fecha
                    FROM movimientos
                    WHERE usuario = @usuario";

                if (desde.HasValue)
                    sql += " AND DATE(fecha) >= @desde";

                if (hasta.HasValue)
                    sql += " AND DATE(fecha) <= @hasta";

                if (!string.IsNullOrWhiteSpace(categoria) && categoria != "Todas")
                    sql += " AND categoria = @categoria";

                sql += " ORDER BY fecha DESC, id DESC";

                using (MySqlCommand comando = new MySqlCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@usuario", usuario);

                    if (desde.HasValue)
                        comando.Parameters.AddWithValue("@desde", desde.Value.Date);

                    if (hasta.HasValue)
                        comando.Parameters.AddWithValue("@hasta", hasta.Value.Date);

                    if (!string.IsNullOrWhiteSpace(categoria) && categoria != "Todas")
                        comando.Parameters.AddWithValue("@categoria", categoria);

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
    }

    public class CD_Presupuesto
    {
        private static void AsegurarTablas(MySqlConnection conexion)
        {
            const string crearPeriodos = @"CREATE TABLE IF NOT EXISTS presupuesto_periodos (
                id INT NOT NULL AUTO_INCREMENT,
                usuario VARCHAR(100) NOT NULL,
                fecha_desde DATE NOT NULL,
                fecha_hasta DATE NOT NULL,
                monto_total DECIMAL(12,2) NOT NULL DEFAULT 0,
                PRIMARY KEY (id),
                UNIQUE KEY uq_presupuesto_usuario (usuario)
            ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4";

            const string crearGastos = @"CREATE TABLE IF NOT EXISTS presupuesto_gastos (
                id INT NOT NULL AUTO_INCREMENT,
                periodo_id INT NOT NULL,
                descripcion VARCHAR(150) NOT NULL,
                monto DECIMAL(12,2) NOT NULL,
                fecha DATETIME NOT NULL,
                PRIMARY KEY (id),
                INDEX ix_presupuesto_gastos_periodo_fecha (periodo_id, fecha),
                CONSTRAINT fk_gasto_periodo FOREIGN KEY (periodo_id)
                    REFERENCES presupuesto_periodos(id) ON DELETE CASCADE
            ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4";

            using (MySqlCommand comando = new MySqlCommand(crearPeriodos, conexion))
                comando.ExecuteNonQuery();

            const string revisarMonto = @"SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS
                WHERE TABLE_SCHEMA = DATABASE()
                    AND TABLE_NAME = 'presupuesto_periodos'
                    AND COLUMN_NAME = 'monto_total'";

            using (MySqlCommand comando = new MySqlCommand(revisarMonto, conexion))
            {
                if (Convert.ToInt32(comando.ExecuteScalar()) == 0)
                {
                    const string agregarMonto = "ALTER TABLE presupuesto_periodos ADD COLUMN monto_total DECIMAL(12,2) NOT NULL DEFAULT 0";
                    using (MySqlCommand alter = new MySqlCommand(agregarMonto, conexion))
                        alter.ExecuteNonQuery();
                }
            }

            using (MySqlCommand comando = new MySqlCommand(crearGastos, conexion))
                comando.ExecuteNonQuery();
        }

        public PresupuestoPeriodo ObtenerPeriodo(string usuario)
        {
            const string sql = @"SELECT id, fecha_desde, fecha_hasta, monto_total
                FROM presupuesto_periodos WHERE usuario = @usuario LIMIT 1";

            using (MySqlConnection conexion = new MySqlConnection(Db.Cadena))
            {
                conexion.Open();
                //AsegurarTablas(conexion);

                using (MySqlCommand comando = new MySqlCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@usuario", usuario);
                    using (MySqlDataReader lector = comando.ExecuteReader())
                    {
                        if (!lector.Read())
                            return null;

                        return new PresupuestoPeriodo
                        {
                            Id = Convert.ToInt32(lector["id"]),
                            Usuario = usuario,
                            Desde = Convert.ToDateTime(lector["fecha_desde"]),
                            Hasta = Convert.ToDateTime(lector["fecha_hasta"]),
                            MontoTotal = Convert.ToDecimal(lector["monto_total"])
                        };
                    }
                }
            }
        }

        public int GuardarPeriodo(string usuario, DateTime desde, DateTime hasta, decimal montoTotal)
        {
            const string sql = @"INSERT INTO presupuesto_periodos
                    (usuario, fecha_desde, fecha_hasta, monto_total)
                VALUES (@usuario, @desde, @hasta, @monto)
                ON DUPLICATE KEY UPDATE id = LAST_INSERT_ID(id),
                    fecha_desde = VALUES(fecha_desde),
                    fecha_hasta = VALUES(fecha_hasta),
                    monto_total = VALUES(monto_total)";

            using (MySqlConnection conexion = new MySqlConnection(Db.Cadena))
            {
                conexion.Open();
                //AsegurarTablas(conexion);

                using (MySqlCommand comando = new MySqlCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@usuario", usuario);
                    comando.Parameters.AddWithValue("@desde", desde);
                    comando.Parameters.AddWithValue("@hasta", hasta);
                    comando.Parameters.AddWithValue("@monto", montoTotal);
                    comando.ExecuteNonQuery();
                    return Convert.ToInt32(comando.LastInsertedId);
                }
            }
        }

        public List<GastoPresupuesto> ListarGastos(int periodoId)
        {
            List<GastoPresupuesto> lista = new List<GastoPresupuesto>();
            if (periodoId <= 0)
                return lista;

            const string sql = @"SELECT id, descripcion, monto, fecha
                FROM presupuesto_gastos WHERE periodo_id = @id
                ORDER BY fecha DESC, id DESC";

            using (MySqlConnection conexion = new MySqlConnection(Db.Cadena))
            {
                conexion.Open();
                //AsegurarTablas(conexion);

                using (MySqlCommand comando = new MySqlCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@id", periodoId);
                    using (MySqlDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            lista.Add(new GastoPresupuesto
                            {
                                Id = Convert.ToInt32(lector["id"]),
                                PeriodoId = periodoId,
                                Descripcion = Convert.ToString(lector["descripcion"]),
                                Monto = Convert.ToDecimal(lector["monto"]),
                                Fecha = Convert.ToDateTime(lector["fecha"])
                            });
                        }
                    }
                }
            }

            return lista;
        }

        public void RegistrarGasto(int periodoId, string descripcion, decimal monto, DateTime fecha)
        {
            const string sql = @"INSERT INTO presupuesto_gastos
                (periodo_id, descripcion, monto, fecha)
                VALUES (@periodo, @descripcion, @monto, @fecha)";

            using (MySqlConnection conexion = new MySqlConnection(Db.Cadena))
            {
                conexion.Open();
                //AsegurarTablas(conexion);

                using (MySqlCommand comando = new MySqlCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@periodo", periodoId);
                    comando.Parameters.AddWithValue("@descripcion", descripcion);
                    comando.Parameters.AddWithValue("@monto", monto);
                    comando.Parameters.AddWithValue("@fecha", fecha);
                    comando.ExecuteNonQuery();
                }
            }
        }

        public void EliminarGasto(int id)
        {
            using (MySqlConnection conexion = new MySqlConnection(Db.Cadena))
            {
                conexion.Open();
                //AsegurarTablas(conexion);

                using (MySqlCommand comando = new MySqlCommand(
                    "DELETE FROM presupuesto_gastos WHERE id = @id", conexion))
                {
                    comando.Parameters.AddWithValue("@id", id);
                    comando.ExecuteNonQuery();
                }
            }
        }
    }
}

