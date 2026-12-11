namespace bd06_Concesionario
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
            this.Label3 = new System.Windows.Forms.Label();
            this.Label2 = new System.Windows.Forms.Label();
            this.Label1 = new System.Windows.Forms.Label();
            this.cbxCoches = new System.Windows.Forms.ComboBox();
            this.cbxModelos = new System.Windows.Forms.ComboBox();
            this.cbxMarcas = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // Label3
            // 
            this.Label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label3.ForeColor = System.Drawing.Color.White;
            this.Label3.Location = new System.Drawing.Point(345, 23);
            this.Label3.Name = "Label3";
            this.Label3.Size = new System.Drawing.Size(254, 19);
            this.Label3.TabIndex = 23;
            this.Label3.Text = "Coches";
            // 
            // Label2
            // 
            this.Label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label2.ForeColor = System.Drawing.Color.White;
            this.Label2.Location = new System.Drawing.Point(174, 23);
            this.Label2.Name = "Label2";
            this.Label2.Size = new System.Drawing.Size(152, 19);
            this.Label2.TabIndex = 22;
            this.Label2.Text = "Modelos";
            // 
            // Label1
            // 
            this.Label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label1.ForeColor = System.Drawing.Color.White;
            this.Label1.Location = new System.Drawing.Point(12, 23);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(145, 19);
            this.Label1.TabIndex = 21;
            this.Label1.Text = "Marcas";
            // 
            // cbxCoches
            // 
            this.cbxCoches.Font = new System.Drawing.Font("Courier New", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxCoches.FormattingEnabled = true;
            this.cbxCoches.Location = new System.Drawing.Point(345, 42);
            this.cbxCoches.Name = "cbxCoches";
            this.cbxCoches.Size = new System.Drawing.Size(254, 22);
            this.cbxCoches.TabIndex = 20;
            // 
            // cbxModelos
            // 
            this.cbxModelos.Font = new System.Drawing.Font("Courier New", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxModelos.FormattingEnabled = true;
            this.cbxModelos.Location = new System.Drawing.Point(174, 42);
            this.cbxModelos.Name = "cbxModelos";
            this.cbxModelos.Size = new System.Drawing.Size(152, 22);
            this.cbxModelos.TabIndex = 19;
            this.cbxModelos.SelectedIndexChanged += new System.EventHandler(this.cbxModelos_SelectedIndexChanged);
            // 
            // cbxMarcas
            // 
            this.cbxMarcas.Font = new System.Drawing.Font("Courier New", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxMarcas.FormattingEnabled = true;
            this.cbxMarcas.Location = new System.Drawing.Point(12, 42);
            this.cbxMarcas.Name = "cbxMarcas";
            this.cbxMarcas.Size = new System.Drawing.Size(145, 22);
            this.cbxMarcas.TabIndex = 18;
            this.cbxMarcas.SelectedIndexChanged += new System.EventHandler(this.cbxMarcas_SelectedIndexChanged);
            // 
            // fInicial
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(626, 109);
            this.Controls.Add(this.Label3);
            this.Controls.Add(this.Label2);
            this.Controls.Add(this.Label1);
            this.Controls.Add(this.cbxCoches);
            this.Controls.Add(this.cbxModelos);
            this.Controls.Add(this.cbxMarcas);
            this.Name = "fInicial";
            this.Text = "Concesionario Multimarca";
            this.Load += new System.EventHandler(this.fInicial_Load);
            this.ResumeLayout(false);

        }

        #endregion

        internal System.Windows.Forms.Label Label3;
        internal System.Windows.Forms.Label Label2;
        internal System.Windows.Forms.Label Label1;
        internal System.Windows.Forms.ComboBox cbxCoches;
        internal System.Windows.Forms.ComboBox cbxModelos;
        internal System.Windows.Forms.ComboBox cbxMarcas;
    }
}

