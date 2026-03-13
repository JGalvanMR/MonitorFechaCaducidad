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
    public partial class FrmLocaliza : Form
    {
        SqlConnection thisConnecion = new SqlConnection(Utilerias.Class1.ConnectionString);
        public string MFol = "", MProd = "", MTar = "", MNom = "", MExis = "", Ubica = "";
        //public DataTable Prod = new DataTable();

        public FrmLocaliza()
        {
            InitializeComponent();
        }

        private void FrmLocaliza_Load(object sender, EventArgs e)
        {
            string MUbi = (Ubica.Trim().Length == 4) ? Ubica.Trim() : Ubica.Substring(0, Ubica.Length - 1);
            ValidarBoton(MUbi);
            LblProd.Text = MProd + " " + MNom;
            LblRec.Text = "RECIBO: " + MFol + "  TARIMA: " + MTar;
            LblCant.Text = MExis;
            string Cadena = "SELECT ClaveTarima, FechaMov, Posicion, Usuario FROM TB_DET_UBICACION WHERE Prod_Clave =  '" + MProd + "' AND Folio = '" + MFol + "' AND Tarima = '" + MTar + "' ORDER BY FechaMov DESC";
            DataSet ds = new DataSet();
            DataTable Info = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(Cadena, thisConnecion);
            da.Fill(ds, "Info");
            Info = ds.Tables["Info"];
            DGDatos.DataSource = Info;
            Formato();
            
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

        private void Formato()
        {
            DGDatos.Columns[0].Width = 150;
            DGDatos.Columns[1].Width = 135;
            DGDatos.Columns[2].Width = 80;
            DGDatos.Columns[3].Width = 80;
            DGDatos.Columns[0].HeaderText = "CLAVE TARIMA";
            DGDatos.Columns[1].HeaderText = "FECHA MOVIMIENTO";
            DGDatos.Columns[2].HeaderText = "UBICACION";
            DGDatos.Columns[3].HeaderText = "ACOMODO";
            DGDatos.Columns[0].Visible = false;
        }

       
       
   
    }
}
