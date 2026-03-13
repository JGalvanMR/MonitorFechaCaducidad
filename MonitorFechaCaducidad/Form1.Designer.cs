namespace MonitorFechaCaducidad
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador requerida.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén utilizando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben eliminar; false en caso contrario, false.</param>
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
        /// el contenido del método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.LblFec = new System.Windows.Forms.Label();
            this.TxtSearch = new System.Windows.Forms.TextBox();
            this.DGDatos = new System.Windows.Forms.DataGridView();
            this.LblAct = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.BtnProdCad = new System.Windows.Forms.Button();
            this.BtnProdXCad = new System.Windows.Forms.Button();
            this.BtnTodos = new System.Windows.Forms.Button();
            this.BtnLoca = new System.Windows.Forms.Button();
            this.BtnMapa = new System.Windows.Forms.Button();
            this.BtnRefresh = new System.Windows.Forms.Button();
            this.BtnFin = new System.Windows.Forms.PictureBox();
            this.BtnSig = new System.Windows.Forms.PictureBox();
            this.BtnAnt = new System.Windows.Forms.PictureBox();
            this.BtnIni = new System.Windows.Forms.PictureBox();
            this.BtnExcel = new System.Windows.Forms.Button();
            this.label32 = new System.Windows.Forms.Label();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.label1 = new System.Windows.Forms.Label();
            this.LblProd = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.LblPorce = new System.Windows.Forms.Label();
            this.LblFisi = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.timer2 = new System.Windows.Forms.Timer(this.components);
            this.LblTeoFis = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.PbCancel = new System.Windows.Forms.PictureBox();
            this.BtnAutTRA = new System.Windows.Forms.Button();
            this.btnAutCam = new System.Windows.Forms.Button();
            this.BTNAUTORIZAR = new System.Windows.Forms.Button();
            this.txtmotivo = new System.Windows.Forms.TextBox();
            this.lblmot = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.RbtCamionetas = new System.Windows.Forms.RadioButton();
            this.RbtTrailer = new System.Windows.Forms.RadioButton();
            this.ChkBD = new System.Windows.Forms.CheckBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label5 = new System.Windows.Forms.Label();
            this.LblUbi = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.DGDatos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.BtnFin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.BtnSig)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.BtnAnt)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.BtnIni)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PbCancel)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // LblFec
            // 
            this.LblFec.AutoSize = true;
            this.LblFec.BackColor = System.Drawing.Color.Transparent;
            this.LblFec.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblFec.ForeColor = System.Drawing.Color.Yellow;
            this.LblFec.Location = new System.Drawing.Point(20, 11);
            this.LblFec.Name = "LblFec";
            this.LblFec.Size = new System.Drawing.Size(211, 24);
            this.LblFec.TabIndex = 19;
            this.LblFec.Text = "CADUCIDADES AL DIA:";
            // 
            // TxtSearch
            // 
            this.TxtSearch.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.TxtSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtSearch.Location = new System.Drawing.Point(16, 47);
            this.TxtSearch.Name = "TxtSearch";
            this.TxtSearch.Size = new System.Drawing.Size(344, 26);
            this.TxtSearch.TabIndex = 20;
            this.TxtSearch.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TxtSearch_KeyPress);
            // 
            // DGDatos
            // 
            this.DGDatos.AllowUserToAddRows = false;
            this.DGDatos.AllowUserToDeleteRows = false;
            this.DGDatos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.DGDatos.DefaultCellStyle = dataGridViewCellStyle1;
            this.DGDatos.Location = new System.Drawing.Point(12, 79);
            this.DGDatos.Name = "DGDatos";
            this.DGDatos.ReadOnly = true;
            this.DGDatos.RowHeadersVisible = false;
            this.DGDatos.Size = new System.Drawing.Size(1061, 585);
            this.DGDatos.TabIndex = 22;
            this.DGDatos.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGDatos_CellClick);
            this.DGDatos.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGDatos_CellClick);
            this.DGDatos.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGDatos_CellDoubleClick);
            // 
            // LblAct
            // 
            this.LblAct.AutoSize = true;
            this.LblAct.BackColor = System.Drawing.Color.Transparent;
            this.LblAct.Font = new System.Drawing.Font("Microsoft Sans Serif", 6F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblAct.ForeColor = System.Drawing.Color.Yellow;
            this.LblAct.Location = new System.Drawing.Point(1123, 64);
            this.LblAct.Name = "LblAct";
            this.LblAct.Size = new System.Drawing.Size(17, 9);
            this.LblAct.TabIndex = 23;
            this.LblAct.Text = "900";
            this.LblAct.DoubleClick += new System.EventHandler(this.LblAct_DoubleClick);
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick_1);
            // 
            // BtnProdCad
            // 
            this.BtnProdCad.BackColor = System.Drawing.Color.Red;
            this.BtnProdCad.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnProdCad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnProdCad.Location = new System.Drawing.Point(465, 53);
            this.BtnProdCad.Name = "BtnProdCad";
            this.BtnProdCad.Size = new System.Drawing.Size(47, 24);
            this.BtnProdCad.TabIndex = 140;
            this.toolTip1.SetToolTip(this.BtnProdCad, "PRODUCTO CADUCO");
            this.BtnProdCad.UseVisualStyleBackColor = false;
            this.BtnProdCad.Click += new System.EventHandler(this.BtnProdCad_Click);
            // 
            // BtnProdXCad
            // 
            this.BtnProdXCad.BackColor = System.Drawing.Color.Orange;
            this.BtnProdXCad.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnProdXCad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnProdXCad.Location = new System.Drawing.Point(515, 54);
            this.BtnProdXCad.Name = "BtnProdXCad";
            this.BtnProdXCad.Size = new System.Drawing.Size(48, 23);
            this.BtnProdXCad.TabIndex = 141;
            this.toolTip1.SetToolTip(this.BtnProdXCad, "PRODUCTO X CADUCAR");
            this.BtnProdXCad.UseVisualStyleBackColor = false;
            this.BtnProdXCad.Click += new System.EventHandler(this.BtnProdXCad_Click);
            // 
            // BtnTodos
            // 
            this.BtnTodos.BackColor = System.Drawing.SystemColors.ControlLight;
            this.BtnTodos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnTodos.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.BtnTodos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnTodos.Font = new System.Drawing.Font("Microsoft Sans Serif", 6F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnTodos.Location = new System.Drawing.Point(676, 53);
            this.BtnTodos.Name = "BtnTodos";
            this.BtnTodos.Size = new System.Drawing.Size(44, 23);
            this.BtnTodos.TabIndex = 142;
            this.BtnTodos.Text = "TODOS";
            this.toolTip1.SetToolTip(this.BtnTodos, "MOSTRAR TODOS LOS PRODUCTOS");
            this.BtnTodos.UseVisualStyleBackColor = false;
            this.BtnTodos.Click += new System.EventHandler(this.BtnTodos_Click);
            // 
            // BtnLoca
            // 
            this.BtnLoca.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnLoca.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnLoca.ForeColor = System.Drawing.Color.White;
            this.BtnLoca.Image = global::MonitorFechaCaducidad.Properties.Resources.Buscar;
            this.BtnLoca.Location = new System.Drawing.Point(1086, 531);
            this.BtnLoca.Name = "BtnLoca";
            this.BtnLoca.Size = new System.Drawing.Size(60, 56);
            this.BtnLoca.TabIndex = 137;
            this.BtnLoca.Text = "Localiza";
            this.BtnLoca.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.toolTip1.SetToolTip(this.BtnLoca, "Localiza el Producto");
            this.BtnLoca.UseVisualStyleBackColor = true;
            this.BtnLoca.Click += new System.EventHandler(this.BtnLoca_Click);
            // 
            // BtnMapa
            // 
            this.BtnMapa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnMapa.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnMapa.Image = global::MonitorFechaCaducidad.Properties.Resources.ubicacion;
            this.BtnMapa.Location = new System.Drawing.Point(1088, 608);
            this.BtnMapa.Name = "BtnMapa";
            this.BtnMapa.Size = new System.Drawing.Size(60, 56);
            this.BtnMapa.TabIndex = 132;
            this.BtnMapa.Text = "Mapa";
            this.BtnMapa.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.toolTip1.SetToolTip(this.BtnMapa, "Mapa de Distribución del Producto");
            this.BtnMapa.UseVisualStyleBackColor = true;
            this.BtnMapa.Click += new System.EventHandler(this.BtnMapa_Click);
            // 
            // BtnRefresh
            // 
            this.BtnRefresh.Image = global::MonitorFechaCaducidad.Properties.Resources.actualizar;
            this.BtnRefresh.Location = new System.Drawing.Point(1079, 79);
            this.BtnRefresh.Name = "BtnRefresh";
            this.BtnRefresh.Size = new System.Drawing.Size(67, 60);
            this.BtnRefresh.TabIndex = 131;
            this.toolTip1.SetToolTip(this.BtnRefresh, "Actualiza Información");
            this.BtnRefresh.UseVisualStyleBackColor = true;
            this.BtnRefresh.Click += new System.EventHandler(this.BtnRefresh_Click);
            // 
            // BtnFin
            // 
            this.BtnFin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.BtnFin.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.BtnFin.Image = global::MonitorFechaCaducidad.Properties.Resources.ARW03DN;
            this.BtnFin.Location = new System.Drawing.Point(1087, 456);
            this.BtnFin.Name = "BtnFin";
            this.BtnFin.Size = new System.Drawing.Size(56, 56);
            this.BtnFin.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.BtnFin.TabIndex = 130;
            this.BtnFin.TabStop = false;
            this.toolTip1.SetToolTip(this.BtnFin, "Fin");
            this.BtnFin.Click += new System.EventHandler(this.BtnFin_Click);
            // 
            // BtnSig
            // 
            this.BtnSig.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.BtnSig.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.BtnSig.Image = global::MonitorFechaCaducidad.Properties.Resources.ARW02DN;
            this.BtnSig.Location = new System.Drawing.Point(1087, 388);
            this.BtnSig.Name = "BtnSig";
            this.BtnSig.Size = new System.Drawing.Size(56, 56);
            this.BtnSig.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.BtnSig.TabIndex = 129;
            this.BtnSig.TabStop = false;
            this.toolTip1.SetToolTip(this.BtnSig, "Avanzar Pagina");
            this.BtnSig.Click += new System.EventHandler(this.BtnSig_Click);
            // 
            // BtnAnt
            // 
            this.BtnAnt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.BtnAnt.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.BtnAnt.Image = global::MonitorFechaCaducidad.Properties.Resources.ARW02UP;
            this.BtnAnt.Location = new System.Drawing.Point(1087, 317);
            this.BtnAnt.Name = "BtnAnt";
            this.BtnAnt.Size = new System.Drawing.Size(56, 56);
            this.BtnAnt.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.BtnAnt.TabIndex = 128;
            this.BtnAnt.TabStop = false;
            this.toolTip1.SetToolTip(this.BtnAnt, "Retroceder Pagina");
            this.BtnAnt.Click += new System.EventHandler(this.BtnAnt_Click);
            // 
            // BtnIni
            // 
            this.BtnIni.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.BtnIni.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.BtnIni.Image = global::MonitorFechaCaducidad.Properties.Resources.ARW03UP;
            this.BtnIni.Location = new System.Drawing.Point(1087, 246);
            this.BtnIni.Name = "BtnIni";
            this.BtnIni.Size = new System.Drawing.Size(56, 56);
            this.BtnIni.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.BtnIni.TabIndex = 127;
            this.BtnIni.TabStop = false;
            this.toolTip1.SetToolTip(this.BtnIni, "Inicio");
            this.BtnIni.Click += new System.EventHandler(this.BtnIni_Click);
            // 
            // BtnExcel
            // 
            this.BtnExcel.Image = global::MonitorFechaCaducidad.Properties.Resources.ExcelMini;
            this.BtnExcel.Location = new System.Drawing.Point(1081, 171);
            this.BtnExcel.Name = "BtnExcel";
            this.BtnExcel.Size = new System.Drawing.Size(67, 60);
            this.BtnExcel.TabIndex = 122;
            this.toolTip1.SetToolTip(this.BtnExcel, "Exportar a Excel");
            this.BtnExcel.UseVisualStyleBackColor = true;
            this.BtnExcel.Click += new System.EventHandler(this.BtnExcel_Click);
            // 
            // label32
            // 
            this.label32.BackColor = System.Drawing.Color.LimeGreen;
            this.label32.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label32.ForeColor = System.Drawing.Color.Navy;
            this.label32.Location = new System.Drawing.Point(311, 108);
            this.label32.Name = "label32";
            this.label32.Size = new System.Drawing.Size(315, 18);
            this.label32.TabIndex = 121;
            this.label32.Text = "Generando Reporte ......";
            this.label32.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label32.Visible = false;
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(13, 104);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(1060, 28);
            this.progressBar1.Step = 1;
            this.progressBar1.TabIndex = 120;
            this.progressBar1.Visible = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Yellow;
            this.label1.Location = new System.Drawing.Point(675, 4);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(96, 17);
            this.label1.TabIndex = 133;
            this.label1.Text = "PRODUCTOS";
            // 
            // LblProd
            // 
            this.LblProd.BackColor = System.Drawing.Color.Transparent;
            this.LblProd.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblProd.ForeColor = System.Drawing.Color.Lime;
            this.LblProd.Location = new System.Drawing.Point(675, 25);
            this.LblProd.Name = "LblProd";
            this.LblProd.Size = new System.Drawing.Size(96, 17);
            this.LblProd.TabIndex = 134;
            this.LblProd.Text = "0/0";
            this.LblProd.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Yellow;
            this.label2.Location = new System.Drawing.Point(777, 4);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(105, 17);
            this.label2.TabIndex = 135;
            this.label2.Text = "% Confiabilidad";
            // 
            // LblPorce
            // 
            this.LblPorce.BackColor = System.Drawing.Color.Transparent;
            this.LblPorce.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblPorce.ForeColor = System.Drawing.Color.Lime;
            this.LblPorce.Location = new System.Drawing.Point(777, 25);
            this.LblPorce.Name = "LblPorce";
            this.LblPorce.Size = new System.Drawing.Size(96, 17);
            this.LblPorce.TabIndex = 136;
            this.LblPorce.Text = "100 %";
            this.LblPorce.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.LblPorce.DoubleClick += new System.EventHandler(this.LblPorce_DoubleClick);
            // 
            // LblFisi
            // 
            this.LblFisi.BackColor = System.Drawing.Color.Transparent;
            this.LblFisi.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblFisi.ForeColor = System.Drawing.Color.Lime;
            this.LblFisi.Location = new System.Drawing.Point(865, 25);
            this.LblFisi.Name = "LblFisi";
            this.LblFisi.Size = new System.Drawing.Size(96, 17);
            this.LblFisi.TabIndex = 138;
            this.LblFisi.Text = "100 %";
            this.LblFisi.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.LblFisi.DoubleClick += new System.EventHandler(this.LblFisi_DoubleClick);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Cyan;
            this.label3.Location = new System.Drawing.Point(396, 56);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(66, 17);
            this.label3.TabIndex = 139;
            this.label3.Text = "FILTROS";
            // 
            // timer2
            // 
            this.timer2.Interval = 1000;
            this.timer2.Tick += new System.EventHandler(this.timer2_Tick);
            // 
            // LblTeoFis
            // 
            this.LblTeoFis.BackColor = System.Drawing.Color.Transparent;
            this.LblTeoFis.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblTeoFis.ForeColor = System.Drawing.Color.Lime;
            this.LblTeoFis.Location = new System.Drawing.Point(865, 7);
            this.LblTeoFis.Name = "LblTeoFis";
            this.LblTeoFis.Size = new System.Drawing.Size(96, 17);
            this.LblTeoFis.TabIndex = 143;
            this.LblTeoFis.Text = "100 %";
            this.LblTeoFis.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.LblTeoFis.Visible = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 5.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Yellow;
            this.label4.Location = new System.Drawing.Point(747, 62);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(48, 7);
            this.label4.TabIndex = 133;
            this.label4.Text = "PRODUCTOS";
            // 
            // button1
            // 
            this.button1.Image = global::MonitorFechaCaducidad.Properties.Resources.cerrar;
            this.button1.Location = new System.Drawing.Point(961, 6);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(35, 38);
            this.button1.TabIndex = 144;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // PbCancel
            // 
            this.PbCancel.Image = global::MonitorFechaCaducidad.Properties.Resources.BtnCancelar;
            this.PbCancel.Location = new System.Drawing.Point(361, 47);
            this.PbCancel.Name = "PbCancel";
            this.PbCancel.Size = new System.Drawing.Size(29, 26);
            this.PbCancel.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.PbCancel.TabIndex = 21;
            this.PbCancel.TabStop = false;
            this.PbCancel.Click += new System.EventHandler(this.PbCancel_Click);
            // 
            // BtnAutTRA
            // 
            this.BtnAutTRA.BackColor = System.Drawing.Color.Violet;
            this.BtnAutTRA.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnAutTRA.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnAutTRA.Location = new System.Drawing.Point(569, 53);
            this.BtnAutTRA.Name = "BtnAutTRA";
            this.BtnAutTRA.Size = new System.Drawing.Size(47, 24);
            this.BtnAutTRA.TabIndex = 140;
            this.BtnAutTRA.UseVisualStyleBackColor = false;
            this.BtnAutTRA.Click += new System.EventHandler(this.BtnAutTRA_Click);
            // 
            // btnAutCam
            // 
            this.btnAutCam.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnAutCam.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAutCam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAutCam.Location = new System.Drawing.Point(622, 53);
            this.btnAutCam.Name = "btnAutCam";
            this.btnAutCam.Size = new System.Drawing.Size(48, 23);
            this.btnAutCam.TabIndex = 141;
            this.btnAutCam.UseVisualStyleBackColor = false;
            this.btnAutCam.Click += new System.EventHandler(this.btnAutCam_Click);
            // 
            // BTNAUTORIZAR
            // 
            this.BTNAUTORIZAR.Image = global::MonitorFechaCaducidad.Properties.Resources.BtnSave;
            this.BTNAUTORIZAR.Location = new System.Drawing.Point(1002, 4);
            this.BTNAUTORIZAR.Name = "BTNAUTORIZAR";
            this.BTNAUTORIZAR.Size = new System.Drawing.Size(44, 40);
            this.BTNAUTORIZAR.TabIndex = 145;
            this.BTNAUTORIZAR.UseVisualStyleBackColor = true;
            this.BTNAUTORIZAR.Visible = false;
            this.BTNAUTORIZAR.Click += new System.EventHandler(this.BTNAUTORIZAR_Click);
            // 
            // txtmotivo
            // 
            this.txtmotivo.Location = new System.Drawing.Point(868, 54);
            this.txtmotivo.Name = "txtmotivo";
            this.txtmotivo.Size = new System.Drawing.Size(249, 20);
            this.txtmotivo.TabIndex = 146;
            this.txtmotivo.Visible = false;
            // 
            // lblmot
            // 
            this.lblmot.AutoSize = true;
            this.lblmot.BackColor = System.Drawing.Color.Transparent;
            this.lblmot.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblmot.ForeColor = System.Drawing.Color.Red;
            this.lblmot.Location = new System.Drawing.Point(810, 58);
            this.lblmot.Name = "lblmot";
            this.lblmot.Size = new System.Drawing.Size(52, 13);
            this.lblmot.TabIndex = 147;
            this.lblmot.Text = "MOTIVO:";
            this.lblmot.Visible = false;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.RbtCamionetas);
            this.panel2.Controls.Add(this.RbtTrailer);
            this.panel2.Location = new System.Drawing.Point(1047, 4);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(110, 50);
            this.panel2.TabIndex = 148;
            this.panel2.Visible = false;
            // 
            // RbtCamionetas
            // 
            this.RbtCamionetas.AutoSize = true;
            this.RbtCamionetas.ForeColor = System.Drawing.SystemColors.ControlLightLight;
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
            this.RbtTrailer.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.RbtTrailer.Location = new System.Drawing.Point(11, 4);
            this.RbtTrailer.Name = "RbtTrailer";
            this.RbtTrailer.Size = new System.Drawing.Size(63, 17);
            this.RbtTrailer.TabIndex = 86;
            this.RbtTrailer.TabStop = true;
            this.RbtTrailer.Text = "OMITIR";
            this.RbtTrailer.UseVisualStyleBackColor = true;
            // 
            // ChkBD
            // 
            this.ChkBD.AutoSize = true;
            this.ChkBD.BackColor = System.Drawing.Color.Transparent;
            this.ChkBD.ForeColor = System.Drawing.Color.White;
            this.ChkBD.Location = new System.Drawing.Point(1082, 147);
            this.ChkBD.Name = "ChkBD";
            this.ChkBD.Size = new System.Drawing.Size(41, 17);
            this.ChkBD.TabIndex = 149;
            this.ChkBD.Text = "BD";
            this.ChkBD.UseVisualStyleBackColor = false;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(833, 629);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(240, 28);
            this.dataGridView1.TabIndex = 150;
            this.dataGridView1.Visible = false;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Yellow;
            this.label5.Location = new System.Drawing.Point(587, 4);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(81, 17);
            this.label5.TabIndex = 133;
            this.label5.Text = "UBICACION";
            // 
            // LblUbi
            // 
            this.LblUbi.BackColor = System.Drawing.Color.Transparent;
            this.LblUbi.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblUbi.ForeColor = System.Drawing.Color.Lime;
            this.LblUbi.Location = new System.Drawing.Point(555, 23);
            this.LblUbi.Name = "LblUbi";
            this.LblUbi.Size = new System.Drawing.Size(141, 19);
            this.LblUbi.TabIndex = 134;
            this.LblUbi.Text = "0/0";
            this.LblUbi.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.ClientSize = new System.Drawing.Size(1158, 669);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.ChkBD);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.lblmot);
            this.Controls.Add(this.txtmotivo);
            this.Controls.Add(this.BTNAUTORIZAR);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.LblTeoFis);
            this.Controls.Add(this.BtnTodos);
            this.Controls.Add(this.btnAutCam);
            this.Controls.Add(this.BtnProdXCad);
            this.Controls.Add(this.BtnAutTRA);
            this.Controls.Add(this.BtnProdCad);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.LblFisi);
            this.Controls.Add(this.BtnLoca);
            this.Controls.Add(this.LblPorce);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.LblUbi);
            this.Controls.Add(this.LblProd);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.BtnMapa);
            this.Controls.Add(this.BtnRefresh);
            this.Controls.Add(this.BtnFin);
            this.Controls.Add(this.BtnSig);
            this.Controls.Add(this.BtnAnt);
            this.Controls.Add(this.BtnIni);
            this.Controls.Add(this.BtnExcel);
            this.Controls.Add(this.label32);
            this.Controls.Add(this.progressBar1);
            this.Controls.Add(this.LblAct);
            this.Controls.Add(this.DGDatos);
            this.Controls.Add(this.PbCancel);
            this.Controls.Add(this.TxtSearch);
            this.Controls.Add(this.LblFec);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "3.12 CONSULTA DE PRODUCTOS POR FECHA DE CADUCIDAD";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DGDatos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.BtnFin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.BtnSig)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.BtnAnt)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.BtnIni)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PbCancel)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label LblFec;
        private System.Windows.Forms.TextBox TxtSearch;
        private System.Windows.Forms.PictureBox PbCancel;
        private System.Windows.Forms.DataGridView DGDatos;
        private System.Windows.Forms.Label LblAct;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.Label label32;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Button BtnExcel;
        private System.Windows.Forms.PictureBox BtnIni;
        private System.Windows.Forms.PictureBox BtnAnt;
        private System.Windows.Forms.PictureBox BtnSig;
        private System.Windows.Forms.PictureBox BtnFin;
        private System.Windows.Forms.Button BtnRefresh;
        private System.Windows.Forms.Button BtnMapa;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label LblProd;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label LblPorce;
        private System.Windows.Forms.Button BtnLoca;
        private System.Windows.Forms.Label LblFisi;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button BtnProdCad;
        private System.Windows.Forms.Button BtnProdXCad;
        private System.Windows.Forms.Button BtnTodos;
        private System.Windows.Forms.Timer timer2;
        private System.Windows.Forms.Label LblTeoFis;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button BtnAutTRA;
        private System.Windows.Forms.Button btnAutCam;
        private System.Windows.Forms.Button BTNAUTORIZAR;
        private System.Windows.Forms.TextBox txtmotivo;
        private System.Windows.Forms.Label lblmot;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.RadioButton RbtCamionetas;
        private System.Windows.Forms.RadioButton RbtTrailer;
        private System.Windows.Forms.CheckBox ChkBD;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label LblUbi;
    }
}

