-- Ejecutar una sola vez en la base de datos `banco`.
CREATE TABLE IF NOT EXISTS presupuesto_periodos (
    id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
    usuario VARCHAR(100) NOT NULL,
    fecha_desde DATE NOT NULL,
    fecha_hasta DATE NOT NULL,
    monto_total DECIMAL(12,2) NOT NULL DEFAULT 0,
    UNIQUE KEY uq_presupuesto_usuario (usuario)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- Añade monto_total a instalaciones que usaron la versión anterior.
SET @agregar_monto = IF(
    (SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS
     WHERE TABLE_SCHEMA = DATABASE()
       AND TABLE_NAME = 'presupuesto_periodos'
       AND COLUMN_NAME = 'monto_total') = 0,
    'ALTER TABLE presupuesto_periodos ADD COLUMN monto_total DECIMAL(12,2) NOT NULL DEFAULT 0',
    'SELECT 1'
);
PREPARE instruccion FROM @agregar_monto;
EXECUTE instruccion;
DEALLOCATE PREPARE instruccion;

CREATE TABLE IF NOT EXISTS presupuesto_gastos (
    id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
    periodo_id INT NOT NULL,
    descripcion VARCHAR(150) NOT NULL,
    monto DECIMAL(12,2) NOT NULL,
    fecha DATETIME NOT NULL,
    CONSTRAINT fk_gasto_periodo FOREIGN KEY (periodo_id)
        REFERENCES presupuesto_periodos(id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
