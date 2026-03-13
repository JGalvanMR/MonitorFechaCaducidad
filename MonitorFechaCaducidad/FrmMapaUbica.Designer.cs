namespace MonitorFechaCaducidad
{
    partial class FrmMapaUbica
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMapaUbica));
            this.PtbMapa = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.PtbMapa)).BeginInit();
            this.SuspendLayout();
            // 
            // PtbMapa
            // 
            this.PtbMapa.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.PtbMapa.Location = new System.Drawing.Point(1, 3);
            this.PtbMapa.Name = "PtbMapa";
            this.PtbMapa.Size = new System.Drawing.Size(659, 499);
            this.PtbMapa.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.PtbMapa.TabIndex = 0;
            this.PtbMapa.TabStop = false;
            // 
            // FrmMapaUbica
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(660, 504);
            this.Controls.Add(this.PtbMapa);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmMapaUbica";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "UBICACION DEL PRODUCTO";
            this.Load += new System.EventHandler(this.FrmMapaUbica_Load);
            ((System.ComponentModel.ISupportInitialize)(this.PtbMapa)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox PtbMapa;
    }
}