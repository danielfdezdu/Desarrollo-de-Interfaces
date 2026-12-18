using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace bd007_CasasRurales
{
    partial class fServicios : Form
    {
        clsBD oBaseDatos;
        clsServicios oServicio;

        CheckBox[] aCheckBox;

            public fServicios(clsServicios oS, clsBD oBD)
        {
            InitializeComponent();
            this.oBaseDatos = oBD;
            this.oServicio = oS;

            aCheckBox = new CheckBox[] { chb_01, chb_02, chb_03, chb_04, chb_05, chb_06, chb_07 };
        }



        private void btAceptarModificar_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < oServicio.Servicios.GetLength(0); i++)
            {
                if (aCheckBox[i].Checked)
                {
                    oServicio.Servicios[i] = "S";
                }
                else
                {
                    oServicio.Servicios[i] = "N";
                }
            }
            oServicio.modificarServicios(oBaseDatos);
            this.Close();
        }

        private void btCancelarModificar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void fServicios_Load(object sender, EventArgs e)
        {
            for (int i = 0; i < oServicio.Servicios.GetLength(0); i++)
            {
                if (oServicio.Servicios[i] == "S")
                {
                    aCheckBox[i].Checked = true;
                } else
                {
                    aCheckBox[i].Checked = false;
                }
            }
        }
    }

}

