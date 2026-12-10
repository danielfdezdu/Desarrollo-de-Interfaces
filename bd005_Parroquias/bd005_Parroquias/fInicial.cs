using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace bd005_Parroquias
{
    public partial class fInicial : Form
    {
        public fInicial()
        {
            InitializeComponent();
        }

        clsBD oBaseDatos = new clsBD("..\\..\\..\\parroquias.mdb");
        clsParroquia oParroquia = new clsParroquia();
        DataSet dsCoincidencias;

        private void fInicial_Load(object sender, EventArgs e)
        {
            oBaseDatos.abrirBD();
        }

        private void txbBuscar_TextChanged(object sender, EventArgs e)
        {
            oParroquia.Texto = txbBuscar.Text;
            dsCoincidencias = oParroquia.buscarTexto(oBaseDatos);

            lbxResultado.Items.Clear();
            lblContador.Text = dsCoincidencias.Tables[0].Rows.Count.ToString();
            for (int i = 0; i < dsCoincidencias.Tables[0].Rows.Count; i++)
            {
                lbxResultado.Items.Add(string.Format("{0, -25}{1, -25}{2}",
                                                        dsCoincidencias.Tables[0].Rows[i][0],
                                                        dsCoincidencias.Tables[0].Rows[i][1],
                                                        dsCoincidencias.Tables[0].Rows[i][2]));
            }
        }
    }
}
