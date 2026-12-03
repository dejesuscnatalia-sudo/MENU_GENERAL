using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MENU_GENERAL.ESCOLAR
{
    public partial class SearchForm : Form
    {

        public SearchForm()
        {
            InitializeComponent();
        }
        private string mReturnValue;
        internal string ReturnValue
        {
            get { return mReturnValue; }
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

        private string GetColumnExpression()
        {
            cmbLookIn.Items.Clear();
            cmbLookIn.Items.Add(TodasLasColumnas);

            foreach (DataColumn columna in mDS.Tables[0].Columns)
                cmbLookIn.Items.Add(columna.ColumnName);

            cmbLookIn.SelectedIndex = 0;
            return "[" + mDS.Tables[0].Columns[cmbLookIn.SelectedIndex].ColumnName.Replace("]", "]]") + "]";
        }

        private string EscapeStringValue(string value)
        {
            return value.Replace("'", "''");
        }

        private void txtFindWhat_TextChanged(object sender, EventArgs e)
        {
         cargarDataGrid();

        }
        private void cargarDataGrid()
        {
            try
            {
                if(txtFindWhat.Text==null)
                {

                }

                DataView d = new DataView(mDS.Tables[0]);

                if (cmbLookIn.SelectedIndex < 0)
                {
                    return;
                }

                if ((mDS.Tables[0].Columns[cmbLookIn.SelectedIndex].DataType.ToString())
                    == "System.String")
                {
                    DataView dv = new DataView(mDS.Tables[0]);
                    switch (cmbMatch.SelectedIndex)
                    {
                        case 0:
                            dv.RowFilter = GetColumnExpression() + " LIKE '%" + EscapeStringValue(txtFindWhat.Text) + "%'";
                            break;
                        case 1:
                            dv.RowFilter = GetColumnExpression() + " = '" + EscapeStringValue(txtFindWhat.Text) + "'";
                            break;
                        case 2:
                            dv.RowFilter = GetColumnExpression() + " LIKE '" + EscapeStringValue(txtFindWhat.Text) + "%'";
                            break;

                    }
                    dg.DataSource = dv;
                }
                else if ((mDS.Tables[0].Columns[cmbLookIn.SelectedIndex].DataType.ToString())
                    == "System.DateTime")
                {
                    DataView dv = new DataView(mDS.Tables[0]);
                    if (string.IsNullOrWhiteSpace(txtFindWhat.Text))
                    {
                        dv.RowFilter = string.Empty;
                    }
                    else if (DateTime.TryParse(txtFindWhat.Text, out DateTime dateValue))
                    {
                        dv.RowFilter = GetColumnExpression() + "=#" + dateValue.ToString("MM/dd/yyyy") + "#";
                    }
                    dg.DataSource = dv;
                }
                else
                {
                    DataView dv = new DataView(mDS.Tables[0]);
                    if (string.IsNullOrWhiteSpace(txtFindWhat.Text))
                    {
                        dv.RowFilter = string.Empty;
                    }
                    else if (decimal.TryParse(txtFindWhat.Text, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal numericValue))
                    {
                        dv.RowFilter = GetColumnExpression() + "=" + numericValue.ToString(System.Globalization.CultureInfo.InvariantCulture);
                    }
                    dg.DataSource = dv;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
        private void cargainicial()

        {
            try
            {
                dg.DataSource = mDS;
                dg.DataMember = "Table";
                // dg.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
                dg.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            foreach (DataColumn dc in mDS.Tables[0].Columns)
            {
                cmbLookIn.Items.Add(dc.ColumnName);
            }
            DataGridTableStyle ts1 = new DataGridTableStyle();
            ts1.MappingName = "table";
            cmbLookIn.SelectedIndex = 0;
            cmbMatch.SelectedIndex = 0;
        }
    }

}
