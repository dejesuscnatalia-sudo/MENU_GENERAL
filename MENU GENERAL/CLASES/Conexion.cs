using MENU_GENERAL.ESCOLAR;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace MENU_GENERAL.CLASES
{
    internal class Conexion
    {
        private string mFieldValue;
        internal string FielValue
        {
            get {  return mFieldValue; }
        }
        private string mDisplayValue;
        internal string DisplayValue
        {
            get { return mDisplayValue; }
        }
        private string sentencia1;

        public Conexion() { }

        public Conexion(string sentencia)
        {
            sentencia1 = sentencia;
        }

        internal bool Execute(string SQL, int ColumnNumberToRetrive)
        {
            DataSet ds =new DataSet();
            SqlDataAdapter da = new SqlDataAdapter(SQL, CLASES.Global.miconexion);
                da.Fill(ds, "Table");
            ESCOLAR.SearchForm frmsearchForm = new ESCOLAR.SearchForm();
            frmsearchForm.mColNumber = ColumnNumberToRetrive;
            frmsearchForm.mDS = ds;
            ds = null;
            frmsearchForm.ShowDialog();
            if (frmsearchForm.DialogResult == System.Windows.Forms.DialogResult.OK)
            {
                mFieldValue = frmsearchForm.ReturnValue;
                mDisplayValue = frmsearchForm.ReturnName;
                return true;
            }
            else
            {
                mFieldValue = null;
                mDisplayValue = null;
                return false;
            }
        }

        internal DataSet ExecuteC(string SQL)
        {
            DataSet ds = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter(SQL, CLASES.Global.miconexion);
            da.Fill(ds, "Table");
            return ds;
        }
        internal DataSet ExecuteT(string SQL)
        {
            DataSet ds = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter(SQL, CLASES.Global.miconexion);
            da.Fill(ds, "Table");
            return ds;
        }
        
        // INSERT, UPDATE, DELETE
        public string EJECUTAR()
        {
            using (SqlConnection cn = new SqlConnection(Global.miconexion))
            using (SqlCommand cmd = new SqlCommand(sentencia1, cn))
            {
                cn.Open();
                cmd.ExecuteNonQuery();
            }
            return "Operación exitosa";
        }

        public int EJECUTAR_ESCALAR_INT()
        {
            using (SqlConnection cn = new SqlConnection(Global.miconexion))
            using (SqlCommand cmd = new SqlCommand(sentencia1, cn))
            {
                cn.Open();
                object resultado = cmd.ExecuteScalar();
                if (resultado == null || resultado == DBNull.Value)
                    throw new InvalidOperationException("La operación no devolvió el ID generado.");

                return Convert.ToInt32(resultado);
            }
        }

        // SELECT: devuelve un DataSet con la tabla llamada "Tabla"
        public DataSet CONSULTAR()
        {
            DataSet datos = new DataSet();
            using (SqlConnection cn = new SqlConnection(Global.miconexion))
            using (SqlDataAdapter da = new SqlDataAdapter(sentencia1, cn))
            {
                da.Fill(datos, "Tabla");
            }
            return datos;
        }


        public static string Esc(string s)
        {
            return (s ?? "").Replace("'", "''");
        }

        // Llena un combo con la sentencia del constructor
        // valor = columna llave, texto = columna que se ve
        public void LlenarCombo(ComboBox cmb, string valor, string texto)
        {
            DataSet ds = CONSULTAR();
            cmb.DataSource = null;
            cmb.Items.Clear();
            cmb.DisplayMember = texto;
            cmb.ValueMember = valor;
            cmb.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb.DataSource = ds.Tables["Tabla"];
            cmb.SelectedIndex = -1;
        }
    }
}
