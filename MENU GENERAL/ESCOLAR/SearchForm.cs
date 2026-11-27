using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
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
        

        private void btn_Cancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_search_Click(object sender, EventArgs e)
        {
            try
            {
                if ((mDS.Tables[0].Columns[cmbLookIn.SelectedIndex].DataType.ToString())
                    == "System.String")
                {
                    DataView dv = new DataView(mDS.Tables[0]);
                        switch(cmbMatch.SelectedIndex)
                        {
                        case 0:
                            dv.RowFilter = cmbLookIn.Text + "LIKE '%" + txtFindWhat.Text + "%'";
                            break;
                        case 1:
                            dv.RowFilter = cmbLookIn.Text + "='" + txtFindWhat.Text + "'";
                            break;
                        case 2:
                            dv.RowFilter=cmbLookIn.Text + "LIKE '%" +txtFindWhat.Text + "%'";
                            break;

                        }
                    dg.DataSource=dv;
                }
                else if ((mDS.Tables[0].Columns[cmbLookIn.SelectedIndex].DataType.ToString())
                    == "System.DateTime")
                {
                    DataView dv=new DataView(mDS.Tables[0]);
                    dv.RowFilter = cmbLookIn.Text + "=#" + txtFindWhat.Text+ "#";
                    dg.DataSource = dv;
                } else
                { 
                    DataView dv =new DataView(mDS.Tables[0]);
                    dv.RowFilter = cmbLookIn.Text + "=" + txtFindWhat.Text;
                    dg.DataSource = dv;
                }
            }
            catch (Exception ex) 
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void SearchForm_Load(object sender, EventArgs e)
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
            DataGridTableStyle ts1=new DataGridTableStyle();
            ts1.MappingName = "table";
            cmbLookIn.SelectedIndex = 0;
            cmbMatch.SelectedIndex=0;
        }
    }
}
