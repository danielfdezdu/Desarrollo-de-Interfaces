using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace buscaTesoro
{
    public partial class fInicial : Form
    {
        public fInicial()
        {
            InitializeComponent();
        }
        int nTesoros = 8;
        string[,] aTesoro = new string[8, 8];
        Random r = new Random();

        // valores para inicio y fin de lindes

        int fInicio = 0, fFin = 0, cInicio = 0, cFin = 0;
        int intentos = 0;


        private void fInicial_Load(object sender, EventArgs e)
        {         
            //----------- rellenar con espacio as posicións do array --------------------------------------//

            for (int i = 0; i < aTesoro.GetLength(0); i++)
                for (int j = 0; j < aTesoro.GetLength(1); j++)
                    aTesoro[i, j] = "";

            //----------- colocar  asteriscos no array aTesoro de xeito aleatorio ------------------------//

            int rFila=0, rColu = 0;

            for (int i = 0; i < nTesoros; )
            {
                rFila = r.Next(0, 8);
                rColu = r.Next(0, 8);
                fijarInicioFindeLindes(rFila, rColu);

                if (revisionLindes())
                {
                    aTesoro[rFila, rColu] = "*";
                    i++;
                }
            }

            //----------- ver as posicións do array nos botóns do panel  ---------------------------------//

            foreach (Control cC in pnlBotones.Controls)
            {
                cC.Text = aTesoro[Convert.ToInt32(cC.Name.Substring(2,1)), Convert.ToInt32(cC.Name.Substring(3, 1))];
            }
            pnlBotones.Enabled = false;
        }

        private void pulsandoBoton(object sender, EventArgs e)
        {
            if (aTesoro[Convert.ToInt32(((Button)sender).Name.Substring(2, 1)), Convert.ToInt32(((Button)sender).Name.Substring(3, 1))] == "*")
            {
                ((Button)sender).Text = aTesoro[Convert.ToInt32(((Button)sender).Name.Substring(2, 1)), Convert.ToInt32(((Button)sender).Name.Substring(3, 1))];

                fijarInicioFindeLindes(Convert.ToInt32(((Button)sender).Name.Substring(2, 1)), Convert.ToInt32(((Button)sender).Name.Substring(3, 1)));

                for (int f = fInicio; f <= fFin; f++)
                {
                    for (int c = cInicio; c <= cFin; c++)
                    {
                        foreach (Control cC in pnlBotones.Controls)
                        {
                            if (Convert.ToInt32(cC.Name.Substring(2, 1)) == f && Convert.ToInt32(cC.Name.Substring(3, 1)) == c)
                            {
                                cC.BackColor = Color.White;
                            }
                        }

                    }
                }

                nTesoros--;
                if (nTesoros == 0)
                {
                    lblMensaxe.Text = "fin do xogo";
                    pnlBotones.Enabled = false;
                }
            }
            else
            {
                ((Button)sender).BackColor = Color.White;
            }
            intentos++;
            lblIntentos.Text = intentos.ToString();

        }

        private void fijarInicioFindeLindes(int f, int c)
        {
            if (f > 0 && f < 7)
            {
                fInicio = f - 1;
                fFin = f + 1;
            }
            else if (f == 0)
            {
                fInicio = f;
                fFin = f + 1;
            }
            else
            {
                fInicio = f - 1;
                fFin = f;
            }


            if (c > 0 && c < 7)
            {
                cInicio = c - 1;
                cFin = c + 1;
            }
            else if (c == 0)
            {
                cInicio = c;
                cFin = c + 1;
            }
            else
            {
                cInicio = c - 1;
                cFin = c;
            }

        }

        private bool revisionLindes()
        {
            bool vacio = true;

            for (int f = fInicio; f <= fFin; f++)
            {
                for (int c = cInicio; c <= cFin; c++)
                {
                    if (aTesoro[f, c] != "")
                    {
                        vacio=false;
                        break;
                    }
                }
                if (vacio == false) break;
            }
            
            return vacio;
        }

        private void btIniciarXogo_Click(object sender, EventArgs e)
        {
            foreach (Control cC in pnlBotones.Controls)
            {
                cC.Text = "";
            }
            btIniciarXogo.Enabled = false;
            pnlBotones.Enabled = true;
        }

       
    }
    
}
