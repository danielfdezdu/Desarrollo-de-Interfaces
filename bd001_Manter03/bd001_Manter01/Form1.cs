using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.OleDb;
using System.Windows.Forms;


namespace bd001_Manter01
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        OleDbConnection nomeConexion;
        DataSet dsClientes;
     // MySqlConnection
     // SqlConnection
     // Sysyem.Data.OleDb.OleDbConnection nomeConexión (Si la librería no está importada)
        string stringConexion = "Provider = Microsoft.Jet.OLEDB.4.0;Data Source= D:\\Daniel_Fernandez\\Desarrollo-de-Interfaces\\bd001_Manter01\\Negocio.mdb";
        static string nomerutaBD = "D:\\Daniel_Fernandez\\Desarrollo-de-Interfaces\\bd001_Manter02\\Negocio.mdb";

        clsBD oBaseDatos = new clsBD(nomerutaBD);
        clsCliente oCliente = new clsCliente();

        private void Form1_Load(object sender, EventArgs e)
        {
            nomeConexion = new OleDbConnection(stringConexion);
            nomeConexion.Open();
        }

        private void btInsertar_Click(object sender, EventArgs e)
        {
            DialogResult Resposta;
            Resposta = MessageBox.Show("Gardarase o rexistro na B.D, está vostede seguro?", "insertando rexistros", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            
            if (Resposta == DialogResult.Yes)
            {
                oCliente.engadirCliente(oBaseDatos);
                MessageBox.Show("rexistro engadido");
            }
            else
            {
                MessageBox.Show("operación cancelada");
            }
        }

        private void btSalir_Click(object sender, EventArgs e)
        {
            nomeConexion.Close();
            this.Close();
        }

        private void btActualizar_Click(object sender, EventArgs e)
        {
            dsClientes = oCliente.leerTodosLosClientes(oBaseDatos);

            lbxListado.Items.Clear();
            for (int i = 0; i < dsClientes.Tables[0].Rows.Count; i++)
            {
                lbxListado.Items.Add(dsClientes.Tables[0].Rows[i][1] + "\t" +
                                     dsClientes.Tables[0].Rows[i][2] + "\t" +
                                     dsClientes.Tables[0].Rows[i][3]);
            }
        }

        private void btEliminar_Click(object sender, EventArgs e)
        {
            DialogResult resposta;
            resposta = MessageBox.Show("este proceso borrará un rexistro da B.D. \ndesexa continuar?", "eliminar rexistro", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resposta == DialogResult.Yes)
            {
                resposta = MessageBox.Show("eliminarase o rexistro da B.D. \nestá vostede seguro?", "eliminar rexistro", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (resposta == DialogResult.Yes)
                {
                    valorarPropiedades();
                    oCliente.borrarCliente(oBaseDatos);
                    MessageBox.Show("rexistro borrado");
                } else
                {
                    MessageBox.Show("operación cancelada");
                }
            }
            else
            {
                MessageBox.Show("operación cancelada");
            }
        }

        private void lbxListado_SelectedIndexChanged(object sender, EventArgs e)
        {
            txbApellido1.Text = dsClientes.Tables[0].Rows[lbxListado.SelectedIndex][1].ToString();
            txbApellido2.Text = dsClientes.Tables[0].Rows[lbxListado.SelectedIndex][2].ToString();
            txbNombre.Text = dsClientes.Tables[0].Rows[lbxListado.SelectedIndex][3].ToString();
            txbID.Text = dsClientes.Tables[0].Rows[lbxListado.SelectedIndex][4].ToString();
        }

        private void btModificar_Click(object sender, EventArgs e)
        {
            DialogResult resposta;
            resposta = MessageBox.Show("modificarase o rexistro da B.D. \ndesexa continuar?", "modificando rexistro", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resposta == DialogResult.Yes)
            {
                valorarPropiedades();
                oCliente.modificarCliente(oBaseDatos);
                MessageBox.Show("rexistro modificado");
            }
            else
            {
                MessageBox.Show("operación cancelada");
            }
        }

        private void valorarPropiedades()
        {
            oCliente.Apelido1 = txbApellido1.Text;
            oCliente.Apelido2 = txbApellido2.Text;
            oCliente.Nome = txbNombre.Text;
            oCliente.Id = Convert.ToInt32(txbID.Text);
        }
    }
}
