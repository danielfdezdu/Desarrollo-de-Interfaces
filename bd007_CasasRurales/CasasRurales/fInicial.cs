using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CasasRurales
{
    public partial class fInicial : Form
    {
        clsBD oBaseDatos = new clsBD("..\\..\\..\\CasasRurales.mdb");
        clsCasa oCasa = new clsCasa();
        clsServicios oServicio = new clsServicios();


      
        public fInicial()
        {
            InitializeComponent();
        }

        private void fInicial_Load(object sender, EventArgs e)
        {
            oBaseDatos.abrirBD();
            dsCasasRurales = oCasa.leerCasas(oBaseDatos);

        }
    }
}
