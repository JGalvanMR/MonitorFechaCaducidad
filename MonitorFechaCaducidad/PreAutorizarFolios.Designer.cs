namespace MonitorFechaCaducidad
{
    partial class PreAutorizarFolios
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle15 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle16 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle17 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle18 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle20 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle21 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle19 = new System.Windows.Forms.DataGridViewCellStyle();
            this.LblTipo = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.RbtPla = new System.Windows.Forms.RadioButton();
            this.RbtCam = new System.Windows.Forms.RadioButton();
            this.LblSup = new System.Windows.Forms.Label();
            this.LblFec = new System.Windows.Forms.Label();
            this.LblDia = new System.Windows.Forms.Label();
            this.LblTur = new System.Windows.Forms.Label();
            this.LblLin = new System.Windows.Forms.Label();
            this.DGDatos2 = new System.Windows.Forms.DataGridView();
            this.TARIMA = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FECCAD = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CAJASP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CAJASS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AUTORIZADO = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.FCAD = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FechaEla = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Lote = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ConseReim = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DGDatos = new System.Windows.Forms.DataGridView();
            this.CVE = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NOMBRE = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CAJAS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NOMENG = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CODGTIN = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.TxtFol = new System.Windows.Forms.TextBox();
            this.BtnImp = new System.Windows.Forms.Button();
            this.txtmotivo = new System.Windows.Forms.TextBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.RbtCamionetas = new System.Windows.Forms.RadioButton();
            this.RbtTrailer = new System.Windows.Forms.RadioButton();
            this.label3 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGDatos2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DGDatos)).BeginInit();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // LblTipo
            // 
            this.LblTipo.AutoSize = true;
            this.LblTipo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblTipo.Location = new System.Drawing.Point(10, 50);
            this.LblTipo.Name = "LblTipo";
            this.LblTipo.Size = new System.Drawing.Size(16, 13);
            this.LblTipo.TabIndex = 101;
            this.LblTipo.Text = "...";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.RbtPla);
            this.panel1.Controls.Add(this.RbtCam);
            this.panel1.Location = new System.Drawing.Point(148, 13);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(75, 50);
            this.panel1.TabIndex = 100;
            // 
            // RbtPla
            // 
            this.RbtPla.AutoSize = true;
            this.RbtPla.Location = new System.Drawing.Point(11, 27);
            this.RbtPla.Name = "RbtPla";
            this.RbtPla.Size = new System.Drawing.Size(55, 17);
            this.RbtPla.TabIndex = 87;
            this.RbtPla.TabStop = true;
            this.RbtPla.Text = "Planta";
            this.RbtPla.UseVisualStyleBackColor = true;
            this.RbtPla.CheckedChanged += new System.EventHandler(this.RbtPla_CheckedChanged);
            // 
            // RbtCam
            // 
            this.RbtCam.AutoSize = true;
            this.RbtCam.Location = new System.Drawing.Point(11, 4);
            this.RbtCam.Name = "RbtCam";
            this.RbtCam.Size = new System.Drawing.Size(58, 17);
            this.RbtCam.TabIndex = 86;
            this.RbtCam.TabStop = true;
            this.RbtCam.Text = "Campo";
            this.RbtCam.UseVisualStyleBackColor = true;
            this.RbtCam.CheckedChanged += new System.EventHandler(this.RbtCam_CheckedChanged);
            // 
            // LblSup
            // 
            this.LblSup.AutoSize = true;
            this.LblSup.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblSup.ForeColor = System.Drawing.Color.Blue;
            this.LblSup.Location = new System.Drawing.Point(235, 42);
            this.LblSup.Name = "LblSup";
            this.LblSup.Size = new System.Drawing.Size(28, 17);
            this.LblSup.TabIndex = 98;
            this.LblSup.Text = ".....";
            // 
            // LblFec
            // 
            this.LblFec.AutoSize = true;
            this.LblFec.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblFec.ForeColor = System.Drawing.Color.Blue;
            this.LblFec.Location = new System.Drawing.Point(231, 16);
            this.LblFec.Name = "LblFec";
            this.LblFec.Size = new System.Drawing.Size(36, 17);
            this.LblFec.TabIndex = 97;
            this.LblFec.Text = "  /  / ";
            // 
            // LblDia
            // 
            this.LblDia.AutoSize = true;
            this.LblDia.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblDia.Location = new System.Drawing.Point(548, 34);
            this.LblDia.Name = "LblDia";
            this.LblDia.Size = new System.Drawing.Size(20, 24);
            this.LblDia.TabIndex = 96;
            this.LblDia.Text = "0";
            // 
            // LblTur
            // 
            this.LblTur.AutoSize = true;
            this.LblTur.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblTur.Location = new System.Drawing.Point(583, 35);
            this.LblTur.Name = "LblTur";
            this.LblTur.Size = new System.Drawing.Size(20, 24);
            this.LblTur.TabIndex = 95;
            this.LblTur.Text = "0";
            // 
            // LblLin
            // 
            this.LblLin.AutoSize = true;
            this.LblLin.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblLin.Location = new System.Drawing.Point(618, 35);
            this.LblLin.Name = "LblLin";
            this.LblLin.Size = new System.Drawing.Size(20, 24);
            this.LblLin.TabIndex = 94;
            this.LblLin.Text = "0";
            // 
            // DGDatos2
            // 
            this.DGDatos2.AllowUserToAddRows = false;
            this.DGDatos2.AllowUserToDeleteRows = false;
            dataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle15.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle15.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle15.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle15.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle15.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle15.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DGDatos2.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle15;
            this.DGDatos2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGDatos2.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.TARIMA,
            this.FECCAD,
            this.CAJASP,
            this.CAJASS,
            this.AUTORIZADO,
            this.FCAD,
            this.FechaEla,
            this.Lote,
            this.ConseReim});
            dataGridViewCellStyle16.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle16.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle16.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle16.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle16.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle16.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle16.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.DGDatos2.DefaultCellStyle = dataGridViewCellStyle16;
            this.DGDatos2.Location = new System.Drawing.Point(38, 222);
            this.DGDatos2.Name = "DGDatos2";
            dataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle17.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle17.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle17.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle17.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle17.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle17.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DGDatos2.RowHeadersDefaultCellStyle = dataGridViewCellStyle17;
            this.DGDatos2.Size = new System.Drawing.Size(640, 232);
            this.DGDatos2.TabIndex = 93;
            // 
            // TARIMA
            // 
            this.TARIMA.HeaderText = "TARIMA";
            this.TARIMA.Name = "TARIMA";
            this.TARIMA.ReadOnly = true;
            this.TARIMA.Width = 70;
            // 
            // FECCAD
            // 
            this.FECCAD.HeaderText = "FECHA CAD";
            this.FECCAD.Name = "FECCAD";
            this.FECCAD.ReadOnly = true;
            // 
            // CAJASP
            // 
            this.CAJASP.HeaderText = "CAJAS PROD";
            this.CAJASP.Name = "CAJASP";
            this.CAJASP.ReadOnly = true;
            // 
            // CAJASS
            // 
            this.CAJASS.HeaderText = "CAJAS SUR";
            this.CAJASS.Name = "CAJASS";
            this.CAJASS.ReadOnly = true;
            // 
            // AUTORIZADO
            // 
            this.AUTORIZADO.HeaderText = "AUTORIZADO";
            this.AUTORIZADO.Name = "AUTORIZADO";
            this.AUTORIZADO.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.AUTORIZADO.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // FCAD
            // 
            this.FCAD.HeaderText = "FCAD";
            this.FCAD.Name = "FCAD";
            this.FCAD.Visible = false;
            // 
            // FechaEla
            // 
            this.FechaEla.HeaderText = "FechaEla";
            this.FechaEla.Name = "FechaEla";
            this.FechaEla.Visible = false;
            // 
            // Lote
            // 
            this.Lote.HeaderText = "Lote";
            this.Lote.Name = "Lote";
            this.Lote.Visible = false;
            // 
            // ConseReim
            // 
            this.ConseReim.HeaderText = "ConseReim";
            this.ConseReim.Name = "ConseReim";
            this.ConseReim.Visible = false;
            // 
            // DGDatos
            // 
            this.DGDatos.AllowUserToAddRows = false;
            this.DGDatos.AllowUserToDeleteRows = false;
            dataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle18.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle18.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle18.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle18.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle18.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle18.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DGDatos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle18;
            this.DGDatos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGDatos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.CVE,
            this.NOMBRE,
            this.CAJAS,
            this.NOMENG,
            this.CODGTIN});
            dataGridViewCellStyle20.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle20.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle20.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle20.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle20.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle20.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle20.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.DGDatos.DefaultCellStyle = dataGridViewCellStyle20;
            this.DGDatos.Location = new System.Drawing.Point(38, 70);
            this.DGDatos.Name = "DGDatos";
            this.DGDatos.ReadOnly = true;
            dataGridViewCellStyle21.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle21.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle21.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle21.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle21.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle21.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle21.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DGDatos.RowHeadersDefaultCellStyle = dataGridViewCellStyle21;
            this.DGDatos.Size = new System.Drawing.Size(640, 146);
            this.DGDatos.TabIndex = 92;
            this.DGDatos.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGDatos_CellDoubleClick);
            // 
            // CVE
            // 
            this.CVE.HeaderText = "PROD";
            this.CVE.Name = "CVE";
            this.CVE.ReadOnly = true;
            // 
            // NOMBRE
            // 
            this.NOMBRE.HeaderText = "NOMBRE";
            this.NOMBRE.Name = "NOMBRE";
            this.NOMBRE.ReadOnly = true;
            this.NOMBRE.Width = 350;
            // 
            // CAJAS
            // 
            dataGridViewCellStyle19.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.CAJAS.DefaultCellStyle = dataGridViewCellStyle19;
            this.CAJAS.HeaderText = "CAJAS";
            this.CAJAS.Name = "CAJAS";
            this.CAJAS.ReadOnly = true;
            // 
            // NOMENG
            // 
            this.NOMENG.HeaderText = "NOMENG";
            this.NOMENG.Name = "NOMENG";
            this.NOMENG.ReadOnly = true;
            this.NOMENG.Visible = false;
            // 
            // CODGTIN
            // 
            this.CODGTIN.HeaderText = "CODGTIN";
            this.CODGTIN.Name = "CODGTIN";
            this.CODGTIN.ReadOnly = true;
            this.CODGTIN.Visible = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(34, 464);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(215, 20);
            this.label2.TabIndex = 88;
            this.label2.Text = "JUSTIFICACION Y MOTIVO:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(39, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(57, 20);
            this.label1.TabIndex = 90;
            this.label1.Text = "FOLIO";
            // 
            // TxtFol
            // 
            this.TxtFol.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtFol.Location = new System.Drawing.Point(40, 35);
            this.TxtFol.Name = "TxtFol";
            this.TxtFol.Size = new System.Drawing.Size(100, 29);
            this.TxtFol.TabIndex = 87;
            // 
            // BtnImp
            // 
            this.BtnImp.Image = global::MonitorFechaCaducidad.Properties.Resources.BtnSave;
            this.BtnImp.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.BtnImp.Location = new System.Drawing.Point(552, 473);
            this.BtnImp.Name = "BtnImp";
            this.BtnImp.Size = new System.Drawing.Size(126, 61);
            this.BtnImp.TabIndex = 99;
            this.BtnImp.Text = "AUTORIZAR";
            this.BtnImp.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnImp.UseVisualStyleBackColor = true;
            this.BtnImp.Click += new System.EventHandler(this.BtnImp_Click);
            // 
            // txtmotivo
            // 
            this.txtmotivo.Location = new System.Drawing.Point(38, 487);
            this.txtmotivo.Name = "txtmotivo";
            this.txtmotivo.Size = new System.Drawing.Size(367, 20);
            this.txtmotivo.TabIndex = 102;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.RbtCamionetas);
            this.panel2.Controls.Add(this.RbtTrailer);
            this.panel2.Location = new System.Drawing.Point(426, 484);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(110, 50);
            this.panel2.TabIndex = 100;
            // 
            // RbtCamionetas
            // 
            this.RbtCamionetas.AutoSize = true;
            this.RbtCamionetas.Location = new System.Drawing.Point(11, 27);
            this.RbtCamionetas.Name = "RbtCamionetas";
            this.RbtCamionetas.Size = new System.Drawing.Size(95, 17);
            this.RbtCamionetas.TabIndex = 87;
            this.RbtCamionetas.TabStop = true;
            this.RbtCamionetas.Text = "CAMIONETAS";
            this.RbtCamionetas.UseVisualStyleBackColor = true;
            // 
            // RbtTrailer
            // 
            this.RbtTrailer.AutoSize = true;
            this.RbtTrailer.Location = new System.Drawing.Point(11, 4);
            this.RbtTrailer.Name = "RbtTrailer";
            this.RbtTrailer.Size = new System.Drawing.Size(71, 17);
            this.RbtTrailer.TabIndex = 86;
            this.RbtTrailer.TabStop = true;
            this.RbtTrailer.Text = "TRAILER";
            this.RbtTrailer.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(423, 464);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(76, 13);
            this.label3.TabIndex = 103;
            this.label3.Text = "Autorizar Para:";
            // 
            // PreAutorizarFolios
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(688, 544);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtmotivo);
            this.Controls.Add(this.LblTipo);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.BtnImp);
            this.Controls.Add(this.LblSup);
            this.Controls.Add(this.LblFec);
            this.Controls.Add(this.LblDia);
            this.Controls.Add(this.LblTur);
            this.Controls.Add(this.LblLin);
            this.Controls.Add(this.DGDatos2);
            this.Controls.Add(this.DGDatos);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.TxtFol);
            this.Name = "PreAutorizarFolios";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PreAutorizarFolios";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGDatos2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DGDatos)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label LblTipo;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.RadioButton RbtPla;
        private System.Windows.Forms.RadioButton RbtCam;
        private System.Windows.Forms.Button BtnImp;
        private System.Windows.Forms.Label LblSup;
        private System.Windows.Forms.Label LblFec;
        private System.Windows.Forms.Label LblDia;
        private System.Windows.Forms.Label LblTur;
        private System.Windows.Forms.Label LblLin;
        private System.Windows.Forms.DataGridView DGDatos2;
        private System.Windows.Forms.DataGridView DGDatos;
        private System.Windows.Forms.DataGridViewTextBoxColumn CVE;
        private System.Windows.Forms.DataGridViewTextBoxColumn NOMBRE;
        private System.Windows.Forms.DataGridViewTextBoxColumn CAJAS;
        private System.Windows.Forms.DataGridViewTextBoxColumn NOMENG;
        private System.Windows.Forms.DataGridViewTextBoxColumn CODGTIN;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox TxtFol;
        private System.Windows.Forms.TextBox txtmotivo;
        private System.Windows.Forms.DataGridViewTextBoxColumn TARIMA;
        private System.Windows.Forms.DataGridViewTextBoxColumn FECCAD;
        private System.Windows.Forms.DataGridViewTextBoxColumn CAJASP;
        private System.Windows.Forms.DataGridViewTextBoxColumn CAJASS;
        private System.Windows.Forms.DataGridViewCheckBoxColumn AUTORIZADO;
        private System.Windows.Forms.DataGridViewTextBoxColumn FCAD;
        private System.Windows.Forms.DataGridViewTextBoxColumn FechaEla;
        private System.Windows.Forms.DataGridViewTextBoxColumn Lote;
        private System.Windows.Forms.DataGridViewTextBoxColumn ConseReim;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.RadioButton RbtCamionetas;
        private System.Windows.Forms.RadioButton RbtTrailer;
        private System.Windows.Forms.Label label3;
    }
}