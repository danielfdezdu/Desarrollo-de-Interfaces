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
    public partial class fInicial : Form
    {
        public fInicial()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point(100, 100);
        }

        char[,] aMarcas;
        string[] aParesSolucion;
        int tamanho=0;
        Random r = new Random();
        public int totalIntentos = 0;
        public string pares;

        private void fInicial_Load(object sender, EventArgs e)
        {

            int[] paresValidos = {4, 6, 8, 10};

            tamanho = paresValidos[r.Next(paresValidos.Length)];

            aMarcas = new char[tamanho, tamanho];

            int tamanhoPares = (tamanho / 2) + 1;
            aParesSolucion = new string[tamanhoPares];

            lblTamanho.Text = tamanho.ToString();

        }

        private void btIrFLabels_Click(object sender, EventArgs e)
        {

            btIrFLabels.Enabled = false;

            fLabels form2 = new fLabels(this, tamanho);
            form2.ShowDialog();

            btIrFLabels.Enabled = true;
            pnlResultadoFinal.Show();
            lblTotalIntentos.Text = totalIntentos.ToString();
            lbxResultado.Text = pares;
        }

    }
}
