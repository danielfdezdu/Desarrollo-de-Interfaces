using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EliminaLabels
{
    public partial class fLabels : Form
    {

        private fInicial formPadre;
        private int tamanho;
        private int intentos;
        private int borrados;
        private Timer temporizador;

        public fLabels(fInicial padre, int tamanho)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point(550, 100);
            formPadre = padre;
            this.tamanho = tamanho;          
        }

        Random r = new Random();

        private void fLabels_Load(object sender, EventArgs e)
        {
            btCerrar.Enabled = false;
            int xInicio = 2;
            int yInicio = 2;
            int salto = 38;

            for (int fila = 0; fila < tamanho; fila++)
            {
                for (int col = 0; col < tamanho; col++)
                {
                    int x = xInicio + (col * salto);
                    int y = yInicio + (fila * salto);

                    Label lbl = new Label();
                    lbl.Location = new Point(x, y);
                    lbl.Name = "lbl" + fila + col;
                    lbl.BackColor = Color.Gray;
                    lbl.Size = new Size(35, 35);

                    pnlArrayEtiquetas.Controls.Add(lbl);
                }
            }

            temporizador = new Timer();

        }

        private void btCerrar_Click(object sender, EventArgs e)
        {
            this.Close();

            formPadre.totalIntentos = intentos;
            formPadre.pares = lbxPares.ToString();

        }

        private void btEliminar_Click(object sender, EventArgs e)
        {

            btEliminar.Enabled = false;
            btCerrar.Enabled = true;
            temporizador.Start();

        }

        private void Temporizador_Tick(object sender, EventArgs e)
        {

            int indiceMaior = tamanho - 1;

            int fila1 = r.Next(0, tamanho);
            int col1 = r.Next(0, tamanho);
            int xInicio = 2;
            int yInicio = 2;
            int salto = 38;

            string nombreLbl1 = "lbl" + fila1 + col1;
            int valorLbl1 = fila1 + col1;

            for (int fila = 0; fila < tamanho; fila++)
            {
                for (int col = 0; col < tamanho; col++)
                {
                    int x = xInicio + (col * salto);
                    int y = yInicio + (fila * salto);

                    Label lbl = new Label();
                    lbl.Location = new Point(x, y);
                    lbl.Name = "lbl" + fila + col;
                    lbl.Size = new Size(35, 35);
                    lbl.BackColor = Color.Gray;
                    int valorLbl = fila + col;

                    if (valorLbl1 + valorLbl == 10)
                    {
                        lbl.BackColor = Color.White;
                    } else
                    {
                        lbl.BackColor = Color.Gray;
                    }
                }
            }

        }
    }
}
