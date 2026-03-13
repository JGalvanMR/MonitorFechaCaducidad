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
    public partial class FrmConsDet : Form
    {
        SqlConnection thisConnecion = new SqlConnection(Utilerias.Class1.ConnectionString);
        DataTable Inven = new DataTable();
        public string login = "", Tipo = "";

        public FrmConsDet()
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
            LblHora.Text = "";
            if (Tipo == "PTP")
            {
                Cadena = "SELECT NUM_LOTE, HORA FROM TB_DET_ETI_FINAL WHERE FOLIO =  '" + Program.MyGlobal.PubRecibo + "' AND CVE_PROD = '" + Program.MyGlobal.PubProd + "' AND TARIMA = '" + Program.MyGlobal.PubTar + "'";
                ds = new DataSet();
                DataTable Tarima = new DataTable();
                da = new SqlDataAdapter(Cadena, thisConnecion);
                da.Fill(ds, "Tarima");
                Tarima = ds.Tables["Tarima"];

                foreach (DataRow Row in Tarima.Rows)
                {
                    LblHora.Text = "Hora: " + Row["Hora"].ToString() + " Fecha Cad: " + Row["num_lote"].ToString();
                }
            }
            else
            {
                Cadena = "SELECT A.FECHA_CAD, B.RPT_HORA FROM tb_det_trazabilidad A, TB_MSTR_RECEPCION_PT B WHERE RECIBO =  '" + Program.MyGlobal.PubRecibo + "' AND PROD_CLAVE = '" + 
                         Program.MyGlobal.PubProd + "' AND TARIMA = '" + Program.MyGlobal.PubTar + "' AND A.RECIBO = B.RPT_RECIBO";
                ds = new DataSet();
                DataTable Tarima = new DataTable();
                da = new SqlDataAdapter(Cadena, thisConnecion);
                da.Fill(ds, "Tarima");
                Tarima = ds.Tables["Tarima"];

                foreach (DataRow Row in Tarima.Rows)
                {
                    LblHora.Text = "Hora: " + Row["RPT_Hora"].ToString() + " Fecha Cad: " + Row["FECHA_CAD"].ToString();
                }
            }
            //string Cadena = "SELECT EMB_FOLIO, CAJAS, SECCION, TEMPE, FEC_CAD, FECHACAP, OPCAP FROM TB_DET_EMBARQUE WHERE NO_LOTE =  '" + Program.MyGlobal.PubRecibo + "' AND PROD_CLAVE = '" + Program.MyGlobal.PubProd + "' AND TARIMA = '" + Program.MyGlobal.PubTar + "'  ORDER BY FECHACAP ";
            Cadena = "SELECT EMB_FOLIO, ESTATUS, CAJAS, NOM_CAPSPLIT, TARIMA, FECHA, MESCAD, DIACAD FROM TB_DET_SPLIT WHERE NO_LOTE =  '" + Program.MyGlobal.PubRecibo + "' AND PROD_CLAVE = '" + Program.MyGlobal.PubProd + "' AND PARSE(TARINI AS INTEGER) = '" + Program.MyGlobal.PubTar + "'";
            ds = new DataSet();
            DataTable Split = new DataTable();
            da = new SqlDataAdapter(Cadena, thisConnecion);
            da.Fill(ds, "Split");
            Split = ds.Tables["Split"];
            Cadena = "SELECT EMB_FOLIO,CAJAS,SECCION,TEMP,FEC_CAD,FECHACAP,ESTATUS,PROD_CLAVE,TARIMA,RECIBO FROM TB_DET_EMBARQUE WHERE RECIBO =  '" + Program.MyGlobal.PubRecibo + "' AND PROD_CLAVE = '" + Program.MyGlobal.PubProd + "' AND TARIMA = '" + Program.MyGlobal.PubTar + "'";
            ds = new DataSet();
            DataTable Info = new DataTable();
            da = new SqlDataAdapter(Cadena, thisConnecion);
            da.Fill(ds, "Info");
            Info = ds.Tables["Info"];
            Cadena = "SELECT C.orde_fecha, C.orde_responsable, C.orde_autorizo, A.orde_folio, B.pode_cant, C.orde_observaciones,C.orde_estatus FROM tb_det_prod_ode A, tb_det_prod_tar B, tb_mstr_ordenes_reempaque C " +
                     "WHERE  A.RMP_RECIBO = " + Program.MyGlobal.PubRecibo + " AND A.PROD_CLAVE = '" + Program.MyGlobal.PubProd + "' AND A.orde_folio = B.orde_folio AND B.tarima = " + Program.MyGlobal.PubTar + 
                     " AND A.orde_folio = C.orde_folio ORDER BY A.orde_folio,B.tarima ";
            ds = new DataSet();
            da = new SqlDataAdapter(Cadena, thisConnecion);
            da.Fill(ds, "Reem");
            DataTable Reem = ds.Tables["Reem"];
            Cadena = "SELECT A.rpt_recibo, A.RPT_FECHA, C.PROV_NOMBRE, B.CAJAS, B.TARIMA, A.RPT_OBSERVACIONES, RPT_PESADOR, RPT_EVALUADOR " +
                    " FROM tb_mstr_recepcion_pt A, tb_det_devoluciones B, TB_CAT_PROVEEDOR C " +
                     "WHERE A.rpt_recibo = B.rpt_recibo_nuevo AND A.prov_clave = c.prov_clave AND B.prod_clave = '" + Program.MyGlobal.PubProd + "' AND B.rpt_recibo_anterior = '" + Program.MyGlobal.PubRecibo + "'" +
                     " AND B.TARIMA =  " + Program.MyGlobal.PubTar;
            ds = new DataSet();
            da = new SqlDataAdapter(Cadena, thisConnecion);
            da.Fill(ds, "Dev");
            DataTable Dev = ds.Tables["Dev"];
            Cadena = "SELECT A.merma_folio, A.merma_fecha, c.cnte_nombre, b.cantidad, B.tarima, A.merma_observacion, A.merma_aut_merma " +
                            "FROM tb_mstr_merma A, tb_det_merma_tarima B, tb_cat_cliente C " +
                            " WHERE B.recibo = '" + Program.MyGlobal.PubRecibo + "' AND B.prod_clave = '" + Program.MyGlobal.PubProd + "' AND A.merma_estatus = 'A' AND B.TARIMA =  " + Program.MyGlobal.PubTar + 
                            " AND A.merma_folio = b.folio_merma AND A.cnte_clave = c.cnte_clave ";
            ds = new DataSet();
            da = new SqlDataAdapter(Cadena, thisConnecion);
            da.Fill(ds, "Mer");
            DataTable Mer = ds.Tables["Mer"];
            foreach (DataRow Row in Info.Rows)
            {
                string Spl = "", mres = "";
                foreach (DataRow row in Split.Select("EMB_FOLIO = '" + Row["EMB_FOLIO"].ToString() + "'"))
                {
                    Spl = row["ESTATUS"].ToString();
                    string Surtido = (row["ESTATUS"].ToString() == "S") ? "S" : (row["ESTATUS"].ToString() == "C") ? "C" : "";
                    mres = row["NOM_CAPSPLIT"].ToString();
                    if (Surtido == "")
                      Inven.Rows.Add(row["EMB_FOLIO"].ToString(), row["CAJAS"].ToString(), row["TARIMA"].ToString(), "", "S/SURTIR", row["FECHA"].ToString(), "S", row["ESTATUS"].ToString(), mres);
                }
                if (Spl == "")
                {
                    Cadena = "SELECT A.Responsable FROM tb_mstr_trailer A, tb_mstr_embarque B WHERE B.EMB_FOLIO = '" + Row["emb_folio"].ToString() + "' AND B.no_trailer = A.no_trailer AND SUBSTRING(B.HORA_TRAILER,1,10) = SUBSTRING(A.HORA_TRAILER,1,10)";
                    SqlCommand cmd;
                    cmd = new SqlCommand(Cadena);
                    cmd.Connection = thisConnecion;
                    SqlDataReader datos;
                    datos = cmd.ExecuteReader();
                    while (datos.Read())
                    {
                        mres = datos["Responsable"].ToString();
                    }
                }
                Inven.Rows.Add(Row["EMB_FOLIO"].ToString(), Row["CAJAS"].ToString(), Row["SECCION"].ToString(), Row["TEMP"].ToString(), Row["FEC_CAD"].ToString(), Row["FECHACAP"].ToString(), Spl, Row["ESTATUS"].ToString(), mres);
            }
            foreach (DataRow Row in Split.Rows)
            {
                string Hay = "F";
                foreach (DataRow row in Info.Select("EMB_FOLIO = '" + Row["EMB_FOLIO"].ToString() + "'"))
                {
                    Hay = "T";
                    break;
                }
                if (Hay == "F")
                //emb_folio, prod_clave, emb_tipo, no_lote, cajas, tarima, nom_prod, tipo_rec, estatus, LUGAR, TARINI, TARFIN, DIACAD, MESCAD, FECHA, HORA, NOM_CAPSPLIT, XCAJA
                    Inven.Rows.Add(Row["EMB_FOLIO"].ToString(), Row["CAJAS"].ToString(), Row["tarima"].ToString(), '0', Row["MESCAD"].ToString() + Row["DIACAD"].ToString(), Row["FECHA"].ToString(), Row["tarima"].ToString(), Row["ESTATUS"].ToString(), Row["NOM_CAPSPLIT"].ToString()); //"X SUR"
            }
            foreach (DataRow Row in Reem.Rows)
            {
                Inven.Rows.Add(Row["orde_FOLIO"].ToString(), Row["pode_cant"].ToString(), "", '0', Row["orde_responsable"].ToString(), Row["orde_fecha"].ToString(), "Rem", Row["orde_estatus"].ToString(), Row["orde_observaciones"].ToString());
            }
            Cadena = "SELECT A.merma_folio, A.merma_fecha, c.cnte_nombre, b.cantidad, B.tarima, A.merma_observacion, A.merma_aut_merma " +
                            "FROM tb_mstr_merma A, tb_det_merma_tarima B, tb_cat_cliente C " +
                            " WHERE B.recibo = '" + Program.MyGlobal.PubRecibo + "' AND B.prod_clave = '" + Program.MyGlobal.PubProd + "' AND A.merma_estatus = 'A' AND A.merma_folio = b.folio_merma AND A.cnte_clave = c.cnte_clave ";
            DataSet ds1 = new DataSet();
            SqlDataAdapter da1 = new SqlDataAdapter(Cadena, thisConnecion);
            da1.Fill(ds1, "Merma");
            DataTable Merma = ds1.Tables["Merma"];
            foreach (DataRow Row1 in Merma.Rows)
            {
                string Obs = "", Obs1 = "";
                if (Row1["merma_observacion"].ToString().Trim().Length > 13)
                {
                    Obs = (Row1["merma_observacion"].ToString().Trim().Substring(0, 14)).ToUpper();
                    Obs1 = (Row1["merma_observacion"].ToString().Trim().Substring(14, Row1["merma_observacion"].ToString().Trim().Length - 14)).ToUpper();
                }
                if (Row1["merma_observacion"].ToString().Trim().Length <= 14)
                    Obs = Row1["merma_observacion"].ToString().Trim().Substring(0, Row1["merma_observacion"].ToString().Trim().Length - 1);
                Inven.Rows.Add(Row1["MERMA_FOLIO"], Convert.ToInt32(Row1["CANTIDAD"]), "Merma", '0', Row1["merma_observacion"], Row1["MERMA_FECHA"], "Mer", "A", Row1["merma_aut_merma"]);
            }








            foreach(DataRow Row in Dev.Rows)
                Inven.Rows.Add(Row["rpt_recibo"].ToString(), Row["cajas"].ToString(), "", '0', Row["rpt_evaluador"].ToString(), Row["rpt_fecha"].ToString(), "Dev", "", Row["rpt_observaciones"].ToString());
            DGDatos.DataSource = Inven;
            thisConnecion.Close();
            Formato();

        }

        private void CreaTable()
        {
            Inven.Columns.Add("EmbFolio", typeof(string));
            Inven.Columns.Add("Cajas", typeof(string)); //int
            Inven.Columns.Add("Seccion", typeof(string));
            Inven.Columns.Add("Tempe", typeof(string));
            Inven.Columns.Add("Fec_Cad", typeof(string));
            Inven.Columns.Add("FechaCap", typeof(string));
            Inven.Columns.Add("Split", typeof(string));
            Inven.Columns.Add("Status", typeof(string));
            Inven.Columns.Add("Respon", typeof(string));
        }

        private void Formato()
        {
            DGDatos.Columns[0].Width = 70;
            DGDatos.Columns[1].Width = 45;
            DGDatos.Columns[2].Width = 45;
            DGDatos.Columns[3].Width = 45;
            DGDatos.Columns[4].Width = 100;
            DGDatos.Columns[5].Width = 140;
            DGDatos.Columns[6].Width = 35;
            DGDatos.Columns[7].Width = 35;
            DGDatos.Columns[8].Width = 160;
        }
    }
}
