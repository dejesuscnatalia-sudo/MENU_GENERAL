using MENU_GENERAL.CLASES;
using System;
using System.Data;
using System.Windows.Forms;

namespace MENU_GENERAL.ESCOLAR
{
    public partial class FRMAsignacionMaestroMateria : Form
    {
        private bool idEditableParaBusqueda;

        public FRMAsignacionMaestroMateria()
        {
            InitializeComponent();
        }

            // Cargar combos de maestros y materias
         /*   Global.Proteger(() =>
                new Conexion("select num_Empleado, nombre from tbl_Registro_Maestros order by nombre")
                    .LlenarCombo( "num_Empleado", "nombre"));

            Global.Proteger(() =>
                new Conexion("select Id_Materia, nombre from tbl_Materias order by nombre")
                    .LlenarCombo(cmbMaterias, "Id_Materia", "nombre"));

            // Conexiones de eventos que no estaban en el Designer
            registrarbtn.Click += registrarbtn_Click;
            registrarToolStripMenuItem.Click += (s, ev) => Global.Proteger(metregistrar);
            consultarToolStripMenuItem.Click += (s, ev) => Global.Proteger(AlternarBusquedaPorId);
            eliminarToolStripMenuItem.Click += (s, ev) => Global.Proteger(eliminar);
            salirToolStripMenuItem.Click += (s, ev) => Close();
        }
            

        private void dgvAsignaciones_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || !dgvAsignaciones.Columns.Contains("id_asignacion"))
                return;

            object id = dgvAsignaciones.Rows[e.RowIndex].Cells["id_asignacion"].Value;
            if (id == null || id == DBNull.Value)
                return;

            textBoxIdAsignacion.Text = Convert.ToString(id);
            Global.Proteger(() => buscar(false));
        }

        private void registrarbtn_Click(object sender, EventArgs e)
        {
            Global.Proteger(AlternarBusquedaPorId);
        }

        private void AlternarBusquedaPorId()
        {
            if (!idEditableParaBusqueda)
            {
                idEditableParaBusqueda = true;
                textBoxIdAsignacion.ReadOnly = false;
                textBoxIdAsignacion.Focus();
                textBoxIdAsignacion.SelectAll();
                return;
            }

            if (buscar(true))
            {
                idEditableParaBusqueda = false;
                textBoxIdAsignacion.ReadOnly = true;
            }
        }

        private void toolStripButton1_Click(object sender, EventArgs e)   // botón GUARDAR
        {
            Global.Proteger(metregistrar);
        }

        private void borrarbtn_Click(object sender, EventArgs e)
        {
            Global.Proteger(eliminar);
        }

        private void nuevoBtn_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void metregistrar()
        {
            // Validación de ID (opcional, puede generar automático)
            int idAsig = 0;
            if (!string.IsNullOrEmpty(textBoxIdAsignacion.Text.Trim()))
            {
                if (!int.TryParse(textBoxIdAsignacion.Text.Trim(), out idAsig))
                {
                    MessageBox.Show("ID de asignación debe ser un número válido.");
                    return;
                }
            }

            // Validaciones de campos obligatorios
            /*if (Global.SeleccionVacia(cmbMaestros, "Maestro")) return;
            if (Global.SeleccionVacia(cmbMaterias, "Materia")) return;
            if (Global.CampoVacio(textBoxGrupo, "Grupo")) return;
            if (Global.CampoVacio(textBoxSalon, "Salón")) return;
            if (dtpFechaInicio.Value.Date < DateTime.Today)
            {
                MessageBox.Show("La fecha de inicio debe ser hoy o una fecha futura.");
                return;
            }

            DateTime? fechaFin = null;
            if (dtpFechaFin.Checked)
            {
                fechaFin = dtpFechaFin.Value;
                if (fechaFin < dtpFechaInicio.Value)
                {
                    MessageBox.Show("La fecha de fin no puede ser anterior a la fecha de inicio.");
                    return;
                }
            }

            DateTime ahora = DateTime.Now;
            DataRow registroExistente = null;
            if (idAsig > 0)
            {
                DataTable existentes = new Conexion(new clAsignacionMaestroMateria(idAsig).consultar())
                    .CONSULTAR().Tables["Tabla"];
                if (existentes.Rows.Count > 0)
                    registroExistente = existentes.Rows[0];

                if (registroExistente == null)
                {
                    MessageBox.Show("No existe una asignación con ese ID. Limpie el formulario para registrar una nueva.");
                    return;
                }
            }

            bool existe = registroExistente != null;
            string usuario = existe
                ? Convert.ToString(registroExistente["usuario_registro"])
                : Environment.UserName;
            string tipoMovimiento;
            if (!existe)
            {
                tipoMovimiento = "CREADO";
            }
            else
            {
                bool reasignacion = CambioDeReasignacion(registroExistente);
                bool otrosCambios = HayOtrosCambios(registroExistente);
                if (!reasignacion && !otrosCambios)
                {
                    MessageBox.Show("No hay cambios para guardar.");
                    return;
                }

                tipoMovimiento = reasignacion ? "REASIGNACION" : "ACTUALIZADO";
            }

            DateTime fechaCreacion = existe
                ? Convert.ToDateTime(registroExistente["fecha_creacion"])
                : ahora;

            clAsignacionMaestroMateria o = new clAsignacionMaestroMateria(
                idAsig,
                Convert.ToInt32(cmbMaestros.SelectedValue),
                Convert.ToInt32(cmbMaterias.SelectedValue),
                textBoxGrupo.Text.Trim(),
                textBoxSalon.Text.Trim(),
                ahora,
                tipoMovimiento,
                textBoxDescripcion.Text.Trim(),
                usuario,
                dtpFechaInicio.Value,
                fechaFin,
                true,
                textBoxObservaciones.Text.Trim(),
                fechaCreacion,
                ahora);

            int idGuardado;
            if (existe)
            {
                new Conexion(o.modificar()).EJECUTAR();
                idGuardado = idAsig;
            }
            else
            {
                idGuardado = new Conexion(o.grabarYObtenerId()).EJECUTAR_ESCALAR_INT();
            }

            textBoxIdAsignacion.Text = idGuardado.ToString();
            idEditableParaBusqueda = false;
            textBoxIdAsignacion.ReadOnly = true;
            CargarListaAsignaciones();
            buscar(false);
            MessageBox.Show(existe ? "Registro actualizado con éxito" : "Asignación creada con ID " + idGuardado + ".");
        }

        private bool buscar(bool avisar)
        {
            int id;
            if (!int.TryParse(textBoxIdAsignacion.Text.Trim(), out id))
            {
                if (avisar) MessageBox.Show("Capture un ID de asignación válido.");
                return false;
            }

            DataTable t = new Conexion(new clAsignacionMaestroMateria(id).consultar()).CONSULTAR().Tables["Tabla"];
            if (t.Rows.Count > 0)
            {
                textBoxIdAsignacion.Text = t.Rows[0]["id_asignacion"].ToString();
                Global.SeleccionarCombo(cmbMaestros, t.Rows[0]["num_empleado"]);
                Global.SeleccionarCombo(cmbMaterias, t.Rows[0]["id_materia"]);
                textBoxGrupo.Text = t.Rows[0]["grupo"].ToString();
                textBoxSalon.Text = t.Rows[0]["salon"].ToString();

                dtpFechaInicio.Value = Convert.ToDateTime(t.Rows[0]["fecha_inicio"]);

                if (t.Rows[0]["fecha_fin"] != DBNull.Value)
                {
                    dtpFechaFin.Checked = true;
                    dtpFechaFin.Value = Convert.ToDateTime(t.Rows[0]["fecha_fin"]);
                }
                else
                {
                    dtpFechaFin.Checked = false;
                }

                textBoxDescripcion.Text = t.Rows[0]["descripcion"].ToString();
                textBoxObservaciones.Text = t.Rows[0]["observaciones"].ToString();

                return true;
            }
            else if (avisar)
            {
                MessageBox.Show("No existe este dato");
            }

            return false;
        }

        private bool CambioDeReasignacion(DataRow registro)
        {
            return Convert.ToInt32(registro["num_empleado"]) != Convert.ToInt32(cmbMaestros.SelectedValue) ||
                Convert.ToInt32(registro["id_materia"]) != Convert.ToInt32(cmbMaterias.SelectedValue) ||
                !string.Equals(Convert.ToString(registro["grupo"]), textBoxGrupo.Text.Trim(), StringComparison.Ordinal);
        }

        private bool HayOtrosCambios(DataRow registro)
        {
            bool fechaFinAnteriorExiste = registro["fecha_fin"] != DBNull.Value;
            bool fechaFinCambiada = dtpFechaFin.Checked != fechaFinAnteriorExiste ||
                (dtpFechaFin.Checked && Convert.ToDateTime(registro["fecha_fin"]).Date != dtpFechaFin.Value.Date);

            return !string.Equals(Convert.ToString(registro["salon"]), textBoxSalon.Text.Trim(), StringComparison.Ordinal) ||
                !string.Equals(Convert.ToString(registro["descripcion"]), textBoxDescripcion.Text.Trim(), StringComparison.Ordinal) ||
                !string.Equals(Convert.ToString(registro["observaciones"]), textBoxObservaciones.Text.Trim(), StringComparison.Ordinal) ||
                Convert.ToDateTime(registro["fecha_inicio"]).Date != dtpFechaInicio.Value.Date ||
                fechaFinCambiada;
        }

        private void eliminar()
        {
            int id;
            if (!int.TryParse(textBoxIdAsignacion.Text.Trim(), out id))
            {
                MessageBox.Show("Capture un ID de asignación válido.");
                return;
            }

            clAsignacionMaestroMateria o = new clAsignacionMaestroMateria(id);
            if (new Conexion(o.consultar()).CONSULTAR().Tables["Tabla"].Rows.Count == 0)
            {
                MessageBox.Show("El registro no existe");
                return;
            }
            if (MessageBox.Show("¿Desea eliminar este registro?\n(Se marcará como inactivo)", "Eliminar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            new Conexion(o.eliminar()).EJECUTAR();
            MessageBox.Show("La asignación se canceló y se marcó como inactiva.");
            CargarListaAsignaciones();
            buscar(false);
        }

        private void Limpiar()
        {
            textBoxIdAsignacion.Clear();
            idEditableParaBusqueda = false;
            textBoxIdAsignacion.ReadOnly = true;
            cmbMaestros.SelectedIndex = -1;
            cmbMaterias.SelectedIndex = -1;
            textBoxGrupo.Clear();
            textBoxSalon.Clear();
            dtpFechaInicio.Value = DateTime.Now;
            dtpFechaFin.Checked = false;
            textBoxDescripcion.Clear();
            textBoxObservaciones.Clear();
        }

        private void CargarListaAsignaciones()
        {
            DataTable dt = new Conexion(new clAsignacionMaestroMateria().consultarActivas())
                .CONSULTAR().Tables["Tabla"];
            dgvAsignaciones.DataSource = dt;
        }

        private void FRMAsignacionMaestroMateria_Load(object sender, EventArgs e)
        {
            Global.Proteger(() =>
            {
                CargarListaAsignaciones();
                DataTable ultima = new Conexion(new clAsignacionMaestroMateria().consultarUltimaAsignacion())
                    .CONSULTAR().Tables["Tabla"];
                if (ultima.Rows.Count > 0)
                {
                    textBoxIdAsignacion.Text = Convert.ToString(ultima.Rows[0]["id_asignacion"]);
                    buscar(false);
                }
            });
        }*/
            
        private void button1_Click(object sender, EventArgs e)
        {
            CLASES.clMaestro G =new CLASES.clMaestro();
            CLASES.Conexion con = new CLASES.Conexion();
            if(con.Execute(G.ConsultaGeneral(), 0) == true)
            {
                if(con.FielValue != "")
                {
                    txtclavemaestro.Text = con.FielValue;
                    CLASES.clMaestro B = new CLASES.clMaestro(int.Parse(txtclavemaestro.Text));
                    DataSet ds = new DataSet();
                    ds= con.CONSULTAR();
                }


                //consultarmaestro();
            }

        }
        
    }
}
