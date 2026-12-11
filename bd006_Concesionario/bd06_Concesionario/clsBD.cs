using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace bd06_Concesionario
{
    class clsBD
    {
        OleDbConnection oConexion;
        public clsBD(string nomerutaBD)
        {
            String cadenaCompletaConexion = "Provider = Microsoft.Jet.OLEDB.4.0; Data Source = " + nomerutaBD;
            oConexion = new OleDbConnection(cadenaCompletaConexion);
        }

        public void abrirBD()
        {
            try
            {
                if (oConexion.State != ConnectionState.Open)
                {
                    oConexion.Open();
                    MessageBox.Show("bd abierta");
                }
            }
            catch (OleDbException errorBD)
            {
                MessageBox.Show(errorBD.Message, "error abrindo bd", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw;
            }
        }

        public void cerrarBD()
        {
            try
            {
                if (oConexion.State != ConnectionState.Closed)
                {
                    oConexion.Close();
                    MessageBox.Show("bd pechada");
                }
            }
            catch (OleDbException errorBD)
            {
                MessageBox.Show(errorBD.Message, "error pechando bd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        public void operacionesNonSelect(string cadenaSQL, string tipoOperacion)
        {
            try
            {
                OleDbCommand comandoNonSelect;
                comandoNonSelect = new OleDbCommand(cadenaSQL, oConexion);
                comandoNonSelect.ExecuteNonQuery();
            }
            catch (OleDbException errorBD)
            {
                MessageBox.Show(errorBD.Message, "error en operacion non select bd" + tipoOperacion, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public DataSet operacionesSelect(string cadenaSQL)
        {
            DataSet ds = new DataSet();
            try
            {
                OleDbDataAdapter odaClientes = new OleDbDataAdapter(cadenaSQL, oConexion);
                odaClientes.Fill(ds);
            }
            catch (OleDbException errorDB)
            {
                MessageBox.Show(errorDB.Message, "error  en operacion select bd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return ds;
        }
    }
}
