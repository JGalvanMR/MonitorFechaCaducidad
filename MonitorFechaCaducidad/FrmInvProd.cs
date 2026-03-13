using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace MonitorFechaCaducidad
{
    public partial class FrmInvProd : Form
    {

        SqlConnection thisConnecion = new SqlConnection(Utilerias.Class1.ConnectionString);
        public DataTable Prod = new DataTable();
        public DataTable Info = new DataTable();
        public DataTable Info2 = new DataTable();
        public FrmInvProd()
        {
            InitializeComponent();
        }

        private void FrmInvProd_Load(object sender, EventArgs e)
        {
            CreaTabla();
            foreach(DataRow Row in Prod.Select("Conse = 1"))
                  CmbProd.Items.Add(Row["Nombre"].ToString());
            Btn1401.Click += new EventHandler(this.Button_Click);
            Btn1402.Click += new EventHandler(this.Button_Click);
            Btn1403.Click += new EventHandler(this.Button_Click);
            Btn1404.Click += new EventHandler(this.Button_Click);
            Btn1405.Click += new EventHandler(this.Button_Click);
            Btn1406.Click += new EventHandler(this.Button_Click);
            Btn1407.Click += new EventHandler(this.Button_Click);
            Btn1408.Click += new EventHandler(this.Button_Click);
            Btn1409.Click += new EventHandler(this.Button_Click);
            Btn1410.Click += new EventHandler(this.Button_Click);
            Btn1411.Click += new EventHandler(this.Button_Click);
            Btn1412.Click += new EventHandler(this.Button_Click);
            Btn1413.Click += new EventHandler(this.Button_Click);
            Btn1414.Click += new EventHandler(this.Button_Click);
            Btn1415.Click += new EventHandler(this.Button_Click);
            Btn1416.Click += new EventHandler(this.Button_Click);
            Btn1417.Click += new EventHandler(this.Button_Click);
            Btn1418.Click += new EventHandler(this.Button_Click);
            Btn1419.Click += new EventHandler(this.Button_Click);
            Btn1420.Click += new EventHandler(this.Button_Click);
            Btn1421.Click += new EventHandler(this.Button_Click);
            Btn1422.Click += new EventHandler(this.Button_Click);
            Btn1423.Click += new EventHandler(this.Button_Click);
            Btn1424.Click += new EventHandler(this.Button_Click);
            Btn1201.Click += new EventHandler(this.Button_Click);
            Btn1202.Click += new EventHandler(this.Button_Click);
            Btn1203.Click += new EventHandler(this.Button_Click);
            Btn1204.Click += new EventHandler(this.Button_Click);
            Btn1205.Click += new EventHandler(this.Button_Click);
            Btn1206.Click += new EventHandler(this.Button_Click);
            Btn1207.Click += new EventHandler(this.Button_Click);
            Btn1208.Click += new EventHandler(this.Button_Click);
            Btn1209.Click += new EventHandler(this.Button_Click);
            Btn1210.Click += new EventHandler(this.Button_Click);
            Btn1211.Click += new EventHandler(this.Button_Click);
            Btn1212.Click += new EventHandler(this.Button_Click);
            Btn1213.Click += new EventHandler(this.Button_Click);
            Btn1214.Click += new EventHandler(this.Button_Click);
            Btn1101.Click += new EventHandler(this.Button_Click);
            Btn1102.Click += new EventHandler(this.Button_Click);
            Btn1103.Click += new EventHandler(this.Button_Click);
            Btn1104.Click += new EventHandler(this.Button_Click);
            Btn1105.Click += new EventHandler(this.Button_Click);
            Btn1106.Click += new EventHandler(this.Button_Click);
            Btn1107.Click += new EventHandler(this.Button_Click);
            Btn1108.Click += new EventHandler(this.Button_Click);
            Btn1109.Click += new EventHandler(this.Button_Click);
            Btn1110.Click += new EventHandler(this.Button_Click);
            Btn1301.Click += new EventHandler(this.Button_Click);
            Btn1302.Click += new EventHandler(this.Button_Click);
            Btn1303.Click += new EventHandler(this.Button_Click);
            Btn1304.Click += new EventHandler(this.Button_Click);
            Btn1305.Click += new EventHandler(this.Button_Click);
            Btn2101.Click += new EventHandler(this.Button_Click);
            Btn2102.Click += new EventHandler(this.Button_Click);
            Btn2103.Click += new EventHandler(this.Button_Click);
            Btn2201.Click += new EventHandler(this.Button_Click);
            Btn2202.Click += new EventHandler(this.Button_Click);
            Btn2203.Click += new EventHandler(this.Button_Click);
            Btn2204.Click += new EventHandler(this.Button_Click);
            Btn2205.Click += new EventHandler(this.Button_Click);
            Btn2206.Click += new EventHandler(this.Button_Click);
            Btn2207.Click += new EventHandler(this.Button_Click);
            Btn2301.Click += new EventHandler(this.Button_Click);
            Btn2302.Click += new EventHandler(this.Button_Click);
            Btn2303.Click += new EventHandler(this.Button_Click);
            Btn2304.Click += new EventHandler(this.Button_Click);
            Btn2401.Click += new EventHandler(this.Button_Click);
            Btn2402.Click += new EventHandler(this.Button_Click);
            Btn2501.Click += new EventHandler(this.Button_Click);
            Btn2502.Click += new EventHandler(this.Button_Click);
            Btn2601.Click += new EventHandler(this.Button_Click);
            Btn2602.Click += new EventHandler(this.Button_Click);
            Btn2701.Click += new EventHandler(this.Button_Click);
            Btn2702.Click += new EventHandler(this.Button_Click);
            Btn2703.Click += new EventHandler(this.Button_Click);
            Btn2704.Click += new EventHandler(this.Button_Click);
            Btn2705.Click += new EventHandler(this.Button_Click);
            Btn2706.Click += new EventHandler(this.Button_Click);
            Btn4101.Click += new EventHandler(this.Button_Click);
            Btn4102.Click += new EventHandler(this.Button_Click);
            Btn4103.Click += new EventHandler(this.Button_Click);
            Btn4104.Click += new EventHandler(this.Button_Click);
            Btn4105.Click += new EventHandler(this.Button_Click);
            Btn4106.Click += new EventHandler(this.Button_Click);
            Btn4107.Click += new EventHandler(this.Button_Click);
            Btn4108.Click += new EventHandler(this.Button_Click);
            Btn4109.Click += new EventHandler(this.Button_Click);
            Btn4110.Click += new EventHandler(this.Button_Click);
            Btn4111.Click += new EventHandler(this.Button_Click);
            Btn1P01.Click += new EventHandler(this.Button_Click);
            Btn1P02.Click += new EventHandler(this.Button_Click);
            Btn1P03.Click += new EventHandler(this.Button_Click);
            Btn2P01.Click += new EventHandler(this.Button_Click);

        }

        private void BtnGen_Click(object sender, EventArgs e)
        {
            Limpiar();
            Info.Rows.Clear();
            foreach (DataRow Row in Prod.Select("PROD = '" + CmbProd.Text + "' AND CONSE = 2"))
                Info.Rows.Add(Row["Nombre"], Convert.ToDateTime(Row["FechaEla"]).ToShortDateString(), Row["FecCad"], Convert.ToInt16(Row["dias"]), Row["Existencia"], Row["Ubica"]);
            DGDatos.DataSource = Info;
            Formato();
            foreach (DataRow Row in Info.Select("Ubicacion <> ''"))
            {
                string MUbi = (Row["Ubicacion"].ToString().Trim().Length == 4) ? Row["Ubicacion"].ToString().Trim() : Row["Ubicacion"].ToString().Substring(0, Row["Ubicacion"].ToString().Trim().Length - 1);
                ValidarBoton(MUbi);
            }
        }

        private void CreaTabla()
        { 
            Info.Columns.Add("Folio",typeof(string));
            Info.Columns.Add("FechaEla", typeof(string));
            Info.Columns.Add("FechaCad",typeof(string));
            Info.Columns.Add("Dias", typeof(int));
            Info.Columns.Add("Existencia", typeof(int));
            Info.Columns.Add("Ubicacion",typeof(string));
            Info2.Columns.Add("Nombre", typeof(string));
            Info2.Columns.Add("Folio", typeof(string));
            Info2.Columns.Add("FechaEla", typeof(string));
            Info2.Columns.Add("FechaCad", typeof(string));
            Info2.Columns.Add("Dias", typeof(int));
            Info2.Columns.Add("Existencia", typeof(int));
            Info2.Columns.Add("Ubicacion", typeof(string));
        }

        private void Formato()
        {
            DGDatos.Columns[0].Width = 60;
            DGDatos.Columns[1].Width = 80;
            DGDatos.Columns[2].Width = 80;
            DGDatos.Columns[3].Width = 60;
            DGDatos.Columns[4].Width = 60;
            DGDatos.Columns[5].Width = 60;
        }

        private void ValidarBoton(string Info)
        {
            foreach (Control _button in panel1.Controls)
            {
                if (_button is Button && _button.Text == Info)
                {
                    _button.BackColor = Color.GreenYellow;
                    _button.ForeColor = System.Drawing.Color.Green;
                    _button.Focus();
                }

            }
            Info = "Btn" + Info;
            foreach (Control _button in panel2.Controls)
                if (_button is Button && _button.Name == Info)
                {
                    _button.BackColor = Color.GreenYellow;
                    _button.ForeColor = System.Drawing.Color.Green;
                    _button.Focus();
                }
            foreach (Control _button in panel3.Controls)
                if (_button is Button && _button.Name == Info)
                {
                    _button.BackColor = Color.GreenYellow;
                    _button.ForeColor = System.Drawing.Color.Green;
                    _button.Focus();
                }
            foreach (Control _button in panel5.Controls)
                if (_button is Button && _button.Name == Info)
                {
                    _button.BackColor = Color.GreenYellow;
                    _button.ForeColor = System.Drawing.Color.Green;
                    _button.Focus();
                }
        }

        private void Limpiar()
        {
            foreach (Control _button in panel1.Controls)
            {
                if (_button is Button)
                {
                    _button.BackColor = Color.Gainsboro;
                    _button.ForeColor = System.Drawing.Color.Black;
                }
            }
            foreach (Control _button in panel2.Controls)
            {
                if (_button is Button)
                {
                    _button.BackColor = Color.Gainsboro;
                    _button.ForeColor = System.Drawing.Color.Black;
                }
            }
            foreach (Control _button in panel3.Controls)
            {
                if (_button is Button)
                {
                    _button.BackColor = Color.Gainsboro;
                    _button.ForeColor = System.Drawing.Color.Black;
                }
            }
            foreach (Control _button in panel5.Controls)
            {
                if (_button is Button)
                {
                    _button.BackColor = Color.Gainsboro;
                    _button.ForeColor = System.Drawing.Color.Black;
                }
            }
        }

        private void CmbProd_SelectedIndexChanged(object sender, EventArgs e)
        {
            Limpiar();
            Info.Rows.Clear();
            DGDatos.DataSource = Info;
        }

        void Button_Click(Object sender, EventArgs e)
        {
            string Lugar = ((Button)sender).Text;
            if (Lugar.Length < 4)
                Lugar = ((Button)sender).Name.Substring(3); 
            Info2.Rows.Clear();
            foreach (DataRow Row in Prod.Select("UBICA LIKE '" + Lugar  + "%'"))
                Info2.Rows.Add(Row["Prod"],Row["Nombre"], Convert.ToDateTime(Row["FechaEla"]).ToShortDateString(), Row["FecCad"], Convert.ToInt16(Row["dias"]), Row["Existencia"], Row["Ubica"]);
            DGInfo.DataSource = Info2;
            //Formato();
            PanelDet.Top = 5;
            PanelDet.Left = 5;
            PanelDet.Width = 770;
            PanelDet.Height = 625;
            LblUbica.Text = "UBICACION: " + Lugar;
            PanelDet.Visible = true;

        }

        private void BtnHide_Click(object sender, EventArgs e)
        {
            PanelDet.Visible = false;
        }

        
    }
}
