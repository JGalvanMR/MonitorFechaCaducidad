namespace MonitorFechaCaducidad
{
    partial class FrmUbica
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmUbica));
            this.DGDatos = new System.Windows.Forms.DataGridView();
            this.LblCant = new System.Windows.Forms.Label();
            this.LblRec = new System.Windows.Forms.Label();
            this.LblProd = new System.Windows.Forms.Label();
            this.PtbUbica = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.DGDatos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PtbUbica)).BeginInit();
            this.SuspendLayout();
            // 
            // DGDatos
            // 
            this.DGDatos.AllowUserToAddRows = false;
            this.DGDatos.AllowUserToDeleteRows = false;
            this.DGDatos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGDatos.Location = new System.Drawing.Point(12, 67);
            this.DGDatos.Name = "DGDatos";
            this.DGDatos.ReadOnly = true;
            this.DGDatos.Size = new System.Drawing.Size(561, 484);
            this.DGDatos.TabIndex = 27;
            // 
            // LblCant
            // 
            this.LblCant.AutoSize = true;
            this.LblCant.BackColor = System.Drawing.Color.Transparent;
            this.LblCant.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblCant.ForeColor = System.Drawing.Color.Cyan;
            this.LblCant.Location = new System.Drawing.Point(446, 48);
            this.LblCant.Name = "LblCant";
            this.LblCant.Size = new System.Drawing.Size(166, 18);
            this.LblCant.TabIndex = 26;
            this.LblCant.Text = "MONITOR DE VENTAS";
            // 
            // LblRec
            // 
            this.LblRec.AutoSize = true;
            this.LblRec.BackColor = System.Drawing.Color.Transparent;
            this.LblRec.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblRec.ForeColor = System.Drawing.Color.Cyan;
            this.LblRec.Location = new System.Drawing.Point(18, 45);
            this.LblRec.Name = "LblRec";
            this.LblRec.Size = new System.Drawing.Size(178, 20);
            this.LblRec.TabIndex = 25;
            this.LblRec.Text = "MONITOR DE VENTAS";
            // 
            // LblProd
            // 
            this.LblProd.AutoSize = true;
            this.LblProd.BackColor = System.Drawing.Color.Transparent;
            this.LblProd.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblProd.ForeColor = System.Drawing.Color.Cyan;
            this.LblProd.Location = new System.Drawing.Point(18, 12);
            this.LblProd.Name = "LblProd";
            this.LblProd.Size = new System.Drawing.Size(212, 24);
            this.LblProd.TabIndex = 24;
            this.LblProd.Text = "MONITOR DE VENTAS";
            // 
            // PtbUbica
            // 
            this.PtbUbica.Location = new System.Drawing.Point(579, 69);
            this.PtbUbica.Name = "PtbUbica";
            this.PtbUbica.Size = new System.Drawing.Size(403, 468);
            this.PtbUbica.TabIndex = 28;
            this.PtbUbica.TabStop = false;
            // 
            // FrmUbica
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(985, 563);
            this.Controls.Add(this.PtbUbica);
            this.Controls.Add(this.DGDatos);
            this.Controls.Add(this.LblCant);
            this.Controls.Add(this.LblRec);
            this.Controls.Add(this.LblProd);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmUbica";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "UBICACION DEL PRODUCTO";
            this.Load += new System.EventHandler(this.FrmUbica_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DGDatos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PtbUbica)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView DGDatos;
        private System.Windows.Forms.Label LblCant;
        private System.Windows.Forms.Label LblRec;
        private System.Windows.Forms.Label LblProd;
        private System.Windows.Forms.PictureBox PtbUbica;
    }
}