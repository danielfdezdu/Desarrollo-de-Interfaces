namespace EliminaLabels
{
    partial class fInicial
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTamanho = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btIrFLabels = new System.Windows.Forms.Button();
            this.lblTotalIntentos = new System.Windows.Forms.Label();
            this.lbxResultado = new System.Windows.Forms.ListBox();
            this.pnlResultadoFinal = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.pnlResultadoFinal.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTamanho
            // 
            this.lblTamanho.BackColor = System.Drawing.Color.SandyBrown;
            this.lblTamanho.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTamanho.ForeColor = System.Drawing.Color.White;
            this.lblTamanho.Location = new System.Drawing.Point(51, 179);
            this.lblTamanho.Name = "lblTamanho";
            this.lblTamanho.Size = new System.Drawing.Size(118, 32);
            this.lblTamanho.TabIndex = 0;
            this.lblTamanho.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.label1.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(51, 157);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(118, 22);
            this.label1.TabIndex = 1;
            this.label1.Text = "valor tamaño";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btIrFLabels
            // 
            this.btIrFLabels.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btIrFLabels.Location = new System.Drawing.Point(46, 270);
            this.btIrFLabels.Name = "btIrFLabels";
            this.btIrFLabels.Size = new System.Drawing.Size(128, 27);
            this.btIrFLabels.TabIndex = 2;
            this.btIrFLabels.Text = "Ir a fLabels";
            this.btIrFLabels.UseVisualStyleBackColor = true;
            this.btIrFLabels.Click += new System.EventHandler(this.btIrFLabels_Click);
            // 
            // lblTotalIntentos
            // 
            this.lblTotalIntentos.BackColor = System.Drawing.Color.SandyBrown;
            this.lblTotalIntentos.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalIntentos.ForeColor = System.Drawing.Color.White;
            this.lblTotalIntentos.Location = new System.Drawing.Point(9, 45);
            this.lblTotalIntentos.Name = "lblTotalIntentos";
            this.lblTotalIntentos.Size = new System.Drawing.Size(179, 32);
            this.lblTotalIntentos.TabIndex = 3;
            this.lblTotalIntentos.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbxResultado
            // 
            this.lbxResultado.Font = new System.Drawing.Font("Courier New", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbxResultado.FormattingEnabled = true;
            this.lbxResultado.ItemHeight = 17;
            this.lbxResultado.Location = new System.Drawing.Point(41, 109);
            this.lbxResultado.Name = "lbxResultado";
            this.lbxResultado.Size = new System.Drawing.Size(124, 429);
            this.lbxResultado.TabIndex = 5;
            // 
            // pnlResultadoFinal
            // 
            this.pnlResultadoFinal.Controls.Add(this.label2);
            this.pnlResultadoFinal.Controls.Add(this.label3);
            this.pnlResultadoFinal.Controls.Add(this.lblTotalIntentos);
            this.pnlResultadoFinal.Controls.Add(this.lbxResultado);
            this.pnlResultadoFinal.Location = new System.Drawing.Point(214, 12);
            this.pnlResultadoFinal.Name = "pnlResultadoFinal";
            this.pnlResultadoFinal.Size = new System.Drawing.Size(200, 548);
            this.pnlResultadoFinal.TabIndex = 7;
            this.pnlResultadoFinal.Visible = false;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.label2.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(41, 87);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(124, 22);
            this.label2.TabIndex = 6;
            this.label2.Text = "lista de pares";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.label3.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(9, 23);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(179, 22);
            this.label3.TabIndex = 5;
            this.label3.Text = "total intentos";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // fInicial
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(434, 575);
            this.Controls.Add(this.pnlResultadoFinal);
            this.Controls.Add(this.btIrFLabels);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblTamanho);
            this.Name = "fInicial";
            this.Text = "Inicial";
            this.Load += new System.EventHandler(this.fInicial_Load);
            this.pnlResultadoFinal.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblTamanho;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btIrFLabels;
        private System.Windows.Forms.Label lblTotalIntentos;
        private System.Windows.Forms.ListBox lbxResultado;
        private System.Windows.Forms.Panel pnlResultadoFinal;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
    }
}

