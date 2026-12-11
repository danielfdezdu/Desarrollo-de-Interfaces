using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace bd06_Concesionario
{
    public partial class fInicial : Form      
    {       
        public fInicial()
        {
            InitializeComponent();
        }

        clsBD oBaseDatos = new clsBD("..\\..\\..\\concesionario.mdb");
        clsCoche oCoche = new clsCoche();
        DataSet dsCoches;
        DataSet dsMarcas;
        DataSet dsModelos;

        private void fInicial_Load(object sender, EventArgs e)
        {
            oBaseDatos.abrirBD();
            dsMarcas = oCoche.leerMarcas(oBaseDatos);
            cbxCoches.Items.Clear();
            for(int i = 0; i < dsMarcas.Tables[0].Rows.Count; i++)
            {
                cbxMarcas.Items.Add(dsMarcas.Tables[0].Rows[i][1]);
            }
        }

        private void cbxMarcas_SelectedIndexChanged(object sender, EventArgs e)
        {
            oCoche.IdMarca = Convert.ToInt32(dsMarcas.Tables[0].Rows[cbxMarcas.SelectedIndex][0]);

            dsModelos = oCoche.leerModelos(oBaseDatos);
            cbxModelos.Items.Clear();
            cbxModelos.Text = "";

            for (int i = 0; i < dsModelos.Tables[0].Rows.Count; i++)
            {
                cbxModelos.Items.Add(dsModelos.Tables[0].Rows[i][1]);
            }
            
        }

        private void cbxModelos_SelectedIndexChanged(object sender, EventArgs e)
        {
            oCoche.IdModelo = dsModelos.Tables[0].Rows[cbxModelos.SelectedIndex][0].ToString();

            dsCoches = oCoche.leerCoches(oBaseDatos);
            cbxCoches.Items.Clear();
            cbxCoches.Text = "";

            for(int i = 0; i < dsCoches.Tables[0].Rows.Count; i++)
            {
                cbxCoches.Items.Add(string.Format("{0, -2}-{1, 4}cv-{2, -10}-{3, 3}puertas ",
                                            dsCoches.Tables[0].Rows[i][2],
                                            dsCoches.Tables[0].Rows[i][3],
                                            dsCoches.Tables[0].Rows[i][4],
                                            dsCoches.Tables[0].Rows[i][5]));
            }
        }

    }  
}
