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
        bool engadir;
     // MySqlConnection
     // SqlConnection
     // Sysyem.Data.OleDb.OleDbConnection nomeConexión (Si la librería no está importada)
        string stringConexion = "Provider = Microsoft.Jet.OLEDB.4.0;Data Source= D:\\Daniel_Fernandez\\Desarrollo-de-Interfaces\\bd001_Manter01\\Negocio.mdb";
        static string nomerutaBD = "D:\\Daniel_Fernandez\\Desarrollo-de-Interfaces\\bd001_Manter02\\Negocio.mdb";

        clsBD oBaseDatos = new clsBD(nomerutaBD);
        clsCliente oCliente = new clsCliente();

        private void Form1_Load(object sender, EventArgs e)
        {
            oBaseDatos.abrirBD();
            estadoBotones("inicio");
        }

        private void btInsertar_Click(object sender, EventArgs e)
        {
            estadoBotones("insertando");
            txbApellido1.Focus();
        }

        private void btSalir_Click(object sender, EventArgs e)
        {
            oBaseDatos.cerrarBD();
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

        private void btModificar_Click(object sender, EventArgs e)
        {
            estadoBotones("insertando");
            txbApellido1.Focus();
            engadir = false;
            
        }

        private void valorarPropiedades()
        {
            oCliente.Apelido1 = txbApellido1.Text;
            oCliente.Apelido2 = txbApellido2.Text;
            oCliente.Nome = txbNombre.Text;
            oCliente.Id = Convert.ToInt32(txbID.Text);
        }

        private void estadoBotones(string estado)
        {
            switch(estado)
            {
                case "inicio":
                    {
                        btBuscar.Enabled = true;
                        btModificar.Enabled = false;
                        btBorrar.Enabled = false;
                        btInsertar.Enabled = true;
                        btCancelar.Enabled = false;
                        btSalir.Enabled = false;
                        btActualizar.Enabled = false;

                        gbxCliente.Enabled = false;
                        cbxBuscarCliente.Enabled = false;

                        break;
                    }
                case "buscar":
                    {
                        btBuscar.Enabled = false;
                        btInsertar.Enabled = true;
                        btModificar.Enabled = false;
                        btBorrar.Enabled = false;
                        btCancelar.Enabled = false;
                        btSalir.Enabled = true;
                        btActualizar.Enabled = false;

                        gbxCliente.Enabled = false;
                        cbxBuscarCliente.Enabled = true;

                        break;
                    }
                case "seleccionado":
                    {
                        btBuscar.Enabled = true;
                        btInsertar.Enabled = true;
                        btModificar.Enabled = true;
                        btBorrar.Enabled = true;
                        btCancelar.Enabled = false;
                        btSalir.Enabled = true;
                        btActualizar.Enabled = false;

                        gbxCliente.Enabled = false;
                        cbxBuscarCliente.Enabled = true;

                        break;
                    }
                case "insertando":
                    {
                        btBuscar.Enabled = false;
                        btInsertar.Enabled = false;
                        btModificar.Enabled = false;
                        btBorrar.Enabled = false;
                        btCancelar.Enabled = false;
                        btSalir.Enabled = true;
                        btActualizar.Enabled = true;

                        gbxCliente.Enabled = true;
                        cbxBuscarCliente.Enabled = false;

                        break;
                    }
            }
        }

        private void btBuscar_Click(object sender, EventArgs e)
        {
            estadoBotones("buscar");

            dsClientes = oCliente.leerTodosLosClientes(oBaseDatos);

                cbxBuscarCliente.Items.Clear();
            for (int i = 0; i < dsClientes.Tables[0].Rows.Count; i++)
            {
                cbxBuscarCliente.Items.Add(dsClientes.Tables[0].Rows[i][1] + "\t" +
                    dsClientes.Tables[0].Rows[i][2] + "\t" +
                    dsClientes.Tables[0].Rows[i][3]);
            }
        }

        private void cbxBuscarCliente_SelectedIndexChanged(object sender, EventArgs e)
        {
            estadoBotones("seleccionado");

            txbApellido1.Text = dsClientes.Tables[0].Rows[cbxBuscarCliente.SelectedIndex][1].ToString();
            txbApellido2.Text = dsClientes.Tables[0].Rows[cbxBuscarCliente.SelectedIndex][2].ToString();
            txbNombre.Text = dsClientes.Tables[0].Rows[cbxBuscarCliente.SelectedIndex][3].ToString();
            txbID.Text = dsClientes.Tables[0].Rows[cbxBuscarCliente.SelectedIndex][4].ToString();
        }

        private void btActualizar_Click(object sender, EventArgs e)
        {
            DialogResult Resposta;
            Resposta = MessageBox.Show("Gardarase o rexistro na B.D, está vostede seguro?", "insertando rexistros", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (Resposta == DialogResult.Yes)
            {
                valorarPropiedades();

                if(engadir)
                {
                    oCliente.engadirCliente(oBaseDatos);
                    MessageBox.Show("rexistro engadido");
                }
                else {
                    MessageBox.Show("rexistro modificado");
                }
            }
            else
            {
                MessageBox.Show("operación cancelada");
            }
        }

        private void btCancelar_Click(object sender, EventArgs e)
        {
            estadoBotones("inicio");
            borrarFormulario();
        }
        
        private void borrarFormulario()
        {
            txbApellido1.Text = "";
            txbApellido2.Text = "";
            txbID.Text = "";
            txbNombre.Text = "";
            cbxBuscarCliente.Text = "";
        }
    }
}
