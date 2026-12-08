-- Script para crear tabla de Asignación Maestro-Materia
-- Tabla que relaciona maestros con materias, grupos, salones y fechas
-- Incluye auditoría y trazabilidad completa
IF OBJECT_ID('dbo.TBL_Asignacion_Maestro_Materia', 'U') IS NULL
BEGIN
CREATE TABLE dbo.TBL_Asignacion_Maestro_Materia
(
	id_asignacion INT PRIMARY KEY IDENTITY(1,1),
	num_empleado INT NOT NULL,
	id_materia INT NOT NULL,
	grupo VARCHAR(10) NOT NULL,
	salon VARCHAR(20) NOT NULL,

	-- Campos de período de asignación
	fecha_inicio DATETIME2 NOT NULL,
	fecha_fin DATETIME2 NULL,

	-- Campos de auditoría y trazabilidad
	fecha_movimiento DATETIME2 DEFAULT GETDATE(),
	tipo_movimiento VARCHAR(50) NOT NULL,
	descripcion VARCHAR(500),
	usuario_registro VARCHAR(100) NOT NULL,
	observaciones VARCHAR(1000),

	-- Campos de control
	fecha_creacion DATETIME2 DEFAULT GETDATE(),
	fecha_modificacion DATETIME2 DEFAULT GETDATE(),
	activo BIT DEFAULT 1,

	-- Claves foráneas
	CONSTRAINT FK_Asignacion_Maestro FOREIGN KEY (num_empleado) 
		REFERENCES TBL_Registro_Maestros(num_Empleado),
	CONSTRAINT FK_Asignacion_Materia FOREIGN KEY (id_materia) 
		REFERENCES tbl_Materias(Id_Materia)

);
END;

-- Crear índices por separado y solo cuando aún no existan
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.TBL_Asignacion_Maestro_Materia') AND name = 'idx_num_empleado')
	CREATE INDEX idx_num_empleado ON dbo.TBL_Asignacion_Maestro_Materia(num_empleado);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.TBL_Asignacion_Maestro_Materia') AND name = 'idx_id_materia')
	CREATE INDEX idx_id_materia ON dbo.TBL_Asignacion_Maestro_Materia(id_materia);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.TBL_Asignacion_Maestro_Materia') AND name = 'idx_activo')
	CREATE INDEX idx_activo ON dbo.TBL_Asignacion_Maestro_Materia(activo);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.TBL_Asignacion_Maestro_Materia') AND name = 'idx_usuario_registro')
	CREATE INDEX idx_usuario_registro ON dbo.TBL_Asignacion_Maestro_Materia(usuario_registro);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.TBL_Asignacion_Maestro_Materia') AND name = 'idx_fecha_movimiento')
	CREATE INDEX idx_fecha_movimiento ON dbo.TBL_Asignacion_Maestro_Materia(fecha_movimiento);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.TBL_Asignacion_Maestro_Materia') AND name = 'idx_asignacion_maestro_materia')
	CREATE INDEX idx_asignacion_maestro_materia ON dbo.TBL_Asignacion_Maestro_Materia(num_empleado, id_materia);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.TBL_Asignacion_Maestro_Materia') AND name = 'idx_asignacion_periodo')
	CREATE INDEX idx_asignacion_periodo ON dbo.TBL_Asignacion_Maestro_Materia(fecha_inicio, fecha_fin);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.TBL_Asignacion_Maestro_Materia') AND name = 'idx_asignacion_activo_usuario')
	CREATE INDEX idx_asignacion_activo_usuario ON dbo.TBL_Asignacion_Maestro_Materia(activo, usuario_registro);

