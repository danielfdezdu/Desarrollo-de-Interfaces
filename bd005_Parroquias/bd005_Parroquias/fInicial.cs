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
            oParroquia.buscarTexto
        }
    }
}
