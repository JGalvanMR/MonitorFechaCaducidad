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
    public partial class FrmConsDetpresplit : Form
    {
        SqlConnection thisConnecion = new SqlConnection(Utilerias.Class1.ConnectionString);
        DataTable Inven = new DataTable();
        public string login = "", Tipo = "";

        public FrmConsDetpresplit()
        {
            InitializeComponent();
            string ruta = @"C:\SisGabWeb\fondo_formularios.jpg";
            this.BackgroundImage = System.Drawing.Bitmap.FromFile(ruta);
            CreaTable();
        }

        private void FrmConsDet_Load(object sender, EventArgs e)
        {
            LblProd.Text = Program.MyGlobal.PubProd + " " + Program.MyGlobal.PubNom;
            if (login == "PRODUCCION")
               LblRec.Text = "RECIBO: " + "  TARIMA: " + Program.MyGlobal.PubTar;
            else
                LblRec.Text = "RECIBO: " + Program.MyGlobal.PubRecibo + "  TARIMA: " + Program.MyGlobal.PubTar;
            LblCant.Text = Program.MyGlobal.PubCadena;
            thisConnecion.Open();
            string Cadena = "";
            DataSet ds;
            SqlDataAdapter da;
            Cadena = "SELECT * from Tb_Det_Etiqueta_Presplit WHERE Eti_Recibo = '" + Program.MyGlobal.PubRecibo + "' AND Eti_Producto = '" + Program.MyGlobal.PubProd + "' AND Eti_TarIni = '" + Program.MyGlobal.PubTar + "' and eSTATUS = 'A'";
            ds = new DataSet();
            da = new SqlDataAdapter(Cadena, thisConnecion);
            da.Fill(ds, "Info");
            DataTable Info = ds.Tables["Info"];
            foreach (DataRow Row in Info.Rows)
            {
                Inven.Rows.Add(Row["fecha_cap"].ToString(), Row["Eti_Caja"].ToString(), Row["version"].ToString(), Row["Imei"].ToString(), Row["Split"].ToString());
            }
            DGDatos.DataSource = Inven;
            thisConnecion.Close();
            Formato();

        }

        private void CreaTable()
        {
            Inven.Columns.Add("FechaCap", typeof(string));
            Inven.Columns.Add("NoCaja", typeof(string)); //int
            Inven.Columns.Add("Version", typeof(string));
            Inven.Columns.Add("Imei", typeof(string));
            Inven.Columns.Add("NoPreSplit", typeof(string));
        }

        private void Formato()
        {
            DGDatos.Columns[0].Width = 150;
            DGDatos.Columns[1].Width = 50;
            DGDatos.Columns[2].Width = 50;
            DGDatos.Columns[3].Width = 50;
            DGDatos.Columns[4].Width = 50;
        }
    }
}
