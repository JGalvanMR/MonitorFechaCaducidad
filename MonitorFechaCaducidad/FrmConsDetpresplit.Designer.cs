namespace MonitorFechaCaducidad
{
    partial class FrmConsDetpresplit
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmConsDetpresplit));
            this.LblProd = new System.Windows.Forms.Label();
            this.LblRec = new System.Windows.Forms.Label();
            this.LblCant = new System.Windows.Forms.Label();
            this.DGDatos = new System.Windows.Forms.DataGridView();
            this.LblHora = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.DGDatos)).BeginInit();
            this.SuspendLayout();
            // 
            // LblProd
            // 
            this.LblProd.AutoSize = true;
            this.LblProd.BackColor = System.Drawing.Color.Transparent;
            this.LblProd.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblProd.ForeColor = System.Drawing.Color.MediumSpringGreen;
            this.LblProd.Location = new System.Drawing.Point(12, 9);
            this.LblProd.Name = "LblProd";
            this.LblProd.Size = new System.Drawing.Size(212, 24);
            this.LblProd.TabIndex = 20;
            this.LblProd.Text = "CVE PROD Y NOMBRE";
            // 
            // LblRec
            // 
            this.LblRec.AutoSize = true;
            this.LblRec.BackColor = System.Drawing.Color.Transparent;
            this.LblRec.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblRec.ForeColor = System.Drawing.Color.MediumSpringGreen;
            this.LblRec.Location = new System.Drawing.Point(12, 42);
            this.LblRec.Name = "LblRec";
            this.LblRec.Size = new System.Drawing.Size(151, 20);
            this.LblRec.TabIndex = 21;
            this.LblRec.Text = "RECIBO Y TARIMA";
            // 
            // LblCant
            // 
            this.LblCant.AutoSize = true;
            this.LblCant.BackColor = System.Drawing.Color.Transparent;
            this.LblCant.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblCant.ForeColor = System.Drawing.Color.Yellow;
            this.LblCant.Location = new System.Drawing.Point(12, 73);
            this.LblCant.Name = "LblCant";
            this.LblCant.Size = new System.Drawing.Size(205, 18);
            this.LblCant.TabIndex = 22;
            this.LblCant.Text = "CANT SURTIDO Y X SURTIR";
            // 
            // DGDatos
            // 
            this.DGDatos.AllowUserToAddRows = false;
            this.DGDatos.AllowUserToDeleteRows = false;
            this.DGDatos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGDatos.Location = new System.Drawing.Point(6, 128);
            this.DGDatos.Name = "DGDatos";
            this.DGDatos.ReadOnly = true;
            this.DGDatos.Size = new System.Drawing.Size(401, 458);
            this.DGDatos.TabIndex = 23;
            // 
            // LblHora
            // 
            this.LblHora.AutoSize = true;
            this.LblHora.BackColor = System.Drawing.Color.Transparent;
            this.LblHora.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblHora.ForeColor = System.Drawing.Color.Yellow;
            this.LblHora.Location = new System.Drawing.Point(12, 105);
            this.LblHora.Name = "LblHora";
            this.LblHora.Size = new System.Drawing.Size(168, 20);
            this.LblHora.TabIndex = 24;
            this.LblHora.Text = "HORA Y FECHA CAD";
            // 
            // FrmConsDetpresplit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.ClientSize = new System.Drawing.Size(414, 593);
            this.Controls.Add(this.LblHora);
            this.Controls.Add(this.DGDatos);
            this.Controls.Add(this.LblCant);
            this.Controls.Add(this.LblRec);
            this.Controls.Add(this.LblProd);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmConsDetpresplit";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "DETALLE DE PRESPLIT POR RECIBO";
            this.Load += new System.EventHandler(this.FrmConsDet_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DGDatos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label LblProd;
        private System.Windows.Forms.Label LblRec;
        private System.Windows.Forms.Label LblCant;
        private System.Windows.Forms.DataGridView DGDatos;
        private System.Windows.Forms.Label LblHora;
    }
}