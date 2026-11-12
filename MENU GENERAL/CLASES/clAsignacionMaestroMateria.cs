using System;

namespace MENU_GENERAL.CLASES
{
    internal class clAsignacionMaestroMateria
    {
        private int id_asignacion;
        private int num_empleado;
        private int id_materia;
        private string grupo;
        private string salon;
        private DateTime fechaInicio;
        private DateTime? fechaFin;
        private DateTime fechaMovimiento;
        private string tipoMovimiento;
        private string descripcion;
        private string usuarioRegistro;
        private string observaciones;
        private DateTime fechaCreacion;
        private DateTime fechaModificacion;
        private bool activo;

        // Constructor para crear una nueva asignación
        public clAsignacionMaestroMateria(int numEmp, int idMat, string gr, string sal, 
                                         DateTime fInicio, DateTime? fFin, string tipoMov,
                                         string desc, string usuario, string obs)
        {
            this.id_asignacion = 0;
            this.num_empleado = numEmp;
            this.id_materia = idMat;
            this.grupo = gr;
            this.salon = sal;
            this.fechaInicio = fInicio;
            this.fechaFin = fFin;
            this.fechaMovimiento = DateTime.Now;
            this.tipoMovimiento = tipoMov;
            this.descripcion = desc;
            this.usuarioRegistro = usuario;
            this.observaciones = obs;
            this.fechaCreacion = DateTime.Now;
            this.fechaModificacion = DateTime.Now;
            this.activo = true;
        }

        // Constructor para búsqueda por ID
        public clAsignacionMaestroMateria(int idAsignacion) 
        { 
            id_asignacion = idAsignacion; 
        }

        // Propiedades
        public int Id_Asignacion
        {
            get { return id_asignacion; }
            set { id_asignacion = value; }
        }

        public int Num_Empleado
        {
            get { return num_empleado; }
            set { num_empleado = value; }
        }

        public int Id_Materia
        {
            get { return id_materia; }
            set { id_materia = value; }
        }

        public string Grupo
        {
            get { return grupo; }
            set { grupo = value; }
        }

        public string Salon
        {
            get { return salon; }
            set { salon = value; }
        }

        public DateTime FechaInicio
        {
            get { return fechaInicio; }
            set { fechaInicio = value; }
        }

        public DateTime? FechaFin
        {
            get { return fechaFin; }
            set { fechaFin = value; }
        }

        public DateTime FechaMovimiento
        {
            get { return fechaMovimiento; }
            set { fechaMovimiento = value; }
        }

        public string TipoMovimiento
        {
            get { return tipoMovimiento; }
            set { tipoMovimiento = value; }
        }

        public string Descripcion
        {
            get { return descripcion; }
            set { descripcion = value; }
        }

        public string UsuarioRegistro
        {
            get { return usuarioRegistro; }
            set { usuarioRegistro = value; }
        }

        public string Observaciones
        {
            get { return observaciones; }
            set { observaciones = value; }
        }

        public DateTime FechaCreacion
        {
            get { return fechaCreacion; }
            set { fechaCreacion = value; }
        }

        public DateTime FechaModificacion
        {
            get { return fechaModificacion; }
            set { fechaModificacion = value; }
        }

        public bool Activo
        {
            get { return activo; }
            set { activo = value; }
        }

        // Método para guardar una nueva asignación
        public string Guardar()
        {
            string fechaFinSQL = fechaFin.HasValue ? "'" + fechaFin.Value.ToString("yyyy-MM-dd HH:mm:ss") + "'" : "NULL";

            return "Insert into TBL_Asignacion_Maestro_Materia " +
                   "(num_empleado, id_materia, grupo, salon, fecha_inicio, fecha_fin, " +
                   "fecha_movimiento, tipo_movimiento, descripcion, usuario_registro, observaciones, " +
                   "fecha_creacion, fecha_modificacion, activo) " +
                   "Values (" +
                   num_empleado + ", " + id_materia + ", '" + Global.Esc(grupo) + "', '" + 
                   Global.Esc(salon) + "', '" + fechaInicio.ToString("yyyy-MM-dd HH:mm:ss") + "', " +
                   fechaFinSQL + ", GETDATE(), '" + Global.Esc(tipoMovimiento) + "', '" +
                   Global.Esc(descripcion ?? "") + "', '" + Global.Esc(usuarioRegistro) + "', '" +
                   Global.Esc(observaciones ?? "") + "', GETDATE(), GETDATE(), 1)";
        }

        // Método para modificar una asignación existente
        public string Modificar()
        {
            string fechaFinSQL = fechaFin.HasValue ? "'" + fechaFin.Value.ToString("yyyy-MM-dd HH:mm:ss") + "'" : "NULL";

            return "Update TBL_Asignacion_Maestro_Materia set " +
                   "num_empleado=" + num_empleado + 
                   ", id_materia=" + id_materia + 
                   ", grupo='" + Global.Esc(grupo) + 
                   "', salon='" + Global.Esc(salon) + 
                   "', fecha_inicio='" + fechaInicio.ToString("yyyy-MM-dd HH:mm:ss") + 
                   "', fecha_fin=" + fechaFinSQL +
                   ", fecha_movimiento=GETDATE()" +
                   ", tipo_movimiento='" + Global.Esc(tipoMovimiento) + 
                   "', descripcion='" + Global.Esc(descripcion ?? "") + 
                   "', usuario_registro='" + Global.Esc(usuarioRegistro) + 
                   "', observaciones='" + Global.Esc(observaciones ?? "") + 
                   "', fecha_modificacion=GETDATE()" +
                   ", activo=" + (activo ? 1 : 0) +
                   " where id_asignacion=" + id_asignacion;
        }

        // Método para buscar una asignación por ID
        public string Buscar()
        {
            return "Select * from TBL_Asignacion_Maestro_Materia where id_asignacion = " + id_asignacion;
        }

        // Método para buscar asignaciones por número de empleado
        public string BuscarPorMaestro()
        {
            return "Select a.*, m.nombre as nombre_maestro, mat.nombre as nombre_materia " +
                   "from TBL_Asignacion_Maestro_Materia a " +
                   "join TBL_Registro_Maestros m on a.num_empleado = m.num_Empleado " +
                   "join tbl_Materias mat on a.id_materia = mat.Id_Materia " +
                   "where a.num_empleado = " + num_empleado;
        }

        // Método para buscar asignaciones por materia
        public string BuscarPorMateria()
        {
            return "Select a.*, m.nombre as nombre_maestro, mat.nombre as nombre_materia " +
                   "from TBL_Asignacion_Maestro_Materia a " +
                   "join TBL_Registro_Maestros m on a.num_empleado = m.num_Empleado " +
                   "join tbl_Materias mat on a.id_materia = mat.Id_Materia " +
                   "where a.id_materia = " + id_materia;
        }

        // Método para buscar todas las asignaciones activas
        public string BuscarActivas()
        {
            return "Select a.*, m.nombre as nombre_maestro, mat.nombre as nombre_materia " +
                   "from TBL_Asignacion_Maestro_Materia a " +
                   "join TBL_Registro_Maestros m on a.num_empleado = m.num_Empleado " +
                   "join tbl_Materias mat on a.id_materia = mat.Id_Materia " +
                   "where a.activo = 1 order by a.fecha_inicio desc";
        }

        // Método para eliminar una asignación (lógico, marca como inactivo)
        public string Eliminar()
        {
            return "Update TBL_Asignacion_Maestro_Materia set activo = 0, " +
                   "fecha_modificacion = GETDATE(), " +
                   "tipo_movimiento = 'DELETE', " +
                   "fecha_movimiento = GETDATE() " +
                   "where id_asignacion = " + id_asignacion;
        }

        // Método para cambiar el estado
        public string CambiarEstado(bool nuevoActivo)
        {
            return "Update TBL_Asignacion_Maestro_Materia set activo=" + (nuevoActivo ? 1 : 0) + 
                   ", fecha_movimiento=GETDATE(), " +
                   "tipo_movimiento='CAMBIO_ESTADO', " +
                   "fecha_modificacion=GETDATE() " +
                   "where id_asignacion=" + id_asignacion;
        }
    }
}
