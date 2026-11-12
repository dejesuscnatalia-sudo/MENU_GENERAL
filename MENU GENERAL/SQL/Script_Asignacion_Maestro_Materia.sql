-- Script para crear tabla de Asignación Maestro-Materia
-- Tabla que relaciona maestros con materias, grupos, salones y fechas
-- Incluye auditoría y trazabilidad completa
drop table tbl_asignacion_maestro_materia
CREATE TABLE TBL_Asignacion_Maestro_Materia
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
		REFERENCES tbl_Materias(Id_Materia),

	-- Índices para mejor rendimiento en búsquedas
	INDEX idx_num_empleado (num_empleado),
	INDEX idx_id_materia (id_materia),
	INDEX idx_activo (activo),
	INDEX idx_usuario_registro (usuario_registro),
	INDEX idx_fecha_movimiento (fecha_movimiento)
);

-- Crear índices compuestos adicionales
CREATE INDEX idx_asignacion_maestro_materia ON TBL_Asignacion_Maestro_Materia(num_empleado, id_materia);
CREATE INDEX idx_asignacion_periodo ON TBL_Asignacion_Maestro_Materia(fecha_inicio, fecha_fin);
CREATE INDEX idx_asignacion_activo_usuario ON TBL_Asignacion_Maestro_Materia(activo, usuario_registro);

