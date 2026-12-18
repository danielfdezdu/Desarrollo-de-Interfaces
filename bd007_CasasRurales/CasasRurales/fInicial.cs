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
    public partial class fInicial : Form
    {
        clsBD oBaseDatos = new clsBD("..\\..\\..\\CasasRurales.mdb");
        clsCasa oCasa = new clsCasa();
        clsServicios oServicio = new clsServicios();

        DataSet dsCasasRurales;
        DataSet dsServicios;

        public fInicial()
        {
            InitializeComponent();
        }

        private void fInicial_Load(object sender, EventArgs e)
        {
            oBaseDatos.abrirBD();
            dsCasasRurales = oCasa.leerCasas(oBaseDatos);

            cbxCasasRurales.Items.Clear();
            for (int i = 0; i < dsCasasRurales.Tables[0].Rows.Count; i++)
            {
                cbxCasasRurales.Items.Add(dsCasasRurales.Tables[0].Rows[i][1]);
            }
        }

        private void cbxCasasRurales_SelectedIndexChanged(object sender, EventArgs e)
        {
            oCasa.valorarPropiedades(dsCasasRurales, cbxCasasRurales.SelectedIndex);

            lblTitular.Text = oCasa.Titular;
            lblLocalidade.Text = oCasa.Localidade;

            verPanelServicios();
            btModificar.Enabled = true;
        }

        private void verPanelServicios()
        {
            oServicio.IdCtr = oCasa.IdCtr;
            dsServicios = oServicio.leerServiciosCasa(oBaseDatos);
            oServicio.valorarPropiedades(dsServicios);

            string[] nomesImaxes = { "restaurante.gif", "cafeteria.gif" , "television.gif" , "parking.gif" ,
                                     "minusvalidos.gif", "aire.gif", "medico.gif" };

            gbxServizos.Controls.Clear();

            int x = 30;
            for (int i = 0; i < oServicio.Servicios.GetLength(0); i++)
            {
                if (oServicio.Servicios[i] == "S")
                {
                    PictureBox pbx = new PictureBox()
                    {
                        Size = new Size(40, 40),
                        Location = new Point(x, 30),
                        SizeMode = PictureBoxSizeMode.StretchImage,
                        Image = Image.FromFile("D:\\Daniel_Fernandez\\Desarrollo-de-Interfaces\\bd007_CasasRurales\\imaxes\\" + nomesImaxes[i])
                    };
                    gbxServizos.Controls.Add(pbx);
                    x += 50;
                }
            }
        }

        private void btModificar_Click(object sender, EventArgs e)
        {
            fServicios fs = new fServicios(oServicio, oBaseDatos);
            fs.ShowDialog();

            verPanelServicios();
        }
    }
}
