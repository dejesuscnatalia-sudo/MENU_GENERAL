using System;
using System.Data;
using System.Windows.Forms;

namespace MENU_GENERAL.ESCOLAR
{
    public partial class SearchForm : Form
    {

        public SearchForm()
        {
            InitializeComponent();
            cmbLookIn.SelectedIndexChanged += (sender, e) => cargarDataGrid();
            cmbMatch.SelectedIndexChanged += (sender, e) => cargarDataGrid();
        }
        private string mReturnValue;
        private string mReturnName;
        internal string ReturnValue
        {
            get { return mReturnValue; }
        }
        internal string ReturnName
        {
            get { return mReturnName; }
        }
        internal int mColNumber;
        internal DataSet mDS;

        private const string TodasLasColumnas = "(Todos los campos)";

        private void btn_Cancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_search_Click(object sender, EventArgs e)
        {
            cargarDataGrid();
        }

        private void SearchForm_Load(object sender, EventArgs e)
        {
            cargainicial();
        }

        private void txtFindWhat_TextChanged(object sender, EventArgs e)
        {
            cargarDataGrid();
        }

        private void cargarDataGrid()
        {
            try
            {
                if (mDS == null || mDS.Tables.Count == 0 || cmbLookIn.SelectedIndex < 0)
                    return;

                DataTable origen = mDS.Tables[0];
                DataTable resultado = origen.Clone();
                string criterio = txtFindWhat.Text.Trim();
                bool buscarEnTodos = cmbLookIn.SelectedIndex == 0;
                int modoCoincidencia = cmbMatch.SelectedIndex < 0 ? 0 : cmbMatch.SelectedIndex;
                int inicioColumna = buscarEnTodos ? 0 : cmbLookIn.SelectedIndex - 1;
                int finColumna = buscarEnTodos ? origen.Columns.Count : inicioColumna + 1;

                foreach (DataRow fila in origen.Rows)
                {
                    bool coincide = string.IsNullOrEmpty(criterio);

                    for (int indice = inicioColumna; !coincide && indice < finColumna; indice++)
                    {
                        if (!fila.IsNull(indice))
                        {
                            string valor = Convert.ToString(
                                fila[indice],
                                System.Globalization.CultureInfo.CurrentCulture);
                            coincide = Coincide(valor, criterio, modoCoincidencia);
                        }
                    }

                    if (coincide)
                        resultado.ImportRow(fila);
                }

                dg.DataSource = resultado;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
        private bool Coincide(string valor, string criterio, int modo)
        {
            StringComparison comparacion = StringComparison.CurrentCultureIgnoreCase;

            switch (modo)
            {
                case 1:
                    return string.Equals(valor, criterio, comparacion);
                case 2:
                    return valor.StartsWith(criterio, comparacion);
                default:
                    return valor.IndexOf(criterio, comparacion) >= 0;
            }
        }

        private void cargainicial()
        {
            try
            {
                if (mDS == null || mDS.Tables.Count == 0)
                    throw new InvalidOperationException("No hay datos disponibles para realizar la búsqueda.");

                cmbLookIn.Items.Clear();
                cmbLookIn.Items.Add(TodasLasColumnas);
                foreach (DataColumn columna in mDS.Tables[0].Columns)
                    cmbLookIn.Items.Add(columna.ColumnName);

                cmbLookIn.SelectedIndex = 0;
                cmbMatch.SelectedIndex = 0;
                dg.DataSource = mDS.Tables[0];
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (dg.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un maestro de la lista.");
                return;
            }

            DataRowView filaSeleccionada = dg.CurrentRow.DataBoundItem as DataRowView;
            if (filaSeleccionada == null)
            {
                MessageBox.Show("No se pudo obtener el registro seleccionado.");
                return;
            }

            int indiceId = BuscarColumna("num_Empleado");
            if (indiceId < 0)
                indiceId = mColNumber;

            int indiceNombre = BuscarColumna("nombre");
            if (indiceId < 0 || indiceId >= filaSeleccionada.Row.Table.Columns.Count || indiceNombre < 0)
            {
                MessageBox.Show("La consulta debe incluir las columnas num_Empleado y nombre.");
                return;
            }

            object id = filaSeleccionada.Row[indiceId];
            object nombre = filaSeleccionada.Row[indiceNombre];
            if (id == DBNull.Value || nombre == DBNull.Value)
            {
                MessageBox.Show("El registro seleccionado no contiene el ID o el nombre del maestro.");
                return;
            }

            mReturnValue = Convert.ToString(id);
            mReturnName = Convert.ToString(nombre);
            DialogResult = DialogResult.OK;
            Close();
        }

        private int BuscarColumna(string nombre)
        {
            if (mDS == null || mDS.Tables.Count == 0)
                return -1;

            for (int indice = 0; indice < mDS.Tables[0].Columns.Count; indice++)
            {
                if (string.Equals(mDS.Tables[0].Columns[indice].ColumnName, nombre,
                    StringComparison.OrdinalIgnoreCase))
                    return indice;
            }

            return -1;
        }
    }

}
