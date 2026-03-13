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
    public partial class FrmUbicaManual : Form
    {
        SqlConnection thisConnecion = new SqlConnection(Utilerias.Class1.ConnectionString);
        public string MFol = "", MProd = "", MTar = "", MNom = "", MTip = "", Ubica = "";

        public FrmUbicaManual()
        {
            InitializeComponent();
        }

        private void FrmUbicaManual_Load(object sender, EventArgs e)
        {
            //string MUbi = (Ubica.Trim().Length == 4) ? Ubica.Trim() : Ubica.Substring(0, Ubica.Length - 1);
            //ValidarBoton(MUbi);
            LblProd.Text = MProd;
            LblNom.Text = MNom;
            LblRec.Text = "RECIBO: " + MFol + "  TARIMA: " + MTar;
            LblCant.Text = MTip;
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
            Btn1416.Click += new EventHandler(this.Button_Click);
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

        void Button_Click(Object sender, EventArgs e)
        {
            string Lugar = ((Button)sender).Text;
            if (Lugar.Length < 4)
                Lugar = ((Button)sender).Name.Substring(3);
            TxtUbica.Text = Lugar;

        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            string cadena = "";
            thisConnecion.Open();
            if (MTip.Trim() == "PTC")
                cadena = "UPDATE TB_DET_TRAZABILIDAD SET UBICACION = '" + TxtUbica.Text.Trim() + "' " +
                         "WHERE RECIBO = '" + MFol + "' AND PROD_CLAVE = '" + MProd + "' AND TARIMA = '" + MTar + "' AND TIPO = 'PTC'";
            else
                cadena = "UPDATE TB_DET_ETI_FINAL SET UBICACION = '" + TxtUbica.Text.Trim() + "' " +
                         "WHERE FOLIO = '" + MFol + "' AND CVE_PROD = '" + MProd + "' AND TARIMA = '" + MTar + "'";
            SqlCommand cmd = new SqlCommand(cadena, thisConnecion);
            cmd.ExecuteNonQuery();
            MessageBox.Show("SE ACTUALIZARON LOS DATOS DE LA UBIACION!!", "AVIOS", MessageBoxButtons.OK, MessageBoxIcon.Information);
            BtnSave.Enabled = false;
            thisConnecion.Close();
        }
    }
}
