namespace bd007_CasasRurales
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fInicial));
            this.lblLocalidade = new System.Windows.Forms.Label();
            this.lblTitular = new System.Windows.Forms.Label();
            this.btModificar = new System.Windows.Forms.Button();
            this.gbxServizos = new System.Windows.Forms.GroupBox();
            this.cbxCasasRurales = new System.Windows.Forms.ComboBox();
            this.Label3 = new System.Windows.Forms.Label();
            this.PictureBox1 = new System.Windows.Forms.PictureBox();
            this.Label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.PictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblLocalidade
            // 
            this.lblLocalidade.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLocalidade.Location = new System.Drawing.Point(263, 188);
            this.lblLocalidade.Name = "lblLocalidade";
            this.lblLocalidade.Size = new System.Drawing.Size(469, 24);
            this.lblLocalidade.TabIndex = 33;
            this.lblLocalidade.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTitular
            // 
            this.lblTitular.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitular.Location = new System.Drawing.Point(263, 164);
            this.lblTitular.Name = "lblTitular";
            this.lblTitular.Size = new System.Drawing.Size(469, 24);
            this.lblTitular.TabIndex = 32;
            this.lblTitular.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btModificar
            // 
            this.btModificar.Enabled = false;
            this.btModificar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btModificar.Location = new System.Drawing.Point(524, 284);
            this.btModificar.Name = "btModificar";
            this.btModificar.Size = new System.Drawing.Size(160, 32);
            this.btModificar.TabIndex = 31;
            this.btModificar.Text = "Modificar Oferta";
            this.btModificar.Click += new System.EventHandler(this.btModificar_Click);
            // 
            // gbxServizos
            // 
            this.gbxServizos.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbxServizos.Location = new System.Drawing.Point(4, 244);
            this.gbxServizos.Name = "gbxServizos";
            this.gbxServizos.Size = new System.Drawing.Size(480, 104);
            this.gbxServizos.TabIndex = 30;
            this.gbxServizos.TabStop = false;
            this.gbxServizos.Text = "Servizos Ofertados";
            // 
            // cbxCasasRurales
            // 
            this.cbxCasasRurales.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxCasasRurales.Location = new System.Drawing.Point(263, 113);
            this.cbxCasasRurales.Name = "cbxCasasRurales";
            this.cbxCasasRurales.Size = new System.Drawing.Size(484, 32);
            this.cbxCasasRurales.TabIndex = 29;
            this.cbxCasasRurales.SelectedIndexChanged += new System.EventHandler(this.cbxCasasRurales_SelectedIndexChanged);
            // 
            // Label3
            // 
            this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label3.Location = new System.Drawing.Point(9, 120);
            this.Label3.Name = "Label3";
            this.Label3.Size = new System.Drawing.Size(248, 24);
            this.Label3.TabIndex = 28;
            this.Label3.Text = "Seleccione Casa Turismo Rural";
            // 
            // PictureBox1
            // 
            this.PictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.PictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("PictureBox1.Image")));
            this.PictureBox1.Location = new System.Drawing.Point(12, 12);
            this.PictureBox1.Name = "PictureBox1";
            this.PictureBox1.Size = new System.Drawing.Size(200, 72);
            this.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.PictureBox1.TabIndex = 26;
            this.PictureBox1.TabStop = false;
            // 
            // Label1
            // 
            this.Label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.Label1.Location = new System.Drawing.Point(4, 4);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(218, 88);
            this.Label1.TabIndex = 27;
            // 
            // fInicial
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(764, 379);
            this.Controls.Add(this.lblLocalidade);
            this.Controls.Add(this.lblTitular);
            this.Controls.Add(this.btModificar);
            this.Controls.Add(this.gbxServizos);
            this.Controls.Add(this.cbxCasasRurales);
            this.Controls.Add(this.Label3);
            this.Controls.Add(this.PictureBox1);
            this.Controls.Add(this.Label1);
            this.Name = "fInicial";
            this.Load += new System.EventHandler(this.fInicial_Load);
            ((System.ComponentModel.ISupportInitialize)(this.PictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        internal System.Windows.Forms.Label lblLocalidade;
        internal System.Windows.Forms.Label lblTitular;
        internal System.Windows.Forms.Button btModificar;
        internal System.Windows.Forms.GroupBox gbxServizos;
        internal System.Windows.Forms.ComboBox cbxCasasRurales;
        internal System.Windows.Forms.Label Label3;
        internal System.Windows.Forms.PictureBox PictureBox1;
        internal System.Windows.Forms.Label Label1;
    }
}

