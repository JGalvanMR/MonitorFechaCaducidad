using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;

using Excel = Microsoft.Office.Interop.Excel;
using System.IO;
using System.Diagnostics;


namespace MonitorFechaCaducidad
{
    public partial class Form1 : Form
    {
        //SqlConnection thisConnecion = new SqlConnection(Program.ConnectionString);
        SqlConnection thisConnecion = new SqlConnection(Utilerias.Class1.ConnectionString);
        DataTable Inven = new DataTable();
        DataTable Inven2 = new DataTable();
        DataTable Teorico = new DataTable();
        DataTable Semanas = new DataTable();
        DataTable Surtido = new DataTable();
        DataTable TempPresplit = new DataTable();
        DataTable PesoProd = new DataTable();
        DataTable DBInven = new DataTable();
        FrmMensaje Form = new FrmMensaje();
        int Segundo = 0;
        string user = "";

        public int autorizacion = 0;

        public Form1()
        {
            InitializeComponent();
            Form.Show();
            //Form.Refresh();
            string ruta = @"C:\SisGabWeb\fondo_formularios.jpg";
            this.BackgroundImage = System.Drawing.Bitmap.FromFile(ruta);

            thisConnecion.Open();
            string Cadena = "SELECT a.prod_clave, a.prod_nombre, a.prod_presentacion, B.env_peso " +
                     "FROM tb_cat_producto A, tb_cat_envases B " +
                     "WHERE A.prod_presentacion = b.env_clave ";

            DataSet ds = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter(Cadena, thisConnecion);
            ds = new DataSet();
            da = new SqlDataAdapter(Cadena, thisConnecion);
            da.Fill(ds, "PesoProd");
            PesoProd = ds.Tables["PesoProd"];
            thisConnecion.Close();
        }


        private void Genera()
        {
            int totalubicado = 0;
            int totaltarimas = 0;
            int totalAgui = 0;
            int totalAjo = 0;
            int totalCanPro = 0;

            Inven.Rows.Clear();
            if (DGDatos.Columns.Count > 0)
            {
                DGDatos.Columns.RemoveAt(DGDatos.Columns.Count - 1);
            }
            thisConnecion.Open();

            string Cadenafecha = "SELECT TOP (1) invpt_fecha, invpt_hora FROM tb_mstr_fechainvfisico ORDER BY invpt_fecha DESC";
            SqlCommand cmnd2 = thisConnecion.CreateCommand();
            cmnd2.CommandText = Cadenafecha;
            SqlDataReader Ped;
            DateTime Mrec = Convert.ToDateTime(cmnd2.ExecuteScalar());

            label4.Text = "CORTE: " + Mrec.ToString("dd-MM-yyyy HH:mm:ss.fff");

            DataSet ds = new DataSet();
            DataTable Info = new DataTable();
            string Cadena = "SELECT RECIBO,PROD_CLAVE, TARIMA, SUM(CAJAS) as CAJAS FROM tb_det_embarque " +
                            " WHERE DATeCAPTURA >= '" + Mrec.ToString("dd-MM-yyyy HH:mm:ss.fff") + "' AND Estatus = 'A'  GROUP BY PROD_CLAVE,RECIBO, TARIMA" +
                            " ORDER BY PROD_CLAVE,RECIBO, TARIMA";
            ds = new DataSet();
            Info = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(Cadena, thisConnecion);
            da.Fill(ds, "Surtido");
            Surtido = ds.Tables["Surtido"];
            Cadena = "SELECT PROD_CLAVE, SUM(CAJAS) AS CAJAS FROM tb_det_split WHERE estatus = 'A' GROUP BY prod_clave ORDER BY prod_clave";
            ds = new DataSet();
            Info = new DataTable();
            da = new SqlDataAdapter(Cadena, thisConnecion);
            da.Fill(ds, "SPLIT");
            DataTable SPLIT = ds.Tables["SPLIT"];
            Cadena = "SELECT  PROD_CLAVE,SUM(ETIQUETA) AS CAJAS FROM TB_DET_TRAZABILIDAD WHERE PTI_FECHA =  '" + System.DateTime.Now.ToShortDateString() + "' AND tipo = 'PTC'" +
                     " GROUP BY PROD_CLAVE ORDER BY PROD_CLAVE ";
            ds = new DataSet();
            DataTable PTC = new DataTable();
            da = new SqlDataAdapter(Cadena, thisConnecion);
            da.Fill(ds, "PTC");
            PTC = ds.Tables["PTC"];
            //string Cadena = "SELECT PROD_NOMBRE, RECIBO, TARIMA, PTI_FECHA, LOTE, FECHA_CAD, ETIQUETA, SURTIDO, PROD_CLAVE FROM TB_DET_TRAZABILIDAD WHERE PTI_ESTATUS_SUR =  ' ' AND TIPO = 'PTC'  ORDER BY PROD_NOMBRE,RECIBO,PTI_CLAVE ";
            /*Cadena = "SELECT C.PROD_NOMBRE, A.RECIBO, A.TARIMA, A.PTI_FECHA, A.LOTE, A.FECHA_CAD, A.ETIQUETA, A.SURTIDO, A.PROD_CLAVE, A.UBICACION " +
                            " FROM TB_DET_TRAZABILIDAD A, tb_mstr_recepcion_pt B, tb_cat_producto C " +
                            " WHERE A.PTI_ESTATUS_SUR =  ' ' AND A.TIPO = 'PTC'  AND A.recibo = B.rpt_recibo AND A.PROD_CLAVE = C.PROD_CLAVE AND B.rpt_estatus = ' ' AND (B.rpt_tipo != 'TR' OR (B.rpt_tipo = 'TR' AND B.RPT_INVENTARIO = 'S'))" +
                            " ORDER BY PROD_NOMBRE,RECIBO,PTI_CLAVE ";*/

            Cadena = "SELECT C.PROD_NOMBRE, A.RECIBO, A.TARIMA, A.PTI_FECHA, A.LOTE, A.FECHA_CAD, A.ETIQUETA, A.SURTIDO, A.PROD_CLAVE, A.UBICACION, AA.*, AB.ENV_PESO, AC.RPT_FECHA, A.preautorizado  FROM TB_DET_TRAZABILIDAD A, " +
                     "tb_mstr_recepcion_pt B, tb_cat_producto C, tb_det_recepcion_pt AA, tb_cat_envases AB, TB_MSTR_RECEPCION_PT AC  WHERE (AA.rptd_estatus != 'C' OR AA.rptd_estatus IS NULL) AND  AA.RPT_RECIBO = A.RECIBO AND " +
                     "AA.PROD_CLAVE = A.prod_clave AND C.PROD_PRESENTACION = AB.ENV_CLAVE AND AA.RPT_RECIBO = AC.RPT_RECIBO AND A.PTI_ESTATUS_SUR =  ' ' AND A.TIPO = 'PTC'  AND A.recibo = B.rpt_recibo AND AA.rptd_cantidad > 0" +
                     "and A.PROD_CLAVE = C.PROD_CLAVE AND B.rpt_estatus = ' ' AND (B.rpt_tipo != 'TR' OR (B.rpt_tipo = 'TR' AND B.RPT_INVENTARIO = 'S')) ORDER BY PROD_NOMBRE,RECIBO,PTI_CLAVE ";

            //Cadena = "SELECT A.emb_folio, A.emb_tipo,  A.no_trailer, A.hora_trailer, A.emb_obs, B.prod_clave, ISNULL(SUM(B.cajas), 0) AS CAJAS, C.Responsable,A.HORA_FIN  FROM tb_mstr_embarque A JOIN tb_det_pedidos P ON P.pdn_folio = CAST(A.emb_folio AS INT) AND A.emb_tipo = P.pdn_tipo LEFT JOIN tb_det_embarque B ON A.emb_folio = B.emb_folio AND A.emb_tipo = B.emb_tipo AND B.ESTATUS != 'C' AND B.cajas > 0, tb_mstr_trailer C    WHERE A.fecha_cap >= '14/01/2023' and a.Fecha_cap <= '16/01/2023' AND C.GUARDAR = 'S'  AND A.NO_TRAILER = C.no_trailer AND A.HORA_TRAILER = C.HORA_TRAILER  GROUP BY A.emb_folio, A.emb_tipo,  A.no_trailer, A.hora_trailer, A.emb_obs, B.prod_clave, C.Responsable,A.HORA_FIN  ORDER BY emb_folio";
            ds = new DataSet();
            Info = new DataTable();
            da = new SqlDataAdapter(Cadena, thisConnecion);
            da.Fill(ds, "Info");
            Info = ds.Tables["Info"];

            Cadena = "SELECT Eti_Recibo,Eti_Producto, Eti_TarIni, COUNT(Eti_Caja) as CAJAS FROM Tb_Det_Etiqueta_Presplit  WHERE Fecha = '" + System.DateTime.Now.ToShortDateString() + "' AND Estatus = 'A'  GROUP BY Eti_Producto,Eti_Recibo, Eti_TarIni ORDER BY Eti_Producto, Eti_Recibo, Eti_TarIni";
            ds = new DataSet();
            TempPresplit = new DataTable();
            da = new SqlDataAdapter(Cadena, thisConnecion);
            da.Fill(ds, "TempPresplit");
            TempPresplit = ds.Tables["TempPresplit"];

            Cadena = "SELECT prod_clave, inv_teorico, inv_fisico " +
                     "FROM tb_mstr_inventario_fisico " +
                     "WHERE invpt_fecha = '" + System.DateTime.Now.ToShortDateString() + "' ORDER BY PROD_CLAVE ";
            ds = new DataSet();
            da = new SqlDataAdapter(Cadena, thisConnecion);
            da.Fill(ds, "Teo");
            Teorico = ds.Tables["Teo"];
            //dataGridView2.DataSource = Inven ;
            string Mnom = "", Nprod = "";
            int INI = 1, totp = 0, totg = 0, tott = 0;
            Int32 Teo = 0, Fisi = 0, Surti = 0;

            Int32 TotInfo = Info.Rows.Count;
            foreach (DataRow row in Info.Rows)
            {

                //#region Calculo de Ubicaciones
                //if (row["UBICACION"].ToString().Trim().Length > 0 && row["UBICACION"].ToString().Trim() != "AGUI")
                //{
                //    totalubicado++;
                //    if (row["PROD_NOMBRE"].ToString().ToUpper().Trim().Contains("CANAS") || row["PROD_NOMBRE"].ToString().Contains("CAJON"))
                //        totalubicado--;
                //    if (row["PROD_NOMBRE"].ToString().ToUpper().Trim().Contains("AJO"))
                //        if (!row["PROD_NOMBRE"].ToString().ToUpper().Trim().Contains("AJO PELADO"))
                //            totalubicado--;
                //}

                //if (row["UBICACION"].ToString().Trim() != "AGUI")
                //{
                //    totaltarimas++;
                //}

                //if (row["PROD_NOMBRE"].ToString().ToUpper().Trim().Contains("CANAS") || row["PROD_NOMBRE"].ToString().Contains("CAJON"))
                //    totaltarimas--;
                //if (row["PROD_NOMBRE"].ToString().ToUpper().Trim().Contains("AJO"))
                //    if (!row["PROD_NOMBRE"].ToString().ToUpper().Trim().Contains("AJO PELADO"))
                //        totaltarimas--;
                //#endregion
                #region Calculo de Ubicaciones x Concepto
                //if (row["UBICACION"].ToString().Trim().Length > 0)
                //    totalubicado++;
                //if (row["UBICACION"].ToString().Trim() == "AGUI")
                //    totalAgui++;
                //if (row["PROD_NOMBRE"].ToString().ToUpper().Trim().Contains("CANAS") || row["PROD_NOMBRE"].ToString().Contains("PROCESO"))
                //    totalCanPro++;
                //if (row["PROD_NOMBRE"].ToString().ToUpper().Trim().Contains("AJO"))
                //if (!row["PROD_NOMBRE"].ToString().ToUpper().Trim().Contains("AJO PELADO"))
                //if (row["PROD_NOMBRE"].ToString().ToUpper().Trim().Contains("AJO PELADO"))
                //  totalAjo++;
                //totalubicado--;
                if (row["UBICACION"].ToString().Trim() == "AGUI" || row["PROD_NOMBRE"].ToString().ToUpper().Trim().Contains("CANAS") || row["PROD_NOMBRE"].ToString().Contains("PROCESO") || row["PROD_NOMBRE"].ToString().ToUpper().Trim().Contains("AJO"))
                    totalAjo++;
                else
                {
                    totaltarimas++;
                    if (row["UBICACION"].ToString().Trim().Length > 0)
                        totalubicado++;
                }
                #endregion
                //#region Nuevo Calculo de Ubicaciones
                //if (row["UBICACION"].ToString().Trim().Length > 0)
                //    totalubicado++;
                //totaltarimas++; 
                //#endregion

                if (INI == 1)
                {
                    Mnom = row["PROD_NOMBRE"].ToString();
                    Nprod = row["prod_clave"].ToString();
                    //Inven.Rows.Add(Mnom, "", "", "", "", 0, 0, 0, 1, Mnom, Nprod, ""); se bloqueo el 8 de abril 2017 original
                    Inven.Rows.Add(Mnom, "", "", Mnom, "", 0, 0, 0, 1, Mnom, Nprod, "");
                    INI = 0;
                }

                //if (Mnom == "TOMATE ORGANICO MR.LUCKY CHERRY 12/10 OZ          ")
                //{ 
                //}

                string fol = row["RECIBO"].ToString();
                if (Mnom != row["PROD_NOMBRE"].ToString())
                {
                    Teo = 0; Fisi = 0; Surti = 0;
                    foreach (DataRow Row in Teorico.Select("PROD_CLAVE = '" + Nprod + "'"))
                    {
                        Teo = Convert.ToInt32(Row["INV_TEORICO"]);
                        Fisi = Convert.ToInt32(Row["INV_FISICO"]);
                    }
                    foreach (DataRow Row in Surtido.Select("prod_clave = '" + Nprod + "'"))
                    {
                        Surti = Surti + Convert.ToInt32(Row["Cajas"]);
                    }
                    foreach (DataRow Row in SPLIT.Select("prod_clave = '" + Nprod + "'"))
                    {
                        Surti = Surti + Convert.ToInt32(Row["cajas"]);
                    }
                    foreach (DataRow Row in PTC.Select("Prod_CLAVE = '" + Nprod + "'"))
                    {
                        tott = Convert.ToInt32(Row["Cajas"]);
                    }
                    //Inven.Rows.Add("TOTAL " + Mnom, "", "Teorico:", (Teo + tott).ToString(), "", Fisi + tott, 0, totp, 3, Mnom, Nprod, "", "99991231"); se bloqueo el 8 de abril 2017 original
                    Inven.Rows.Add("TOTAL " + Mnom, "", "", "TOTAL " + Nprod + " " + Mnom, "", (Teo + tott - Surti).ToString(), Fisi + tott - Surti, totp, 3, Mnom, Nprod, "", "99991231");
                    Nprod = row["prod_clave"].ToString();
                    Mnom = row["PROD_NOMBRE"].ToString();
                    //Inven.Rows.Add(Mnom, "", "", Mnom, "", 0, 0, 0, 1, Mnom, Nprod, ""); se bloqueo el 8 de abril 2017 original
                    Inven.Rows.Add(Mnom, "", "", "", "", 0, 0, 0, 1, Mnom, Nprod, "");
                    totp = 0; tott = 0;
                }

                totp = totp + (Convert.ToInt32(row["ETIQUETA"]) - Convert.ToInt32(row["SURTIDO"]));
                totg = totg + (Convert.ToInt32(row["ETIQUETA"]) - Convert.ToInt32(row["SURTIDO"]));
                //if (Convert.ToDateTime(row["PTI_FECHA"]).ToShortDateString() == System.DateTime.Now.ToShortDateString())
                //    tott = tott + (Convert.ToInt32(row["ETIQUETA"])); // - Convert.ToInt32(row["SURTIDO"]));
                TimeSpan Mdias = TimeSpan.Zero;
                DateTime FecCad = Convert.ToDateTime(row["PTI_FECHA"]);
                string Ubica = Convert.ToString(row["ubicacion"]);
                if (row["FECHA_CAD"].ToString().Trim().Length > 0)
                {
                    Mdias = Convert.ToDateTime(row["FECHA_CAD"]) - System.DateTime.Now.AddDays(-1);
                    FecCad = Convert.ToDateTime(row["FECHA_CAD"]);
                }
                else
                {
                    if (Mnom.Contains("BETABEL"))
                        FecCad = FecCad.AddDays(60);
                    else
                        if (Mnom.Contains("AJO"))
                        FecCad = FecCad.AddDays(180);
                    else
                            if (Mnom.Contains("ADEREZO") || Mnom.Contains("VINAGRETA") || Mnom.Contains("QUESO"))
                        FecCad = FecCad.AddDays(90);
                    else
                        FecCad = FecCad.AddDays(14);
                    Mdias = FecCad - System.DateTime.Now.AddDays(-1);
                }

                int SURTISPRESPLIT = 0;
                foreach (DataRow Row in TempPresplit.Select("Eti_Recibo = '" + row["RECIBO"].ToString().Trim() + "' AND Eti_Producto = '" + Nprod.Trim() + "' AND Eti_TarIni = '" + row["TARIMA"].ToString().Trim() + "' "))
                {
                    SURTISPRESPLIT = Convert.ToInt32(Row["CAJAS"]);
                }


                string MNewFec = (row["FECHA_CAD"].ToString().Trim().Length > 0) ? Convert.ToDateTime(row["FECHA_CAD"]).ToString("yyyyMMdd") : FecCad.ToString("yyyyMMdd");

                decimal mKilos = 0;

                mKilos = mKilos + ((Convert.ToDecimal(row["rptd_peso_bruto"]) - Convert.ToDecimal(row["rptd_tara"])) / Convert.ToDecimal(row["rptd_cantidad"])) * Convert.ToDecimal(Convert.ToInt32(row["ETIQUETA"]) - Convert.ToInt32(row["SURTIDO"]));
                DateTime mF = DateTime.Now;  //Convert.ToDateTime(Program.MyGlobal.PubFecEmb);
                if (Convert.ToString(row["PROD_CLAVE"]) == "02002ML00" || Convert.ToString(row["PROD_CLAVE"]) == "02002BROFR" || Convert.ToString(row["PROD_CLAVE"]) == "02BRCO2025")
                    mKilos = mKilos + (Fn_PesoHielo(Convert.ToDecimal(8.5), Convert.ToDateTime(row["RPT_FECHA"]), mF) * Convert.ToInt32(row["ETIQUETA"]) - Convert.ToInt32(row["SURTIDO"]));
                if (row["PROD_CLAVE"].ToString() == "02002BRHEB")
                    mKilos = mKilos + Fn_PesoHielo(Convert.ToDecimal(4), Convert.ToDateTime(row["RPT_FECHA"]), mF);


                mKilos = decimal.Round(mKilos, 2);

                string pesoestimado = mKilos.ToString();

                if (mKilos.ToString().Contains(".") == false)
                {
                    pesoestimado = pesoestimado + ".00";
                }

                //decimal pesoestimado = Fn_PesoXRecibo(row["RECIBO"].ToString(), Nprod.Trim(), "PTC", Convert.ToInt32(row["ETIQUETA"]) - Convert.ToInt32(row["SURTIDO"]));

                if ((Convert.ToInt32(row["ETIQUETA"]) - Convert.ToInt32(row["SURTIDO"]) > 0))
                {
                    Inven.Rows.Add(row["RECIBO"].ToString() + "-" + row["TARIMA"].ToString().Trim(), row["PTI_FECHA"].ToString(), row["LOTE"].ToString(), (row["FECHA_CAD"].ToString().Trim().Length > 0) ? row["FECHA_CAD"] : FecCad.ToShortDateString(), "", Mdias.Days, row["ETIQUETA"], (Convert.ToInt32(row["ETIQUETA"]) - Convert.ToInt32(row["SURTIDO"])), 2, Mnom, row["PROD_CLAVE"], "PTC", MNewFec, Ubica, row["TARIMA"].ToString().Trim(), SURTISPRESPLIT, pesoestimado, row["preautorizado"].ToString().Trim());
                }

            }
            Teo = 0; Fisi = 0; Surti = 0;
            foreach (DataRow Row in Teorico.Select("PROD_CLAVE = '" + Nprod + "'"))
            {
                Teo = Convert.ToInt32(Row["INV_TEORICO"]);
                Fisi = Convert.ToInt32(Row["INV_FISICO"]);
            }
            foreach (DataRow Row in Surtido.Select("prod_clave = '" + Nprod + "'"))
            {
                Surti = Surti + Convert.ToInt32(Row["Cajas"]);
            }
            foreach (DataRow Row in SPLIT.Select("prod_clave = '" + Nprod + "'"))
            {
                Surti = Surti + Convert.ToInt32(Row["cajas"]);
            }
            foreach (DataRow Row in PTC.Select("prod_clave = '" + Nprod + "'"))
            {
                tott = Convert.ToInt32(Row["Cajas"]);
            }
            //Inven.Rows.Add("TOTAL " + Mnom, "", "", "TOTAL " + Mnom, "", 0, 0, totp, 3, Mnom, Nprod, "", "99991231"); se bloqueo el 8 de abril 2017 original



            Inven.Rows.Add("TOTAL " + Mnom, "", "", "TOTAL " + Nprod + " " + Mnom, "", (Teo + tott - Surti).ToString(), Fisi + tott - Surti, totp, 3, Mnom, Nprod, "", "99991231");
            // RECIBOS DE PRODUCCION
            totp = 0;
            //totg = 0;
            tott = 0;
            INI = 1;//
            Cadena = "SELECT  B.CVE_PROD,SUM(B.NUM_CAJAS) AS CAJAS FROM TB_DET_ETI_FINAL B WHERE B.FECHA =  '" + System.DateTime.Now.ToShortDateString() + "'" +
                     " GROUP BY CVE_PROD ORDER BY CVE_PROD ";
            ds = new DataSet();
            DataTable PTP = new DataTable();
            da = new SqlDataAdapter(Cadena, thisConnecion);
            da.Fill(ds, "PTP");
            PTP = ds.Tables["PTP"];
            //Cadena = "SELECT A.PROD_NOMBRE, B.FOLIO, B.TARIMA, B.FECHA, B.NUM_LOTE, B.NUM_CAJAS, B.CAJAS_SUR, B.CVE_PROD, B.UBICACION, b.fechacad FROM TB_DET_ETI_FINAL B, TB_CAT_PRODUCTO A WHERE B.ESTATUS_SUR =  ' ' AND B.CVE_PROD = A.PROD_CLAVE AND B.ETIQUETA = 'S' ORDER BY A.PROD_NOMBRE,B.FOLIO,B.TARIMA ";
            Cadena = "SELECT A.PROD_NOMBRE, B.FOLIO, B.TARIMA, B.FECHA, B.NUM_LOTE, B.NUM_CAJAS, B.CAJAS_SUR, B.CVE_PROD, B.UBICACION, b.fechacad, " +
                      "AB.PROD_CLAVE, AC.PROD_NOMBRE, AB.PROD_PESO_VAR,AB.FODP_UNIDADES,AC.PROD_PRESENTACION,AD.ENV_PESO,AE.HRP_PESO_NETO,AE.HRP_NUM_UNIDADES, " +
                      "AE.hrp_fecha, B.preautorizado FROM TB_DET_ETI_FINAL B, TB_CAT_PRODUCTO A, TB_DET_FINAL_ODP AB, TB_CAT_PRODUCTO AC,tb_cat_envases AD, " +
                      "TB_HIST_RECEPCION AE  WHERE   AB.PROD_CLAVE = A.PROD_CLAVE AND AB.ORDP_FOLIO = B.FOLIO AND AB.PROD_CLAVE = AC.PROD_CLAVE AND " +
                      "AC.PROD_PRESENTACION = AD.ENV_CLAVE AND AB.ORDP_FOLIO = AE.hrp_recibo AND AB.PROD_CLAVE = AE.PROD_CLAVE AND B.ESTATUS_SUR =  ' ' AND " +
                      "B.NUM_CAJAS > 0 and AE.HRP_NUM_UNIDADES > 0 AND " +
                      "B.CVE_PROD = A.PROD_CLAVE AND B.ETIQUETA = 'S' AND AE.hrp_tipo_recepcion = 'PTP' ORDER BY A.PROD_NOMBRE,B.FOLIO,B.TARIMA ";
            ds = new DataSet();
            DataTable Info2 = new DataTable();
            da = new SqlDataAdapter(Cadena, thisConnecion);
            da.Fill(ds, "Info2");
            Info2 = ds.Tables["Info2"];
            //datos = cmd.ExecuteReader();
            //while (datos.Read())
            //{
            //    Var_LoteSem = datos["semana"].ToString() + "-" + OleFE.Value.ToString("ddd").ToUpper();
            //}
            //Var_LoteSem = (Var_LoteSem.Trim().Length > 0) ? Var_LoteSem.Substring(0, 5) : ""; 
            Int32 TotInfo2 = Info2.Rows.Count;
            foreach (DataRow row in Info2.Rows)
            {
                #region Calculo de Ubicaciones
                //if (row["UBICACION"].ToString().Trim().Length > 0 && row["UBICACION"].ToString().Trim() != "AGUI")
                //{
                //    totalubicado++;
                //    if (row["PROD_NOMBRE"].ToString().ToUpper().Trim().Contains("CANAS") || row["PROD_NOMBRE"].ToString().Contains("CAJON"))
                //        totalubicado--;
                //    if (row["PROD_NOMBRE"].ToString().ToUpper().Trim().Contains("AJO"))
                //        if (!row["PROD_NOMBRE"].ToString().ToUpper().Trim().Contains("AJO PELADO"))
                //            totalubicado--;
                //}

                //if (row["UBICACION"].ToString().Trim() != "AGUI")
                //{
                //    totaltarimas++;
                //}
                //if (row["PROD_NOMBRE"].ToString().ToUpper().Trim().Contains("CANASTILLA") || row["PROD_NOMBRE"].ToString().Contains("CAJON"))
                //    totaltarimas--;
                //if (row["PROD_NOMBRE"].ToString().ToUpper().Trim().Contains("AJO"))
                //    if (!row["PROD_NOMBRE"].ToString().ToUpper().Trim().Contains("AJO PELADO"))
                //        totaltarimas--;
                #endregion
                #region Calculo de Ubicaciones x Concepto
                //if (row["UBICACION"].ToString().Trim().Length > 0)
                //    totalubicado++;
                //if (row["UBICACION"].ToString().Trim() == "AGUI")
                //   totalAgui++;
                //if (row["PROD_NOMBRE"].ToString().ToUpper().Trim().Contains("CANAS") || row["PROD_NOMBRE"].ToString().Contains("CAJON") || row["PROD_NOMBRE"].ToString().ToUpper().Trim().Contains("PROCESO"))
                //   totalCanPro++;
                //if (row["PROD_NOMBRE"].ToString().ToUpper().Trim().Contains("AJO"))
                ////if (!row["PROD_NOMBRE"].ToString().ToUpper().Trim().Contains("AJO PELADO"))
                //// if (row["PROD_NOMBRE"].ToString().ToUpper().Trim().Contains("AJO PELADO"))
                //   totalAjo++;
                //if (row["UBICACION"].ToString().Trim() != "AGUI")
                //{
                if (row["UBICACION"].ToString().Trim() == "AGUI" || row["PROD_NOMBRE"].ToString().ToUpper().Trim().Contains("CANAS") || row["PROD_NOMBRE"].ToString().Contains("PROCESO") || row["PROD_NOMBRE"].ToString().ToUpper().Trim().Contains("AJO"))
                    totalAjo++;
                else
                {
                    totaltarimas++;
                    if (row["UBICACION"].ToString().Trim().Length > 0)
                        totalubicado++;
                }
                //}

                //if (row["PROD_NOMBRE"].ToString().ToUpper().Trim().Contains("CANAS") || row["PROD_NOMBRE"].ToString().Contains("CAJON"))
                //    totaltarimas--;
                //if (row["PROD_NOMBRE"].ToString().ToUpper().Trim().Contains("AJO"))
                //    if (!row["PROD_NOMBRE"].ToString().ToUpper().Trim().Contains("AJO PELADO"))
                //        totaltarimas--;
                #endregion
                //#region Nuevo Calculo de Ubicaciones
                //if (row["UBICACION"].ToString().Trim().Length > 0)
                //    totalubicado++;
                //totaltarimas++;
                //#endregion
                if (INI == 1)
                {
                    Mnom = row["PROD_NOMBRE"].ToString();
                    Nprod = row["cve_prod"].ToString();
                    Inven.Rows.Add(Mnom, "", "", Mnom, "", 0, 0, 0, 1, Mnom, Nprod);
                    INI = 0;
                }

                if (Mnom != row["PROD_NOMBRE"].ToString())
                {
                    Teo = 0; Fisi = 0; Surti = 0;
                    foreach (DataRow Row in Teorico.Select("PROD_CLAVE = '" + Nprod + "'"))
                    {
                        Teo = Convert.ToInt32(Row["INV_TEORICO"]);
                        Fisi = Convert.ToInt32(Row["INV_FISICO"]);
                    }
                    foreach (DataRow Row in Surtido.Select("prod_clave = '" + Nprod + "'"))
                    {
                        Surti = Surti + Convert.ToInt32(Row["Cajas"]);
                    }
                    foreach (DataRow Row in SPLIT.Select("prod_clave = '" + Nprod + "'"))
                    {
                        Surti = Surti + Convert.ToInt32(Row["cajas"]);
                    }
                    foreach (DataRow Row in PTP.Select("cve_prod = '" + Nprod + "'"))
                    {
                        tott = Convert.ToInt32(Row["Cajas"]);
                    }
                    //Inven.Rows.Add("TOTAL " + Mnom, "", "Teorico:", (Teo + tott).ToString(), "", Fisi + tott, 0, totp, 3, Mnom, Nprod, "", "99991231"); se bloqueo el 8 de abril 2017 original

                    Inven.Rows.Add("TOTAL " + Mnom, "", "", "TOTAL " + Nprod + " " + Mnom, "", (Teo + tott - Surti).ToString(), Fisi + tott - Surti, totp, 3, Mnom, Nprod, "", "99991231");
                    //Inven.Rows.Add("TOTAL " + Mnom, "", "Teorico:", (Teo).ToString(), "", Fisi, 0, totp, 3, Mnom, Nprod, "", "99991231");
                    Mnom = row["PROD_NOMBRE"].ToString();
                    Nprod = row["cve_prod"].ToString();
                    //Inven.Rows.Add(Mnom, "", "", "", "", 0, 0, 0, 1, Mnom, Nprod);se bloqueo el 8 de abril 2017 original
                    Inven.Rows.Add(Mnom, "", "", Mnom, "", 0, 0, 0, 1, Mnom, Nprod);
                    totp = 0; tott = 0;
                }
                totp = totp + (Convert.ToInt32(row["NUM_CAJAS"]) - Convert.ToInt32(row["CAJAS_SUR"]));
                totg = totg + (Convert.ToInt32(row["NUM_CAJAS"]) - Convert.ToInt32(row["CAJAS_SUR"]));
                //if (Convert.ToDateTime(row["FECHA"]).ToShortDateString() == System.DateTime.Now.ToShortDateString())
                //   tott = tott + (Convert.ToInt32(row["NUM_CAJAS"])); // - Convert.ToInt32(row["CAJAS_SUR"]));
                TimeSpan Mdias = TimeSpan.Zero;
                DateTime FecCad = Convert.ToDateTime(row["FECHA"]);
                string Ubica = Convert.ToString(row["ubicacion"]);
                string Mlot = "", Mfeca = "";
                if (row["NUM_LOTE"].ToString().Trim().Length > 0)
                {
                    int Mtam = row["NUM_LOTE"].ToString().Trim().Length;
                    if (row["fechacad"].ToString().Trim().Length > 0)
                        Mfeca = row["fechacad"].ToString().Substring(6, 2) + "/" + row["fechacad"].ToString().Substring(4, 2) + "/" + row["fechacad"].ToString().Substring(0, 4);
                    else
                        Mfeca = ConviertetoFecha(row["NUM_LOTE"].ToString().Substring((Mtam == 12) ? 7 : 6, 5));

                    string Mfol = row["FOLIO"].ToString();
                    Mdias = Convert.ToDateTime(Mfeca) - System.DateTime.Now.AddDays(-1);
                }
                else
                {
                    if (Mnom.Contains("BETABEL"))
                        FecCad = FecCad.AddDays(60);
                    else
                        if (Mnom.Contains("AJO"))
                        FecCad = FecCad.AddDays(180);
                    else
                            if (Mnom.Contains("ADEREZO") || Mnom.Contains("VINAGRETA") || Mnom.Contains("QUESO"))
                        FecCad = FecCad.AddDays(90);
                    else
                        FecCad = FecCad.AddDays(14);
                    Mdias = FecCad - System.DateTime.Now.AddDays(-1);
                    Mfeca = FecCad.ToShortDateString();
                }
                Mlot = Lote(row["Fecha"].ToString());  //row["NUM_LOTE"].ToString().Substring(0, 4);
                //    Mdias = Convert.ToDateTime(row["FECHA_CAD"]) - System.DateTime.Now;
                string MNewFec = Convert.ToDateTime(Mfeca).ToString("yyyyMMdd");
                string Mfo = row["FOLIO"].ToString().Trim();
                int SURTISPRESPLIT = 0;
                foreach (DataRow Row in TempPresplit.Select("Eti_Recibo = '" + row["FOLIO"].ToString().Trim() + "' AND Eti_Producto = '" + Nprod.Trim() + "' AND Eti_TarIni = '" + row["TARIMA"].ToString().Trim() + "' "))
                {
                    SURTISPRESPLIT = Convert.ToInt32(Row["CAJAS"]);
                }

                int MCant = Convert.ToInt32(row["NUM_CAJAS"]) - Convert.ToInt32(row["CAJAS_SUR"]);
                decimal Mpe = 0;
                decimal mKilos = 0;
                string pESOvAR = row["PROD_PESO_VAR"].ToString();
                if (Convert.ToDecimal(row["PROD_PESO_VAR"]) > 0)
                    Mpe = Convert.ToDecimal(row["PROD_PESO_VAR"]) * MCant;
                else
                    Mpe = Convert.ToDecimal(row["ENV_PESO"]) * MCant;

                foreach (DataRow rowx in PesoProd.Select("Prod_Clave ='" + row["PROD_CLAVE"].ToString() + "'"))
                    Mpe = (Convert.ToDecimal(rowx["env_peso"]) == 0) ? 1 : Convert.ToDecimal(rowx["env_peso"]);

                decimal Muni = Convert.ToDecimal(row["HRP_NUM_UNIDADES"]);

                string folx = row["Folio"].ToString();
                string PRODX = row["PROD_CLAVE"].ToString();
                mKilos = mKilos + ((Convert.ToDecimal(row["HRP_PESO_NETO"]) / Muni) * MCant) + (Mpe * MCant); // +Mpe;
                //MKILOS = MKILOS + ((HRP_PESO_NETO / HRP_NUM_UNIDADES) * D) + (var_dec_env_peso * D)
                if (row["PROD_CLAVE"].ToString().Trim() == "02002ML00" || row["PROD_CLAVE"].ToString() == "02002BROFR" || row["PROD_CLAVE"].ToString() == "02BRCO2025")
                    mKilos = mKilos + (Fn_PesoHielo(Convert.ToDecimal(8.5), Convert.ToDateTime(row["HRP_FECHA"]), DateTime.Now) * MCant);
                if (row["PROD_CLAVE"].ToString() == "02002BRHEB")
                    mKilos = mKilos + Fn_PesoHielo(Convert.ToDecimal(4), Convert.ToDateTime(row["HRP_FECHA"]), DateTime.Now);

                mKilos = decimal.Round(mKilos, 2);
                //decimal pesoestimado = Fn_PesoXRecibo(row["FOLIO"].ToString(), Nprod.Trim(), "PTP", Convert.ToInt32(row["NUM_CAJAS"]) - Convert.ToInt32(row["CAJAS_SUR"]));

                string pesoestimado = mKilos.ToString();

                if (mKilos.ToString().Contains(".") == false)
                {
                    pesoestimado = pesoestimado + ".00";
                }

                if ((Convert.ToInt32(row["NUM_CAJAS"]) - Convert.ToInt32(row["CAJAS_SUR"])) > 0)
                {
                    Inven.Rows.Add(row["FOLIO"].ToString() + "-" + row["TARIMA"].ToString().Trim(), row["FECHA"].ToString(), Mlot, Mfeca, "", Mdias.Days, row["NUM_CAJAS"], (Convert.ToInt32(row["NUM_CAJAS"]) - Convert.ToInt32(row["CAJAS_SUR"])), 2, Mnom, Nprod, "PTP", MNewFec, Ubica, row["TARIMA"].ToString().Trim(), SURTISPRESPLIT, pesoestimado, row["preautorizado"].ToString().Trim());
                }


                //Inven.Rows.Add(row["FOLIO"].ToString() + "-" + row["TARIMA"].ToString().Trim(), row["FECHA"].ToString(), Mlot, Mfeca, "", Mdias.Days, row["NUM_CAJAS"], (Convert.ToInt32(row["NUM_CAJAS"]) - Convert.ToInt32(row["CAJAS_SUR"])), 2, Mnom, Nprod, "PTP", MNewFec, Ubica, row["TARIMA"].ToString().Trim(), SURTISPRESPLIT, MCant);
            }
            Teo = 0; Fisi = 0; Surti = 0;
            foreach (DataRow Row in Teorico.Select("PROD_CLAVE = '" + Nprod + "'"))
            {
                Teo = Convert.ToInt32(Row["INV_TEORICO"]);
                Fisi = Convert.ToInt32(Row["INV_FISICO"]);
            }
            foreach (DataRow Row in Surtido.Select("prod_clave = '" + Nprod + "'"))
            {
                Surti = Surti + Convert.ToInt32(Row["Cajas"]);
            }
            foreach (DataRow Row in SPLIT.Select("prod_clave = '" + Nprod + "'"))
            {
                Surti = Surti + Convert.ToInt32(Row["cajas"]);
            }
            foreach (DataRow Row in PTP.Select("cve_prod = '" + Nprod + "'"))
            {
                tott = Convert.ToInt32(Row["Cajas"]);
            }


            Inven.Rows.Add("TOTAL " + Mnom, "", "", "TOTAL " + Nprod + " " + Mnom, "", (Teo + tott - Surti).ToString(), Fisi + tott - Surti, totp, 3, Mnom, Nprod, "", "99991231");
            Inven.Rows.Add("TOTAL GENERAL", "", "", "TOTAL GENERAL", "", 0, 0, totg, 4, "ZZZZZZZZZ", "", "", "99999999");
            Inven.DefaultView.Sort = "Prod, Conse, FechaCad ASC";
            Inven = Inven.DefaultView.ToTable();
            DGDatos.DataSource = Inven;
            //if (user == "PRODUCCION")
            //    FormatoProd();
            //else
            Formato();
            thisConnecion.Close();
            Inven2 = Inven.Copy();
            //DataRow[] rows = Inven2.Select("Nombre like '" + TxtSearch.Text.Trim() + "%'");
            DataRow[] rows = Inven2.Select("Conse = 2");
            DBInven = Inven.Clone();
            foreach (DataRow row in rows)
                DBInven.ImportRow(row);
            decimal NoPB = 0, NoPT = 0, NoPF = 0, TeoFis = 0;
            foreach (DataRow Row in Inven.Select("FechaCad = '99991231'"))
            {
                ////prod_clave, inv_teorico, inv_fisico
                //foreach(DataRow row in Teorico.Select("Prod_Clave = '"+Row["cvepro"].ToString()+"'"))
                //{
                //    Row["Dias"] = Convert.ToInt32(row["inv_teorico"]);
                //    Row["EXistencia"] = Convert.ToInt32(row["inv_fisico"]);
                //}
                if (Row["Nombre"].ToString().Contains("PROCESO") || Row["Nombre"].ToString().Contains("CANASTILLA"))
                {
                    continue;
                }
                NoPT++;
                //Int32 Teo1 = (Row["FecCad"].ToString().Trim() == "" || Row["FecCad"].ToString().Trim().Length > 5) ? 0 : Convert.ToInt32(Row["FecCad"]); // Teorico
                //Int32 Teo2 = (Row["Cantidad"].ToString().Trim() == "") ? 0 : Convert.ToInt32(Row["Cantidad"]); // Actual 
                //Int32 Teo3 = (Row["Dias"].ToString().Trim() == "") ? 0 : Convert.ToInt32(Row["Dias"]);  // Fisico
                Int32 Teo1 = (Row["Dias"].ToString().Trim() == "") ? 0 : Convert.ToInt32(Row["Dias"]); // Teorico
                Int32 Teo3 = (Row["Existencia"].ToString().Trim() == "") ? 0 : Convert.ToInt32(Row["Existencia"]);  // Fisico
                Int32 Teo2 = (Row["Cantidad"].ToString().Trim() == "") ? 0 : Convert.ToInt32(Row["Cantidad"]); // Actual 

                if (Teo1 == Teo2)
                    NoPB++;
                if (Teo3 == Teo2)
                    NoPF++;
                if (Teo1 == Teo3)
                    TeoFis++;

            }
            LblProd.Text = NoPB.ToString("###") + "/" + NoPT.ToString("###");
            LblPorce.Text = ((NoPB / NoPT) * 100).ToString("###") + " %";
            LblFisi.Text = ((NoPF / NoPT) * 100).ToString("###") + " %";
            LblTeoFis.Text = TeoFis.ToString("###") + "/" + NoPT.ToString("###") + "  " + ((TeoFis / NoPT) * 100).ToString("###") + " %";
            //LblUbi.Text = totalubicado.ToString("###") + "/" + totaltarimas.ToString("###") + " - " + ((Convert.ToDecimal(totalubicado) / Convert.ToDecimal(totaltarimas))*100).ToString("###") + "%";
            Int32 TotUbi = totalubicado; // -totalAgui - totalCanPro - totalAjo;
            Int32 TotTar = totaltarimas; // -totalAgui - totalCanPro - totalAjo;
            LblUbi.Text = TotUbi.ToString("###") + "/" + TotTar.ToString("###") + " - " + ((Convert.ToDecimal(TotUbi) / Convert.ToDecimal(TotTar)) * 100).ToString("###") + "%";

            //FormatoDatagrid();
        }

        private void CreaTable()
        {
            Inven.Columns.Add("Nombre", typeof(string));
            Inven.Columns.Add("FechaEla", typeof(string)); //int
            Inven.Columns.Add("Lote", typeof(string));
            Inven.Columns.Add("FecCad", typeof(string));
            Inven.Columns.Add("FecCadTeo", typeof(string));
            Inven.Columns.Add("Dias", typeof(int));
            Inven.Columns.Add("Existencia", typeof(int));
            Inven.Columns.Add("Cantidad", typeof(int));
            Inven.Columns.Add("Conse", typeof(int));
            Inven.Columns.Add("Prod", typeof(string));
            Inven.Columns.Add("CvePro", typeof(string));
            Inven.Columns.Add("Tipo", typeof(string));
            Inven.Columns.Add("FechaCad", typeof(string));
            Inven.Columns.Add("Ubica", typeof(string));
            Inven.Columns.Add("Tarima", typeof(string));
            Inven.Columns.Add("Presplit", typeof(int));
            Inven.Columns.Add("Peso Est", typeof(string));
            Inven.Columns.Add("PreAut", typeof(string));

        }

        private void FormatoProdu()
        {
            DGDatos.Columns[0].Width = 450;
            DGDatos.Columns[1].Width = 85;
            DGDatos.Columns[2].Width = 50;
            //DGDatos.Columns[3].Width = 85; se modifico el 8 de abril 2017 original
            DGDatos.Columns[3].Width = 450;
            DGDatos.Columns[4].Width = 85;
            DGDatos.Columns[5].Width = 90; //40
            DGDatos.Columns[6].Width = 90; //60
            DGDatos.Columns[7].Width = 90; //60
            DGDatos.Columns[13].Width = 70;
            DGDatos.Columns[14].Width = 55;
            DGDatos.Columns[15].Width = 40;
            DGDatos.Columns[16].Width = 50;
            DGDatos.Columns[0].HeaderText = "FOLIOx";
            DGDatos.Columns[1].HeaderText = "FECHA ELA";
            DGDatos.Columns[2].HeaderText = "LOTE";
            DGDatos.Columns[3].HeaderText = "FECHA CAD";
            DGDatos.Columns[4].HeaderText = "FEC CAT TEO";
            DGDatos.Columns[5].HeaderText = "DIAS / TEORICO";
            DGDatos.Columns[6].HeaderText = "CANT / FISICO";
            DGDatos.Columns[7].HeaderText = "EXISTENCIA";
            DGDatos.Columns[13].HeaderText = "UBICACION";
            DGDatos.Columns[14].HeaderText = "TARIMA";
            DGDatos.Columns[15].HeaderText = "PRESPLIT";
            DGDatos.Columns[16].HeaderText = "PESO ESTIM";
            DGDatos.Columns[17].HeaderText = "PREAUT";


            DGDatos.Columns[0].Visible = false; //se modifico el 8 de abril 2017 original
            DGDatos.Columns[1].Visible = false; //se modifico el 8 de abril 2017 original
            //DGDatos.Columns[2].Visible = false; //se modifico el 8 de abril 2017 original
            DGDatos.Columns[4].Visible = false;
            DGDatos.Columns[8].Visible = false;
            DGDatos.Columns[9].Visible = false;
            DGDatos.Columns[10].Visible = false;
            DGDatos.Columns[11].Visible = false;
            DGDatos.Columns[12].Visible = false;
            DGDatos.Columns[17].Visible = false;
            DGDatos.Columns[14].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            for (int i = 0; i < Inven.Rows.Count; i++)
            {
                //MessageBox.Show(Vtas.Rows[i][4].ToString());
                //if ((Convert.ToInt32(Vtas.Rows[i][1].ToString())) + (Convert.ToInt32(Vtas.Rows[i][2].ToString())) - (Convert.ToInt32(Vtas.Rows[i][3].ToString())) - (Convert.ToInt32(Vtas.Rows[i][4].ToString())) < 0)
                //    DGDatos.Rows[i].DefaultCellStyle.BackColor = System.Drawing.Color.Red;
                //    GridDatos[5, i].Style.BackColor = System.Drawing.Color.Red;
                //if (Vtas.Rows[i][6].ToString() == "0" )
                //    GridDatos[6, i].Style.BackColor = System.Drawing.Color.Red;
                if (Inven.Rows[i]["Conse"].ToString() == "1")
                    //GridDatos[0,i].Style.BackColor = Color.Yellow;
                    DGDatos.Rows[i].DefaultCellStyle.BackColor = System.Drawing.Color.Cyan;
                if (Convert.ToInt32(Inven.Rows[i]["dias"]) <= 4 && Inven.Rows[i]["Conse"].ToString() == "2")
                    //GridDatos[0,i].Style.BackColor = Color.Yellow;
                    DGDatos.Rows[i].DefaultCellStyle.BackColor = System.Drawing.Color.Red;
                if (Convert.ToInt32(Inven.Rows[i]["dias"]) >= 5 && Convert.ToInt32(Inven.Rows[i]["dias"]) <= 11 && Inven.Rows[i]["Conse"].ToString() == "2")
                    DGDatos.Rows[i].DefaultCellStyle.BackColor = System.Drawing.Color.Orange;
                if (Convert.ToInt32(Inven.Rows[i]["dias"]) >= 11 && Convert.ToInt32(Inven.Rows[i]["dias"]) <= 15 && Inven.Rows[i]["Conse"].ToString() == "2")
                    DGDatos.Rows[i].DefaultCellStyle.BackColor = System.Drawing.Color.Yellow;
                if (Convert.ToInt32(Inven.Rows[i]["dias"]) >= 16 && Inven.Rows[i]["Conse"].ToString() == "2")
                    DGDatos.Rows[i].DefaultCellStyle.BackColor = System.Drawing.Color.ForestGreen;
                if (Inven.Rows[i]["PreAut"].ToString().Trim() == "A")
                    DGDatos.Rows[i].DefaultCellStyle.BackColor = System.Drawing.Color.Violet;
                if (Inven.Rows[i]["PreAut"].ToString().Trim() == "C")
                    DGDatos.Rows[i].DefaultCellStyle.BackColor = System.Drawing.Color.RoyalBlue;
                //if (Inven.Rows[i]["Conse"] == 1)
                //    DGDatos[0, i].Style.Font = new Font(GridDatos.DefaultCellStyle.Font, FontStyle.Bold);
                //if (Inven.Rows[i][8].ToString() == "          " || Inven.Rows[i][9].ToString() == "          ")
                //    DGDatos[0, i].Style.BackColor = System.Drawing.Color.Aquamarine;
                //if (Inven.Rows[i][1].ToString() != Inven.Rows[i][10].ToString())
                //    DGDatos[0, i].Style.Font = new Font(DGDatos.DefaultCellStyle.Font, FontStyle.Bold);

            }
            //DGDatos.Columns[1].DefaultCellStyle.Format = "N0";
            DGDatos.Columns[5].DefaultCellStyle.Format = "###";
            DGDatos.Columns[6].DefaultCellStyle.Format = "##,###";
            DGDatos.Columns[7].DefaultCellStyle.Format = "##,###";
            DGDatos.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            DGDatos.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            DGDatos.Columns[7].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            //DGDatos.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            //DGDatos.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            //DGDatos.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        private void Formato()
        {
            DGDatos.Columns[0].Width = 420;
            DGDatos.Columns[1].Width = 85;
            DGDatos.Columns[2].Width = 50;
            DGDatos.Columns[3].Width = 85;
            //DGDatos.Columns[3].Width = 450;
            DGDatos.Columns[4].Width = 85;
            DGDatos.Columns[5].Width = 50; //40
            DGDatos.Columns[6].Width = 50; //60
            DGDatos.Columns[7].Width = 50; //60
            DGDatos.Columns[13].Width = 70;
            DGDatos.Columns[14].Width = 55;
            DGDatos.Columns[15].Width = 45;
            DGDatos.Columns[16].Width = 65;
            DGDatos.Columns[0].HeaderText = "FOLIO";
            DGDatos.Columns[1].HeaderText = "FECHA ELA";
            DGDatos.Columns[2].HeaderText = "LOTE";
            DGDatos.Columns[3].HeaderText = "FECHA CAD";
            DGDatos.Columns[4].HeaderText = "FEC CAT TEO";
            DGDatos.Columns[5].HeaderText = "DIAS / TEORICO";
            DGDatos.Columns[6].HeaderText = "CANT / FISICO";
            DGDatos.Columns[7].HeaderText = "EXISTENCIA";
            DGDatos.Columns[13].HeaderText = "UBICACION";
            DGDatos.Columns[14].HeaderText = "TARIMA";
            DGDatos.Columns[15].HeaderText = "PRE SPLIT";
            DGDatos.Columns[16].HeaderText = "PESO ESTIM";
            DGDatos.Columns[17].HeaderText = "PREAUT";

            //DGDatos.Columns[0].Visible = false; //se modifico el 8 de abril 2017 original
            //DGDatos.Columns[1].Visible = false; //se modifico el 8 de abril 2017 original
            //DGDatos.Columns[2].Visible = false; //se modifico el 8 de abril 2017 original
            DGDatos.Columns[4].Visible = false;
            DGDatos.Columns[8].Visible = false;
            DGDatos.Columns[9].Visible = false;
            DGDatos.Columns[10].Visible = false;
            DGDatos.Columns[11].Visible = false;
            DGDatos.Columns[12].Visible = false;
            DGDatos.Columns[14].Visible = false;
            DGDatos.Columns[17].Visible = false;
            //DGDatos.Columns[14].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            for (int i = 0; i < Inven.Rows.Count; i++)
            {
                //MessageBox.Show(Vtas.Rows[i][4].ToString());
                //if ((Convert.ToInt32(Vtas.Rows[i][1].ToString())) + (Convert.ToInt32(Vtas.Rows[i][2].ToString())) - (Convert.ToInt32(Vtas.Rows[i][3].ToString())) - (Convert.ToInt32(Vtas.Rows[i][4].ToString())) < 0)
                //    DGDatos.Rows[i].DefaultCellStyle.BackColor = System.Drawing.Color.Red;
                //    GridDatos[5, i].Style.BackColor = System.Drawing.Color.Red;
                //if (Vtas.Rows[i][6].ToString() == "0" )
                //    GridDatos[6, i].Style.BackColor = System.Drawing.Color.Red;
                if (Inven.Rows[i]["Conse"].ToString() == "1")
                    //GridDatos[0,i].Style.BackColor = Color.Yellow;
                    DGDatos.Rows[i].DefaultCellStyle.BackColor = System.Drawing.Color.Cyan;
                if (Convert.ToInt32(Inven.Rows[i]["dias"]) <= 4 && Inven.Rows[i]["Conse"].ToString() == "2")
                    //GridDatos[0,i].Style.BackColor = Color.Yellow;
                    DGDatos.Rows[i].DefaultCellStyle.BackColor = System.Drawing.Color.Red;
                if (Convert.ToInt32(Inven.Rows[i]["dias"]) >= 5 && Convert.ToInt32(Inven.Rows[i]["dias"]) <= 11 && Inven.Rows[i]["Conse"].ToString() == "2")
                    DGDatos.Rows[i].DefaultCellStyle.BackColor = System.Drawing.Color.Orange;
                if (Convert.ToInt32(Inven.Rows[i]["dias"]) >= 11 && Convert.ToInt32(Inven.Rows[i]["dias"]) <= 15 && Inven.Rows[i]["Conse"].ToString() == "2")
                    DGDatos.Rows[i].DefaultCellStyle.BackColor = System.Drawing.Color.Yellow;
                if (Convert.ToInt32(Inven.Rows[i]["dias"]) >= 16 && Inven.Rows[i]["Conse"].ToString() == "2")
                    DGDatos.Rows[i].DefaultCellStyle.BackColor = System.Drawing.Color.ForestGreen;
                if (Inven.Rows[i]["PreAut"].ToString().Trim() == "A")
                    DGDatos.Rows[i].DefaultCellStyle.BackColor = System.Drawing.Color.Violet;
                if (Inven.Rows[i]["PreAut"].ToString().Trim() == "C")
                    DGDatos.Rows[i].DefaultCellStyle.BackColor = System.Drawing.Color.RoyalBlue;
                //if (Inven.Rows[i]["Conse"] == 1)
                //    DGDatos[0, i].Style.Font = new Font(GridDatos.DefaultCellStyle.Font, FontStyle.Bold);
                //if (Inven.Rows[i][8].ToString() == "          " || Inven.Rows[i][9].ToString() == "          ")
                //    DGDatos[0, i].Style.BackColor = System.Drawing.Color.Aquamarine;
                //if (Inven.Rows[i][1].ToString() != Inven.Rows[i][10].ToString())
                //    DGDatos[0, i].Style.Font = new Font(DGDatos.DefaultCellStyle.Font, FontStyle.Bold);

            }
            //DGDatos.Columns[1].DefaultCellStyle.Format = "N0";
            DGDatos.Columns[5].DefaultCellStyle.Format = "###";
            DGDatos.Columns[6].DefaultCellStyle.Format = "##,###";
            DGDatos.Columns[7].DefaultCellStyle.Format = "##,###";
            DGDatos.Columns[16].DefaultCellStyle.Format = "###,###.##";
            DGDatos.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            DGDatos.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            DGDatos.Columns[7].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            DGDatos.Columns[15].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            DGDatos.Columns[16].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            //DGDatos.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            //DGDatos.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            //DGDatos.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        private string ConviertetoFecha(string FEC)
        {
            string mdia = FEC.Substring(3, 2);
            string mmes = FEC.Substring(0, 3);
            string nmes = "";
            if (mmes == "ENE")
                nmes = "01";
            if (mmes == "FEB")
                nmes = "02";
            if (mmes == "MAR")
                nmes = "03";
            if (mmes == "ABR")
                nmes = "04";
            if (mmes == "MAY")
                nmes = "05";
            if (mmes == "JUN")
                nmes = "06";
            if (mmes == "JUL")
                nmes = "07";
            if (mmes == "AGO")
                nmes = "08";
            if (mmes == "SEP")
                nmes = "09";
            if (mmes == "OCT")
                nmes = "10";
            if (mmes == "NOV")
                nmes = "11";
            if (mmes == "DIC")
                nmes = "12";
            int MES = System.DateTime.Now.Month;
            int anio = System.DateTime.Now.Year + (MES == 12 && nmes == "01" ? 1 : 0);
            //if (Convert.ToInt32(nmes) < MES)
            //    anio++;
            string cad = mdia + "/" + nmes + "/" + anio.ToString();
            return cad;
        }

        private void TxtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            //if (TxtSearch.Text.Trim().Length >= 0)
            //timer2.Enabled = true;
            //if (Segundo > 3)
            //{
            //    MessageBox.Show("No se puede capturar la informacion manual");
            //    Segundo = 0;
            //    TxtSearch.Text = "";
            //    timer2.Enabled = false;
            //    return;
            //}

            if (e.KeyChar == (char)Keys.Enter)
            {
                Inven.Rows.Clear();
                DataRow[] rows = Inven2.Select("Prod like '" + TxtSearch.Text.Trim() + "%'");
                //DataRow[] rows = Inven2.Select("Nombre like '" + TxtSearch.Text.Trim() + "%'");
                foreach (DataRow row in rows)
                    Inven.ImportRow(row);

                //foreach(DataRow row in Inven2.Select("PROD LIKE %"+TxtSearch.Text.Trim()))
                //    Inven.Rows.Add(Inven2.Rows );
                DataView DB = Inven.DefaultView;
                DB.Sort = "Prod, Conse, FechaCad ASC";
                Inven = DB.ToTable();
                //Inven.DefaultView.Sort = "Prod, Conse, FechaCad ASC";
                //Inven = Inven.DefaultView.ToTable();
                DGDatos.Columns.Clear();
                DGDatos.DataSource = Inven;
                DataGridViewCheckBoxColumn checkBoxColumn = new DataGridViewCheckBoxColumn();
                checkBoxColumn.HeaderText = "AUT";
                checkBoxColumn.Width = 45;
                checkBoxColumn.Name = "checkBoxColumn";
                DGDatos.Columns.Insert(18, checkBoxColumn);
                DGDatos.CellContentClick += new DataGridViewCellEventHandler(DGDatos_CellClick);
                /*if (user == "PRODUCCION")
                    FormatoProd();
                else*/
                Formato();
                //FormatoDatagrid();
            }
            //else
            //    PbCancel_Click(sender, e);
        }

        private void PbCancel_Click(object sender, EventArgs e)
        {

            Inven = Inven2.Copy();
            DGDatos.Columns.Clear();
            DGDatos.DataSource = Inven;
            DataGridViewCheckBoxColumn checkBoxColumn = new DataGridViewCheckBoxColumn();
            checkBoxColumn.HeaderText = "AUT";
            checkBoxColumn.Width = 45;
            checkBoxColumn.Name = "checkBoxColumn";
            DGDatos.Columns.Insert(18, checkBoxColumn);
            DGDatos.CellContentClick += new DataGridViewCellEventHandler(DGDatos_CellClick);
            /*if (user == "PRODUCCION")
                FormatoProd();
            else*/
            Formato();
            //FormatoDatagrid();
            TxtSearch.Text = "";
        }

        private void DGDatos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 7 && DGDatos.CurrentRow.Cells["conse"].Value.ToString() == "2")
            {
                Program.MyGlobal.PubProd = DGDatos.CurrentRow.Cells["CVEPRO"].Value.ToString();
                Program.MyGlobal.PubNom = DGDatos.CurrentRow.Cells["PROD"].Value.ToString();
                Program.MyGlobal.PubRecibo = DGDatos.CurrentRow.Cells["NOMBRE"].Value.ToString().Substring(0, 6);
                int tam = DGDatos.CurrentRow.Cells["NOMBRE"].Value.ToString().Trim().Length;
                int pos = DGDatos.CurrentRow.Cells["NOMBRE"].Value.ToString().IndexOf("-");
                int pos2 = DGDatos.CurrentRow.Cells["NOMBRE"].Value.ToString().IndexOf("--");
                if (pos2 > 0)
                    tam = pos2;
                Program.MyGlobal.PubTar = DGDatos.CurrentRow.Cells["NOMBRE"].Value.ToString().Trim().Substring(pos + 1, tam - (pos + 1));
                Program.MyGlobal.PubCadena = "CANT: " + DGDatos.CurrentRow.Cells["EXISTENCIA"].Value.ToString() + "     SURTIDO: " + (Convert.ToInt32(DGDatos.CurrentRow.Cells["EXISTENCIA"].Value) - Convert.ToInt32(DGDatos.CurrentRow.Cells["CANTIDAD"].Value)).ToString() +
                                             "    X SURTIR: " + DGDatos.CurrentRow.Cells["CANTIDAD"].Value.ToString();
                FrmConsDet Detalle = new FrmConsDet();
                Detalle.Tipo = DGDatos.CurrentRow.Cells["TIPO"].Value.ToString();
                Detalle.login = user;
                Detalle.ShowDialog(this);
            }
            if (e.ColumnIndex == 0 && DGDatos.CurrentRow.Cells["TIPO"].Value.ToString() == "PTC")
                ReciboPTC(DGDatos.CurrentRow.Cells["NOMBRE"].Value.ToString().Substring(0, 6), DGDatos.CurrentRow.Cells["PROD"].Value.ToString().Trim());
            if (e.ColumnIndex == 0 && DGDatos.CurrentRow.Cells["TIPO"].Value.ToString() == "PTP")
                ReciboPTP(DGDatos.CurrentRow.Cells["NOMBRE"].Value.ToString().Trim(), DGDatos.CurrentRow.Cells["PROD"].Value.ToString().Trim(), DGDatos.CurrentRow.Cells["CVEPRO"].Value.ToString().Trim());
            if (e.ColumnIndex == 13 && DGDatos.CurrentRow.Cells["conse"].Value.ToString() == "2" && DGDatos.CurrentRow.Cells["UBICA"].Value.ToString().Trim().Length > 0)
            {
                //FrmUbica FrUbica = new FrmUbica();
                FrmLocaliza FrUbica = new FrmLocaliza();
                FrUbica.MProd = DGDatos.CurrentRow.Cells["CVEPRO"].Value.ToString();
                FrUbica.MFol = DGDatos.CurrentRow.Cells["NOMBRE"].Value.ToString().Substring(0, 6);
                FrUbica.MNom = DGDatos.CurrentRow.Cells["PROD"].Value.ToString();
                FrUbica.Ubica = DGDatos.CurrentRow.Cells["UBICA"].Value.ToString().Trim();
                int tam = DGDatos.CurrentRow.Cells["NOMBRE"].Value.ToString().Trim().Length;
                int pos = DGDatos.CurrentRow.Cells["NOMBRE"].Value.ToString().IndexOf("-");
                int pos2 = DGDatos.CurrentRow.Cells["NOMBRE"].Value.ToString().IndexOf("--");
                if (pos2 > 0)
                    tam = pos2;
                FrUbica.MExis = "CANT: " + DGDatos.CurrentRow.Cells["EXISTENCIA"].Value.ToString() + "     SURTIDO: " + (Convert.ToInt32(DGDatos.CurrentRow.Cells["EXISTENCIA"].Value) - Convert.ToInt32(DGDatos.CurrentRow.Cells["CANTIDAD"].Value)).ToString() +
                                "    X SURTIR: " + DGDatos.CurrentRow.Cells["CANTIDAD"].Value.ToString();
                FrUbica.MTar = DGDatos.CurrentRow.Cells["NOMBRE"].Value.ToString().Trim().Substring(pos + 1, tam - (pos + 1));
                //FrUbica.Prod = Inven2.Copy();
                FrUbica.ShowDialog(this);
            }
            if (e.ColumnIndex == 13 && DGDatos.CurrentRow.Cells["conse"].Value.ToString() == "2" && DGDatos.CurrentRow.Cells["UBICA"].Value.ToString().Trim().Length == 0)
            {
                FrmUbicaManual FrmMan = new FrmUbicaManual();
                FrmMan.MProd = DGDatos.CurrentRow.Cells["CVEPRO"].Value.ToString();
                FrmMan.MFol = DGDatos.CurrentRow.Cells["NOMBRE"].Value.ToString().Substring(0, 6);
                FrmMan.MNom = DGDatos.CurrentRow.Cells["PROD"].Value.ToString();
                FrmMan.Ubica = DGDatos.CurrentRow.Cells["UBICA"].Value.ToString().Trim();
                FrmMan.MTip = DGDatos.CurrentRow.Cells["TIPO"].Value.ToString();
                int tam = DGDatos.CurrentRow.Cells["NOMBRE"].Value.ToString().Trim().Length;
                int pos = DGDatos.CurrentRow.Cells["NOMBRE"].Value.ToString().IndexOf("-");
                FrmMan.MTar = DGDatos.CurrentRow.Cells["NOMBRE"].Value.ToString().Trim().Substring(pos + 1, tam - (pos + 1));
                FrmMan.ShowDialog(this);
            }
            if (e.ColumnIndex == 15)
            {
                Program.MyGlobal.PubProd = DGDatos.CurrentRow.Cells["CVEPRO"].Value.ToString();
                Program.MyGlobal.PubNom = DGDatos.CurrentRow.Cells["PROD"].Value.ToString();
                Program.MyGlobal.PubRecibo = DGDatos.CurrentRow.Cells["NOMBRE"].Value.ToString().Substring(0, 6);
                int tam = DGDatos.CurrentRow.Cells["NOMBRE"].Value.ToString().Trim().Length;
                int pos = DGDatos.CurrentRow.Cells["NOMBRE"].Value.ToString().IndexOf("-");
                int pos2 = DGDatos.CurrentRow.Cells["NOMBRE"].Value.ToString().IndexOf("--");
                if (pos2 > 0)
                    tam = pos2;
                Program.MyGlobal.PubTar = DGDatos.CurrentRow.Cells["NOMBRE"].Value.ToString().Trim().Substring(pos + 1, tam - (pos + 1));
                Program.MyGlobal.PubCadena = "CANT: " + DGDatos.CurrentRow.Cells["EXISTENCIA"].Value.ToString() + "     PRESPLIT: " + (Convert.ToInt32(DGDatos.CurrentRow.Cells["PRESPLIT"].Value)).ToString() +
                                             "    X SURTIR: " + (Convert.ToInt32(DGDatos.CurrentRow.Cells["EXISTENCIA"].Value.ToString()) - Convert.ToInt32(DGDatos.CurrentRow.Cells["PRESPLIT"].Value.ToString()));
                FrmConsDetpresplit Detalle = new FrmConsDetpresplit();
                Detalle.Tipo = DGDatos.CurrentRow.Cells["TIPO"].Value.ToString();
                Detalle.login = user;
                Detalle.ShowDialog(this);
            }
        }

        private void ReciboPTC(string recibo, string NomProd)
        {
            thisConnecion.Open();
            string Cadena = "";
            Cadena = "SELECT * FROM TB_MSTR_RECEPCION_PT WHERE rpt_recibo = '" + recibo + "'";
            SqlCommand cmnd2 = thisConnecion.CreateCommand();
            cmnd2.CommandText = Cadena;
            SqlDataReader Ped;
            Ped = cmnd2.ExecuteReader();
            string MPROV = "", MRAN = "", MTAB = "", mVAR = "", DetaRec = "", mlin = "";
            while (Ped.Read())
            {
                //THISFORM.PF1.P5.LAbel2.Caption = "Fecha: "+DTOC(RPT_FECHA)+" Viaje: "+STR(RPT_VIAJE,2)+" Hora: "+RPT_HORA
                //THISFORM.PF1.P5.LAbel4.Caption = "OBS: "+ALLTRIM(RPT_OBSERVACIONES)
                DetaRec = "Fecha: " + Convert.ToDateTime(Ped["RPT_FECHA"]).ToString("dd/MM/yyyy") + " Viaje: " + Ped["RPT_VIAJE"].ToString() + " Hora: " + Ped["RPT_HORA"].ToString() + System.Environment.NewLine;
                DetaRec = DetaRec + "OBS: " + Ped["RPT_OBSERVACIONES"].ToString() + System.Environment.NewLine + System.Environment.NewLine;
                MPROV = Ped["prov_clave"].ToString();
                MRAN = Ped["RCH_CLAVE"].ToString();
                MTAB = Ped["TBL_CLAVE"].ToString();
                mVAR = Ped["VARI_CLAVE"].ToString();
                mlin = Ped["lin_clave"].ToString();
            }

            Cadena = "SELECT PROV_NOMBRE FROM tb_cat_proveedor WHERE PROV_CLAVE = '" + MPROV + "'";
            cmnd2 = thisConnecion.CreateCommand();
            cmnd2.CommandText = Cadena;
            DetaRec = DetaRec + "Prov: " + Convert.ToString(cmnd2.ExecuteScalar()).Trim() + System.Environment.NewLine;
            Cadena = "SELECT RCH_NOMBRE FROM tb_cat_ranchos WHERE PROV_CLAVE = '" + MPROV + "' AND RCH_CLAVE = '" + MRAN + "'";
            cmnd2 = thisConnecion.CreateCommand();
            cmnd2.CommandText = Cadena;
            DetaRec = DetaRec + "Ran: " + Convert.ToString(cmnd2.ExecuteScalar()).Trim() + System.Environment.NewLine;
            Cadena = "SELECT TBL_NOMBRE FROM tb_cat_tablas WHERE PROV_CLAVE = '" + MPROV + "' AND RCH_CLAVE = '" + MRAN + "' AND TBL_CLAVE = '" + MTAB + "'";
            cmnd2 = thisConnecion.CreateCommand();
            cmnd2.CommandText = Cadena;
            DetaRec = DetaRec + "Tab: " + Convert.ToString(cmnd2.ExecuteScalar()).Trim() + System.Environment.NewLine;
            Cadena = "SELECT vari_nombre FROM tb_cat_variedad WHERE VARI_CLAVE = '" + mVAR + "' and lin_clave = '" + mlin + "'";
            cmnd2 = thisConnecion.CreateCommand();
            cmnd2.CommandText = Cadena;
            DetaRec = DetaRec + "Var: " + Convert.ToString(cmnd2.ExecuteScalar()).Trim() + System.Environment.NewLine + System.Environment.NewLine;
            thisConnecion.Close();
            MessageBox.Show(DetaRec, NomProd, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ReciboPTP(string recibo, string NomProd, string CveProd)
        {
            thisConnecion.Open();
            string MFOL = recibo.Trim().Substring(0, 6);
            string mtar = recibo.Trim().Substring(7, recibo.Trim().Length - 7);
            string Cadena = "";
            Cadena = "SELECT RECIBO FROM TB_DET_ETI_FINAL WHERE FOLIO = '" + MFOL + "' AND CVE_PROD = '" + CveProd + "' AND TARIMA = '" + mtar + "'";
            SqlCommand cmnd2 = thisConnecion.CreateCommand();
            cmnd2.CommandText = Cadena;
            SqlDataReader Ped;
            string Mrec = Convert.ToString(cmnd2.ExecuteScalar());
            if (Mrec.Trim().Length == 0)
                return;
            Cadena = "SELECT * FROM TB_DET_PROD_ODP WHERE ORDP_FOLIO = '" + MFOL + "' and RMP_RECIBO = '" + Mrec + "'";
            cmnd2 = thisConnecion.CreateCommand();
            cmnd2.CommandText = Cadena;
            Ped = cmnd2.ExecuteReader();
            string MRem = "";
            string Tipo = "";
            while (Ped.Read())
            {
                Tipo = Ped["RMP_TIPO"].ToString();
            }
            if (Tipo == "REM")
            {
                string NewRec = BuscaReem(Mrec).Trim();
                if (NewRec != Mrec)
                {
                    MRem = Mrec;
                    Mrec = NewRec;
                }

            }
            Cadena = "SELECT * FROM TB_MSTR_RECEPCION_MP WHERE RMP_RECIBO = '" + Mrec + "'";
            cmnd2 = thisConnecion.CreateCommand();
            cmnd2.CommandText = Cadena;
            SqlDataReader Reci;
            Reci = cmnd2.ExecuteReader();
            string MPROV = "", MRAN = "", MTAB = "", mLOT = "", mFEC = "", mOBS = "";
            while (Reci.Read())
            {
                MPROV = Reci["prov_clave"].ToString();
                MRAN = Reci["RCH_CLAVE"].ToString();
                MTAB = Reci["TBL_CLAVE"].ToString();
                mLOT = Reci["Mp_Cve_fecha"].ToString();
                mFEC = Reci["RMP_FECHA"].ToString();
                mOBS = Reci["rmp_observaciones"].ToString();
            }
            string DetaRec = "";
            DetaRec = (MRem.Trim().Length > 0) ? "Recibo Reempaque: " + MRem + System.Environment.NewLine : "";
            DetaRec = DetaRec + "Recibo: " + Mrec + "  Lote: " + mLOT + System.Environment.NewLine;
            DetaRec = DetaRec + "Fecha:" + mFEC + System.Environment.NewLine;
            Cadena = "SELECT PROV_NOMBRE FROM tb_cat_proveedor WHERE PROV_CLAVE = '" + MPROV + "'";
            cmnd2 = thisConnecion.CreateCommand();
            cmnd2.CommandText = Cadena;
            DetaRec = DetaRec + "Prov: " + Convert.ToString(cmnd2.ExecuteScalar()).Trim() + System.Environment.NewLine;
            Cadena = "SELECT RCH_NOMBRE FROM tb_cat_ranchos WHERE PROV_CLAVE = '" + MPROV + "' AND RCH_CLAVE = '" + MRAN + "'";
            cmnd2 = thisConnecion.CreateCommand();
            cmnd2.CommandText = Cadena;
            DetaRec = DetaRec + "Ran: " + Convert.ToString(cmnd2.ExecuteScalar()).Trim() + System.Environment.NewLine;
            Cadena = "SELECT TBL_NOMBRE FROM tb_cat_tablas WHERE PROV_CLAVE = '" + MPROV + "' AND RCH_CLAVE = '" + MRAN + "' AND TBL_CLAVE = '" + MTAB + "'";
            cmnd2 = thisConnecion.CreateCommand();
            cmnd2.CommandText = Cadena;
            DetaRec = DetaRec + "Tab: " + Convert.ToString(cmnd2.ExecuteScalar()).Trim() + System.Environment.NewLine + System.Environment.NewLine;
            DetaRec = DetaRec + mOBS;
            MessageBox.Show(DetaRec, NomProd, MessageBoxButtons.OK, MessageBoxIcon.Information);
            thisConnecion.Close();
        }

        public string BuscaReem(string Rec)
        {
            string Cadena = "SELECT * FROM TB_DET_PROD_TAR WHERE ORDE_FOLIO = '" + Rec + "'";
            SqlCommand cmnd2 = thisConnecion.CreateCommand();
            cmnd2.CommandText = Cadena;
            SqlDataReader Rempa;
            Rempa = cmnd2.ExecuteReader();
            string hay = "N";
            string Mrec = "";
            while (Rempa.Read())
            {
                string MTAR = Rempa["TARIMA"].ToString();
                string MORDP = Rempa["RMP_RECIBO"].ToString();
                string MPROD = Rempa["PROD_CLAVE"].ToString();
                Cadena = "SELECT * FROM TB_DET_ETI_FINAL WHERE FOLIO = '" + MORDP + "' AND CVE_PROD = '" + MPROD + "' AND TARIMA = '" + MTAR + "'";
                cmnd2 = thisConnecion.CreateCommand();
                cmnd2.CommandText = Cadena;
                SqlDataReader tar;
                tar = cmnd2.ExecuteReader();
                while (tar.Read())
                {
                    //MRem = Mrec;
                    Mrec = tar["RECIBO"].ToString();
                    hay = "S";
                }
                if (hay == "S")
                    break;
            }
            return Mrec;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

            LblFec.Text = "CADUCIDADES AL DÍA " + System.DateTime.Now.ToLongDateString().ToUpper();
            thisConnecion.Open();
            SqlCommand cmd = thisConnecion.CreateCommand();
            cmd.CommandText = "Select TOP 1 usu_login from tb_cat_historial_dia where nombre_maquina ='" + Environment.MachineName + "' AND fin_sesion IS NULL and sistema = 'SIPGAB' ORDER BY inicio_sesion DESC";
            user = Convert.ToString(cmd.ExecuteScalar());
            Int32 anio = DateTime.Now.Year;
            String Cadena = "SELECT semana, ano, fecha1, fecha2, generado, indica FROM tb_cat_semanas Where ano >= '" + (anio - 1).ToString() + "' and ano <= '" + (anio + 1).ToString() + "'";
            DataSet ds = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter(Cadena, thisConnecion);
            da.Fill(ds, "Semanas");
            Semanas = ds.Tables["Semanas"];
            thisConnecion.Close();
            CreaTable();
            Genera();
            Form.Close();
            DataGridViewCheckBoxColumn checkBoxColumn = new DataGridViewCheckBoxColumn();
            checkBoxColumn.HeaderText = "AUT";
            checkBoxColumn.Width = 45;
            checkBoxColumn.Name = "checkBoxColumn";
            DGDatos.Columns.Insert(18, checkBoxColumn);
            DGDatos.CellContentClick += new DataGridViewCellEventHandler(DGDatos_CellClick);


        }

        private void FormatoDatagrid()
        {
            for (int i = 0; i < Inven.Rows.Count; i++)
            {
                //MessageBox.Show(Vtas.Rows[i][4].ToString());
                //if ((Convert.ToInt32(Vtas.Rows[i][1].ToString())) + (Convert.ToInt32(Vtas.Rows[i][2].ToString())) - (Convert.ToInt32(Vtas.Rows[i][3].ToString())) - (Convert.ToInt32(Vtas.Rows[i][4].ToString())) < 0)
                //    DGDatos.Rows[i].DefaultCellStyle.BackColor = System.Drawing.Color.Red;
                //    GridDatos[5, i].Style.BackColor = System.Drawing.Color.Red;
                //if (Vtas.Rows[i][6].ToString() == "0" )
                //    GridDatos[6, i].Style.BackColor = System.Drawing.Color.Red;
                if (Inven.Rows[i]["Conse"].ToString() == "1")
                    //GridDatos[0,i].Style.BackColor = Color.Yellow;
                    DGDatos.Rows[i].DefaultCellStyle.BackColor = System.Drawing.Color.Cyan;
                if (Convert.ToInt32(Inven.Rows[i]["dias"]) <= 4 && Inven.Rows[i]["Conse"].ToString() == "2")
                    //GridDatos[0,i].Style.BackColor = Color.Yellow;
                    DGDatos.Rows[i].DefaultCellStyle.BackColor = System.Drawing.Color.Red;
                if (Convert.ToInt32(Inven.Rows[i]["dias"]) >= 5 && Convert.ToInt32(Inven.Rows[i]["dias"]) <= 11 && Inven.Rows[i]["Conse"].ToString() == "2")
                    DGDatos.Rows[i].DefaultCellStyle.BackColor = System.Drawing.Color.Orange;
                if (Convert.ToInt32(Inven.Rows[i]["dias"]) >= 11 && Convert.ToInt32(Inven.Rows[i]["dias"]) <= 15 && Inven.Rows[i]["Conse"].ToString() == "2")
                    DGDatos.Rows[i].DefaultCellStyle.BackColor = System.Drawing.Color.Yellow;
                if (Convert.ToInt32(Inven.Rows[i]["dias"]) >= 16 && Inven.Rows[i]["Conse"].ToString() == "2")
                    DGDatos.Rows[i].DefaultCellStyle.BackColor = System.Drawing.Color.ForestGreen;
                if (Inven.Rows[i]["PreAut"].ToString().Trim() == "A")
                    DGDatos.Rows[i].DefaultCellStyle.BackColor = System.Drawing.Color.Violet;
                if (Inven.Rows[i]["PreAut"].ToString().Trim() == "C")
                    DGDatos.Rows[i].DefaultCellStyle.BackColor = System.Drawing.Color.RoyalBlue;
                //if (Inven.Rows[i]["Conse"] == 1)
                //    DGDatos[0, i].Style.Font = new Font(GridDatos.DefaultCellStyle.Font, FontStyle.Bold);
                //if (Inven.Rows[i][8].ToString() == "          " || Inven.Rows[i][9].ToString() == "          ")
                //    DGDatos[0, i].Style.BackColor = System.Drawing.Color.Aquamarine;
                //if (Inven.Rows[i][1].ToString() != Inven.Rows[i][10].ToString())
                //    DGDatos[0, i].Style.Font = new Font(DGDatos.DefaultCellStyle.Font, FontStyle.Bold);

            }
        }

        private string Lote(string Fecha)
        {
            string Cad = "";
            foreach (DataRow Row in Semanas.Select("fecha1 <= '" + Fecha + "' AND fecha2 >= '" + Fecha + "'"))
            {
                Cad = Row["semana"].ToString() + "-" + Convert.ToDateTime(Fecha).ToString("ddd").ToUpper();
            }
            Cad = (Cad.Trim().Length > 0) ? Cad.Substring(0, 5) : "";
            return Cad;
        }

        private void timer1_Tick_1(object sender, EventArgs e)
        {
            if (Convert.ToInt32(LblAct.Text) == 0)
            {
                Genera();
                LblAct.Text = "900";
            }
            LblAct.Text = (Convert.ToInt32(LblAct.Text) - 1).ToString();

        }

        void ReporteExcel()
        {
            label32.Visible = true;
            progressBar1.Visible = true;
            progressBar1.Maximum = DGDatos.Rows.Count - 1;

            Excel.Range r;

            Microsoft.Office.Interop.Excel.Application excel = new Microsoft.Office.Interop.Excel.Application();
            excel.Application.Workbooks.Add();

            //int count = MiDataGrid.ColumnCount;
            excel.Cells[1, 1] = "Comercializadora GAB s.a. de c.v.";
            excel.Range[excel.Cells[1, 1], excel.Cells[1, 7]].Merge();
            excel.Cells[1, 1].HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
            excel.Cells[2, 1] = "MONITOR DE CADUCIDADES";
            excel.Range[excel.Cells[2, 1], excel.Cells[2, 7]].Merge();
            excel.Cells[2, 1].HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
            excel.Cells[3, 1] = "Control de Lotes por Fecha de Caducidad";
            excel.Range[excel.Cells[3, 1], excel.Cells[3, 7]].Merge();
            excel.Cells[3, 1].HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
            r = excel.Range[excel.Cells[3, 1], excel.Cells[3, 7]];
            r.Font.Size = 13;
            //r = excelWorksheet.get_Range("A1", "R1");
            //r.Font.Bold = true;
            excel.Cells[5, 2] = LblFec.Text;
            r = excel.get_Range("A1", "F5");
            r.Font.Bold = true;
            //excel.Cells[6, 4] = "PEDIDO"; excel.Cells[6, 5] = "SURTIDO";
            if (user == "PRODUCCION")
            {
                excel.Cells[7, 1] = "LOTE"; excel.Cells[7, 2] = "FECHA CADUCIDAD"; excel.Cells[7, 3] = "DIAS";
                excel.Cells[7, 4] = "CANTIDAD"; excel.Cells[7, 5] = "EXISTENCIA"; excel.Cells[7, 6] = "UBICACION"; excel.Cells[7, 7] = "TARIMA";
            }
            else
            {
                excel.Cells[7, 1] = "FOLIO"; excel.Cells[7, 2] = "FECHA ELABORACION"; excel.Cells[7, 3] = "LOTE"; excel.Cells[7, 4] = "FECHA CADUCIDAD"; excel.Cells[7, 5] = "DIAS/TEORICO";
                excel.Cells[7, 6] = "CANTIDAD/FISICO"; excel.Cells[7, 7] = "EXISTENCIA"; excel.Cells[7, 8] = "UBICACION"; excel.Cells[7, 9] = "PRESPLIT"; excel.Cells[7, 10] = "PESO ESTIM";
            }
            r = excel.Range[excel.Cells[7, 1], excel.Cells[7, 10]];
            r.Font.Bold = true;
            //for (i = 0; i < dataGridView1.Rows.Count; i++)
            //{
            //    dgc = dataGridView1.Rows[i].Cells[0];
            //    celda = ((String)dgc.Value) + "\r\n";
            //    textBox1.Text += celda.Replace(".", ",");
            //}

            //agrega las filas a excel

            DGDatos.SelectAll();
            DGDatos.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableWithoutHeaderText;
            Clipboard.SetDataObject(DGDatos.GetClipboardContent().GetText());

            excel.Cells[8, 1].Select();
            excel.ActiveSheet.paste();

            //int i = 8;
            //int j = 0;
            //foreach (DataGridViewRow row in DGDatos.Rows)
            //{
            //    //No.	Fecha	Turno	Sup. Carga	Temp	Hr. Llegó	Hr. Entro	Hr. Salio	Tiempo Total	Chofer	Destino	Ini. Carga	Fin. Carga	Tiempo Carga	Anden	Transporte	Placa Caja	Placa Trailer	Radio
            //    excel.Cells[i, 1] = " "+Convert.ToString(DGDatos.Rows[j].Cells["NOMBRE"].Value);
            //    excel.Cells[i, 2] = Convert.ToString(DGDatos.Rows[j].Cells["FECHAELA"].Value);
            //    excel.Cells[i, 3] = Convert.ToString(DGDatos.Rows[j].Cells["LOTE"].Value);
            //    excel.Cells[i, 4] = Convert.ToString(DGDatos.Rows[j].Cells["FECCAD"].Value);
            //    excel.Cells[i, 5] = Convert.ToString(DGDatos.Rows[j].Cells["DIAS"].Value);
            //    excel.Cells[i, 6] = Convert.ToString(DGDatos.Rows[j].Cells["EXISTENCIA"].Value);
            //    excel.Cells[i, 7] = Convert.ToString(DGDatos.Rows[j].Cells["CANTIDAD"].Value);
            //    //r = excel.Range[excel.Cells[i, 1], excel.Cells[i, 5]];
            //    //r.Interior.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.Yellow);
            //    i++;
            //    j++;
            //    progressBar1.PerformStep();
            //}
            excel.Columns.AutoFit();
            excel.Rows.AutoFit();
            progressBar1.Minimum = 0;
            progressBar1.Visible = false;
            label32.Visible = false;
            MessageBox.Show("Archivo Generado Con Exito!!!!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            excel.Visible = true;

        }

        private void BtnExcel_Click(object sender, EventArgs e)
        {
            if (ChkBD.Checked)
            {
                GeneraBD();
                ChkBD.Checked = false;
            }
            else
                ReporteExcel();
        }

        private void BtnFin_Click(object sender, EventArgs e)
        {
            DGDatos.CurrentCell = DGDatos.Rows[DGDatos.Rows.Count - 1].Cells[0];
        }

        private void BtnIni_Click(object sender, EventArgs e)
        {
            DGDatos.CurrentCell = DGDatos.Rows[1].Cells[0];
        }

        private void BtnAnt_Click(object sender, EventArgs e)
        {
            int Reg = DGDatos.CurrentRow.Index;
            int NewReg = 0;
            if (Reg - 20 < 0)
                NewReg = 1;
            else
                NewReg = Reg - 20;
            DGDatos.CurrentCell = DGDatos.Rows[NewReg].Cells[0];
        }

        private void BtnSig_Click(object sender, EventArgs e)
        {
            int Reg = DGDatos.CurrentRow.Index;
            int NewReg = 0;
            if (Reg + 20 > (DGDatos.Rows.Count - 1))
                NewReg = DGDatos.Rows.Count - 1;
            else
                NewReg = Reg + 20;
            DGDatos.CurrentCell = DGDatos.Rows[NewReg].Cells[0];
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            Genera();
            LblAct.Text = "900";
            DataGridViewCheckBoxColumn checkBoxColumn = new DataGridViewCheckBoxColumn();
            checkBoxColumn.HeaderText = "AUT";
            checkBoxColumn.Width = 45;
            checkBoxColumn.Name = "checkBoxColumn";
            DGDatos.Columns.Insert(18, checkBoxColumn);
        }

        private void BtnMapa_Click(object sender, EventArgs e)
        {
            FrmMapaUbica FrmMapa = new FrmMapaUbica();
            FrmMapa.ShowDialog(this);
            //FrmLocaliza FrmLoca = new FrmLocaliza();
            //FrmLoca.ShowDialog(this); 
        }

        private void BtnLoca_Click(object sender, EventArgs e)
        {
            FrmInvProd FrmInv = new FrmInvProd();
            FrmInv.Prod = Inven2.Copy();
            FrmInv.ShowDialog(this);
        }

        private void BtnProdCad_Click(object sender, EventArgs e)
        {
            Inven.Rows.Clear();
            DataRow[] rows = Inven2.Select("Dias <= 4 and conse = 2");
            foreach (DataRow row in rows)
                Inven.ImportRow(row);
            foreach (DataRow Row in Inven.Rows)
            {
                Row["Nombre"] = Row["NOMBRE"].ToString().Trim() + " -- " + Row["PROD"].ToString().Trim();
            }
            DataView DB = Inven.DefaultView;
            DB.Sort = "Prod, Conse, FechaCad ASC";
            Inven = DB.ToTable();
            DGDatos.Columns.Clear();
            DGDatos.DataSource = Inven;
            DataGridViewCheckBoxColumn checkBoxColumn = new DataGridViewCheckBoxColumn();
            checkBoxColumn.HeaderText = "AUT";
            checkBoxColumn.Width = 45;
            checkBoxColumn.Name = "checkBoxColumn";
            DGDatos.Columns.Insert(18, checkBoxColumn);
            DGDatos.CellContentClick += new DataGridViewCellEventHandler(DGDatos_CellClick);
            LblFec.Text = "PRODUCTO QUE YA CADUCO";
            //Formato();
        }

        private void BtnTodos_Click(object sender, EventArgs e)
        {
            PbCancel_Click(sender, e);
            LblFec.Text = "CADUCIDADES AL DÍA " + System.DateTime.Now.ToLongDateString().ToUpper();
            //Inven.Rows.Clear();
            //DataRow[] rows = Inven2.Select("FechaCad = '99991231'");
            //foreach (DataRow row in rows)
            //    Inven.ImportRow(row);
            //foreach (DataRow Row in Inven.Rows)
            //{
            //    Row["Nombre"] = Row["NOMBRE"].ToString().Trim() + " -- " + Row["PROD"].ToString().Trim();
            //}
            //DataView DB = Inven.DefaultView;
            //DB.Sort = "Prod, Conse, FechaCad ASC";
            //Inven = DB.ToTable();
            //DGDatos.DataSource = Inven;

        }

        private void BtnProdXCad_Click(object sender, EventArgs e)
        {
            Inven.Rows.Clear();
            DataRow[] rows = Inven2.Select("Dias > 4 and Dias <= 11 and conse = 2");
            foreach (DataRow row in rows)
                Inven.ImportRow(row);
            foreach (DataRow Row in Inven.Rows)
            {
                Row["Nombre"] = Row["NOMBRE"].ToString().Trim() + " -- " + Row["PROD"].ToString().Trim();
            }
            DataView DB = Inven.DefaultView;
            DB.Sort = "Prod, Conse, FechaCad ASC";
            Inven = DB.ToTable();
            DGDatos.Columns.Clear();
            DGDatos.DataSource = Inven;
            DataGridViewCheckBoxColumn checkBoxColumn = new DataGridViewCheckBoxColumn();
            checkBoxColumn.HeaderText = "AUT";
            checkBoxColumn.Width = 45;
            checkBoxColumn.Name = "checkBoxColumn";
            DGDatos.Columns.Insert(18, checkBoxColumn);
            DGDatos.CellContentClick += new DataGridViewCellEventHandler(DGDatos_CellClick);
            LblFec.Text = "PRODUCTO POR CADUCAR";
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            Segundo++;
        }

        private void LblPorce_DoubleClick(object sender, EventArgs e)
        {
            if (MessageBox.Show("INFORMACION CON DETALLE DE FOLIOS ?", "REPORTE", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.No)
            {
                Inven.Rows.Clear();
                DataRow[] rows = Inven2.Select("Nombre LIKE '%TOTAL%' AND DIAS <> CANTIDAD");
                foreach (DataRow row in rows)
                    Inven.ImportRow(row);
                foreach (DataRow Row in Inven.Rows)
                {
                    //Row["Nombre"] = Row["NOMBRE"].ToString().Trim() + " -- " + Row["PROD"].ToString().Trim();
                    Row["FecCad"] = "";
                }
                DataView DB = Inven.DefaultView;
                DB.Sort = "Prod, Conse, FechaCad ASC";
                Inven = DB.ToTable();
                DGDatos.DataSource = Inven;
                LblFec.Text = "DIFERENCIAS DE PRODUCTOS VS INV TEORICO";
            }
            else
            {
                Inven.Rows.Clear();
                DataTable Tmp = Inven.Clone();
                DataRow[] rows = Inven2.Select("Nombre LIKE '%TOTAL%' AND DIAS <> CANTIDAD");
                foreach (DataRow row in rows)
                    Tmp.ImportRow(row);
                foreach (DataRow Row in Tmp.Rows)
                {
                    string Prod = Row["CvePro"].ToString().Trim();
                    DataRow[] rows1 = Inven2.Select("CvePro = '" + Prod + "'");
                    foreach (DataRow row in rows1)
                        Inven.ImportRow(row);
                    //Row["FecCad"] = "";
                }
                DataView DB = Inven.DefaultView;
                DB.Sort = "Prod, Conse, FechaCad ASC";
                Inven = DB.ToTable();
                DGDatos.DataSource = Inven;
                LblFec.Text = "DIFERENCIAS DE PRODUCTOS VS INV TEORICO";
                //if (user == "PRODUCCION")
                //    FormatoProd();
                //else
                Formato();
            }
        }

        private void LblFisi_DoubleClick(object sender, EventArgs e)
        {
            if (MessageBox.Show("INFORMACION CON DETALLE DE FOLIOS ?", "REPORTE", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.No)
            {
                Inven.Rows.Clear();
                DataRow[] rows = Inven2.Select("Nombre LIKE '%TOTAL%' AND EXISTENCIA <> CANTIDAD");
                foreach (DataRow row in rows)
                    Inven.ImportRow(row);
                foreach (DataRow Row in Inven.Rows)
                {
                    //Row["Nombre"] = Row["NOMBRE"].ToString().Trim() + " -- " + Row["PROD"].ToString().Trim();
                    Row["FecCad"] = "";
                }
                DataView DB = Inven.DefaultView;
                DB.Sort = "Prod, Conse, FechaCad ASC";
                Inven = DB.ToTable();
                DGDatos.DataSource = Inven;
                LblFec.Text = "DIFERENCIAS DE PRODUCTOS VS INV FISICO";
            }
            else
            {
                Inven.Rows.Clear();
                DataTable Tmp = Inven.Clone();
                DataRow[] rows = Inven2.Select("Nombre LIKE '%TOTAL%' AND EXISTENCIA <> CANTIDAD");
                foreach (DataRow row in rows)
                    Tmp.ImportRow(row);
                foreach (DataRow Row in Tmp.Rows)
                {
                    string Prod = Row["CvePro"].ToString().Trim();
                    DataRow[] rows1 = Inven2.Select("CvePro = '" + Prod + "'");
                    foreach (DataRow row in rows1)
                        Inven.ImportRow(row);
                    //Row["FecCad"] = "";
                }
                DataView DB = Inven.DefaultView;
                DB.Sort = "Prod, Conse, FechaCad ASC";
                Inven = DB.ToTable();
                DGDatos.DataSource = Inven;
                LblFec.Text = "DIFERENCIAS DE PRODUCTOS VS INV FISICO";
                //if (user == "PRODUCCION")
                //    FormatoProd();
                //else
                Formato();
            }
        }

        private void LblAct_DoubleClick(object sender, EventArgs e)
        {
            Genera();
            DataTable Inven4 = Inven2.Copy();
            int TotReg = 0;
            thisConnecion.Open();
            foreach (DataRow row in Inven4.Rows)
            {
                if (Convert.ToInt32(row["Conse"]) != 2)
                    continue;
                if (Convert.ToInt32(row["Existencia"]) == Convert.ToInt32(row["Cantidad"]))
                    continue;
                string Mfol = row["nombre"].ToString().Substring(0, row["nombre"].ToString().IndexOf("-"));
                string Cadena = "SELECT sum(cajas) AS cajas FROM tb_det_embarque WHERE recibo = '" + Mfol + "' AND prod_clave = '" + row["cvepro"].ToString().Trim() + "' AND tarima = '" + row["tarima"] + "' AND Estatus = 'A'";
                SqlCommand cmd = new SqlCommand(Cadena, thisConnecion);
                string SurEmb = Convert.ToString(cmd.ExecuteScalar());
                int Sur = 0;
                Sur += (SurEmb.Trim().Length == 0) ? 0 : Convert.ToInt32(SurEmb);
                Cadena = "SELECT sum(cajas) AS cajas FROM tb_det_split WHERE no_lote = '" + Mfol + "' AND prod_clave = '" + row["cvepro"].ToString().Trim() + "' AND TARINI = " + row["tarima"] + " AND estatus = 'A'";
                cmd = new SqlCommand(Cadena, thisConnecion);
                string SurSplit = Convert.ToString(cmd.ExecuteScalar());
                Sur += (SurSplit.Trim().Length == 0) ? 0 : Convert.ToInt32(SurSplit);
                if (Convert.ToInt32(row["Existencia"]) - Sur != Convert.ToInt32(row["Cantidad"]))//(Sur != Convert.ToInt32(row["Cantidad"]))
                {
                    TotReg++;
                    row["FecCadTeo"] = Sur;
                    row["Lote"] = Sur;
                    row["Ubica"] = Convert.ToInt32(row["Existencia"]) - Sur;
                }
            }
            MessageBox.Show("Total de Registros " + TotReg.ToString(), "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            thisConnecion.Close();
            Inven.Rows.Clear();
            DataTable Tmp = Inven.Clone();
            DataRow[] rows = Inven4.Select("FecCadTeo <> ''");
            foreach (DataRow row in rows)
                Tmp.ImportRow(row);
            string Prod = "";
            foreach (DataRow Row in Tmp.Rows)
            {
                if (Prod != Row["CvePro"].ToString().Trim())
                {
                    Prod = Row["CvePro"].ToString().Trim();
                    string hay = "N";
                    foreach (DataRow row in Inven.Select("CvePro = '" + Prod + "' AND CONSE = 1"))
                        hay = "S";
                    if (hay == "N")
                    {
                        DataRow[] rows1 = Inven2.Select("CvePro = '" + Prod + "' AND CONSE = 1");
                        foreach (DataRow row in rows1)
                            Inven.ImportRow(row);
                    }
                }
                //Row["FecCad"] = "";
            }
            rows = Inven.Select("Conse = '1'");
            foreach (DataRow row in rows)
                Tmp.ImportRow(row);
            DataView DB = Tmp.DefaultView;
            DB.Sort = "Prod, Conse, FechaCad ASC";
            Inven = DB.ToTable();
            DGDatos.DataSource = Inven;
            LblFec.Text = "DIFERENCIAS DE CANTIDADES SURTIDAS X FOLIO";
        }

        public decimal Fn_PesoXRecibo(string mRecibo, string Mprod, string TipoRec, int MCant)
        {
            decimal mKilos = 0;
            string Cadena = "";
            SqlCommand cmd;
            SqlDataReader Info;
            //thisConnecion.Open();
            if (TipoRec == "PTC")
            {
                Cadena = "SELECT A.*, B.ENV_PESO,C.RPT_FECHA FROM tb_det_recepcion_pt A, tb_cat_envases B, TB_MSTR_RECEPCION_PT C  WHERE  A.rptd_estatus != 'C' AND " +
                                " A.RPT_RECIBO = '" + mRecibo + "' AND A.PROD_CLAVE = '" + Mprod + "' AND A.ENV_CLAVE = B.ENV_CLAVE AND A.RPT_RECIBO = C.RPT_RECIBO ";

                cmd = new SqlCommand(Cadena);
                cmd.Connection = thisConnecion;

                Info = cmd.ExecuteReader();


                while (Info.Read())
                {
                    //mKilos = mKilos + ((Convert.ToDecimal(Info["rptd_peso_bruto"]) - Convert.ToDecimal(Info["rptd_tara"]) - (Convert.ToDecimal(Info["rptd_tarimas"]) * 20) -  (Convert.ToDecimal(Info["ENV_PESO"]) * Convert.ToDecimal(Info["rptd_cantidad"]))) / Convert.ToDecimal(Info["rptd_cantidad"])) * Convert.ToDecimal(MCant);
                    mKilos = mKilos + ((Convert.ToDecimal(Info["rptd_peso_bruto"]) - Convert.ToDecimal(Info["rptd_tara"])) / Convert.ToDecimal(Info["rptd_cantidad"])) * Convert.ToDecimal(MCant);
                    DateTime mF = DateTime.Now;  //Convert.ToDateTime(Program.MyGlobal.PubFecEmb);
                    if (Convert.ToString(Info["PROD_CLAVE"]) == "02002ML00" || Convert.ToString(Info["PROD_CLAVE"]) == "02002BROFR" || Convert.ToString(Info["PROD_CLAVE"]) == "02BRCO2025")
                        mKilos = mKilos + (Fn_PesoHielo(Convert.ToDecimal(8.5), Convert.ToDateTime(Info["RPT_FECHA"]), mF) * MCant);
                    if (Info["PROD_CLAVE"].ToString() == "02002BRHEB")
                        mKilos = mKilos + Fn_PesoHielo(Convert.ToDecimal(4), Convert.ToDateTime(Info["RPT_FECHA"]), mF);
                }
            }
            else
            {
                Cadena = "SELECT B.PROD_CLAVE, C.PROD_NOMBRE, B.PROD_PESO_VAR,B.FODP_UNIDADES,C.PROD_PRESENTACION,D.ENV_PESO,E.HRP_PESO_NETO,E.HRP_NUM_UNIDADES,E.hrp_fecha FROM TB_DET_FINAL_ODP B, TB_CAT_PRODUCTO C,tb_cat_envases D, TB_HIST_RECEPCION E " +
                                " WHERE B.PROD_CLAVE = '" + Mprod + "' AND B.ORDP_FOLIO = '" + mRecibo + "' AND B.PROD_CLAVE = C.PROD_CLAVE AND C.PROD_PRESENTACION = D.ENV_CLAVE AND B.ORDP_FOLIO = E.hrp_recibo AND B.PROD_CLAVE = E.PROD_CLAVE";
                cmd = new SqlCommand(Cadena);
                cmd.Connection = thisConnecion;
                Info = cmd.ExecuteReader();
                while (Info.Read())
                {
                    decimal Mpe = 0;
                    if (Convert.ToDecimal(Info["PROD_PESO_VAR"]) > 0)
                        Mpe = Convert.ToDecimal(Info["PROD_PESO_VAR"]) * MCant;
                    else
                        Mpe = Convert.ToDecimal(Info["ENV_PESO"]) * MCant;

                    foreach (DataRow row in PesoProd.Select("Prod_Clave ='" + Info["PROD_CLAVE"].ToString() + "'"))
                        Mpe = (Convert.ToDecimal(row["env_peso"]) == 0) ? 1 : Convert.ToDecimal(row["env_peso"]);

                    decimal Muni = Convert.ToDecimal(Info["HRP_NUM_UNIDADES"]);
                    mKilos = mKilos + ((Convert.ToDecimal(Info["HRP_PESO_NETO"]) / Muni) * MCant) + (Mpe * MCant); // +Mpe;
                    //MKILOS = MKILOS + ((HRP_PESO_NETO / HRP_NUM_UNIDADES) * D) + (var_dec_env_peso * D)
                    if (Info["PROD_CLAVE"].ToString().Trim() == "02002ML00" || Info["PROD_CLAVE"].ToString() == "02002BROFR" || Info["PROD_CLAVE"].ToString() == "02BRCO2025")
                        mKilos = mKilos + (Fn_PesoHielo(Convert.ToDecimal(8.5), Convert.ToDateTime(Info["HRP_FECHA"]), DateTime.Now) * MCant);
                    if (Info["PROD_CLAVE"].ToString() == "02002BRHEB")
                        mKilos = mKilos + Fn_PesoHielo(Convert.ToDecimal(4), Convert.ToDateTime(Info["HRP_FECHA"]), DateTime.Now);
                }
            }
            //thisConnecion.Close();
            return mKilos;
        }

        public decimal Fn_PesoHielo(decimal peso, DateTime FecRec, DateTime FecEmb)
        {
            int MDIA = FecEmb.Subtract(FecRec).Days;
            decimal Mpeso = 0;
            switch (MDIA)
            {
                case 0:
                    Mpeso = peso;
                    break;
                case 1:
                    Mpeso = (peso * 85) / 100;
                    break;
                case 2:
                    Mpeso = (peso * 75) / 100;
                    break;
                case 3:
                    Mpeso = (peso * 50) / 100;
                    break;
                case 4:
                    Mpeso = (peso * 35) / 100;
                    break;
                case 5:
                    Mpeso = (peso * 20) / 100;
                    break;
                case 6:
                    Mpeso = (peso * 10) / 100;
                    break;
                default:
                    Mpeso = peso;
                    break;
            }
            return Mpeso;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Auth frmhijo = new Auth();
            frmhijo.ShowDialog();
            if (frmhijo.Valor.Trim() == "1")
            {
                BTNAUTORIZAR.Visible = true;
                txtmotivo.Visible = true;
                lblmot.Visible = true;
                panel2.Visible = true;
            }
            else
            {
                BTNAUTORIZAR.Visible = false;
                txtmotivo.Visible = false;
                lblmot.Visible = false;
                panel2.Visible = false;
            }
        }

        private void BtnAutTRA_Click(object sender, EventArgs e)
        {
            Inven.Rows.Clear();
            DataRow[] rows = Inven2.Select("PreAut = 'A'");
            foreach (DataRow row in rows)
                Inven.ImportRow(row);
            foreach (DataRow Row in Inven.Rows)
            {
                Row["Nombre"] = Row["NOMBRE"].ToString().Trim() + " -- " + Row["PROD"].ToString().Trim();
            }
            DataView DB = Inven.DefaultView;
            DB.Sort = "Prod, Conse, FechaCad ASC";
            Inven = DB.ToTable();
            DGDatos.Columns.Clear();
            DGDatos.DataSource = Inven;
            DataGridViewCheckBoxColumn checkBoxColumn = new DataGridViewCheckBoxColumn();
            checkBoxColumn.HeaderText = "AUT";
            checkBoxColumn.Width = 45;
            checkBoxColumn.Name = "checkBoxColumn";
            DGDatos.Columns.Insert(18, checkBoxColumn);
            DGDatos.CellContentClick += new DataGridViewCellEventHandler(DGDatos_CellClick);
            LblFec.Text = "PRODUCTO AUTORIZADO TRAILER";
        }

        private void btnAutCam_Click(object sender, EventArgs e)
        {
            Inven.Rows.Clear();
            DataRow[] rows = Inven2.Select("PreAut = 'C'");
            foreach (DataRow row in rows)
                Inven.ImportRow(row);
            foreach (DataRow Row in Inven.Rows)
            {
                Row["Nombre"] = Row["NOMBRE"].ToString().Trim() + " -- " + Row["PROD"].ToString().Trim();
            }
            DataView DB = Inven.DefaultView;
            DB.Sort = "Prod, Conse, FechaCad ASC";
            Inven = DB.ToTable();
            DGDatos.Columns.Clear();
            DGDatos.DataSource = Inven;
            DataGridViewCheckBoxColumn checkBoxColumn = new DataGridViewCheckBoxColumn();
            checkBoxColumn.HeaderText = "AUT";
            checkBoxColumn.Width = 45;
            checkBoxColumn.Name = "checkBoxColumn";
            DGDatos.Columns.Insert(18, checkBoxColumn);
            DGDatos.CellContentClick += new DataGridViewCellEventHandler(DGDatos_CellClick);
            LblFec.Text = "PRODUCTO AUTORIZADO CAMIONETAS";
        }

        private void DGDatos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int dias = 0;
            try
            {
                dias = Convert.ToInt32(DGDatos.Rows[e.RowIndex].Cells[5].Value.ToString().Trim());
            }
            finally { }
            ;


            /*if (e.RowIndex >= 0 && e.ColumnIndex == 18 && DGDatos.Rows[e.RowIndex].Cells[1].Value.ToString().Trim() != "" && dias < 12)
            {*/
            //Reference the GridView Row.
            DataGridViewRow row = DGDatos.Rows[e.RowIndex];

            //Set the CheckBox selection.
            row.Cells["checkBoxColumn"].Value = !Convert.ToBoolean(row.Cells["checkBoxColumn"].EditedFormattedValue);
            //}
        }

        private void BTNAUTORIZAR_Click(object sender, EventArgs e)
        {
            if (txtmotivo.Text.Length == 0)
            {
                MessageBox.Show("Favor de Ingresar un Motivo Valido");
                return;
            }

            if (RbtCamionetas.Checked == false && RbtTrailer.Checked == false)
            {
                MessageBox.Show("Favor de Selecionar si se autorizara para Omitir, o para Camionetas");
                return;
            }


            int i = 8;
            int j = 0;
            foreach (DataGridViewRow row in DGDatos.Rows)
            {
                string var_pro = DGDatos.Rows[j].Cells[10].Value.ToString().Trim();
                string var_tarima = DGDatos.Rows[j].Cells[14].Value.ToString().Trim();
                string Tipo = DGDatos.Rows[j].Cells[11].Value.ToString().Trim();
                string[] subs = DGDatos.Rows[j].Cells[0].Value.ToString().Trim().Split('-');
                string folio = subs[0].ToString().Trim();
                string valoractual = Convert.ToBoolean(DGDatos.Rows[j].Cells[18].Value).ToString();
                string consulta = "";
                //No.	Fecha	Turno	Sup. Carga	Temp	Hr. Llegó	Hr. Entro	Hr. Salio	Tiempo Total	Chofer	Destino	Ini. Carga	Fin. Carga	Tiempo Carga	Anden	Transporte	Placa Caja	Placa Trailer	Radio
                if (valoractual == "True")
                {
                    if (Tipo == "PTP")
                    {
                        consulta = "update tb_det_eti_final set preautorizado = 'A' Where folio = '" + folio + "' and cve_prod = '" + var_pro + "' and TARIMA = '" + var_tarima + "'";

                    }
                    else if (Tipo == "PTC")
                    {
                        consulta = "update tb_det_trazabilidad set preautorizado = 'A' Where Recibo = '" + folio + "' and prod_clave = '" + var_pro + "' and TARIMA = '" + var_tarima + "' and tipo = 'PTC'";

                    }

                    if (RbtCamionetas.Checked == true)
                    {
                        consulta = consulta.Replace("'A'", "'C'");
                    }


                    if (thisConnecion.State == ConnectionState.Closed)
                    {
                        thisConnecion.Open();
                    }
                    SqlCommand cmnd1 = thisConnecion.CreateCommand();
                    cmnd1.CommandText = consulta;
                    SqlDataReader reader1 = cmnd1.ExecuteReader();



                    string cadenaregmov = "insert into tb_registro_movimientos (fecha, nom_compu, nom_usu, tipo_mov, op_clave, folio, detalle, sistema, mov_folio, Arm_solicita, usuario_autoriza, obs) " +
                                "Values(GETDATE(),'" + Environment.MachineName.Trim() + "','" + Utilerias.Class1.Usu_login + "','PreAutor','3.18','" + folio + "', 'PREAUTORIZACION FOLIO " + folio + ", Producto: " + var_pro + " , Tarima: " + var_tarima + " Motivo: " + txtmotivo.Text + "', 'SISGAB', '" + folio + "', '', '' , '" + txtmotivo.Text + "')";
                    SqlCommand cmdent = new SqlCommand(cadenaregmov, thisConnecion);
                    cmdent.ExecuteNonQuery();
                    if (thisConnecion.State == ConnectionState.Open)
                    {
                        thisConnecion.Close();
                    }
                }
                j++;
            }
            BTNAUTORIZAR.Visible = false;
            txtmotivo.Visible = false;
            lblmot.Visible = false;
            panel2.Visible = false;
            Genera();
            LblAct.Text = "900";
            DataGridViewCheckBoxColumn checkBoxColumn = new DataGridViewCheckBoxColumn();
            checkBoxColumn.HeaderText = "AUT";
            checkBoxColumn.Width = 45;
            checkBoxColumn.Name = "checkBoxColumn";
            DGDatos.Columns.Insert(18, checkBoxColumn);
        }

        private void GeneraBD()
        {
            label32.Visible = true;
            progressBar1.Visible = true;
            progressBar1.Maximum = DGDatos.Rows.Count - 1;

            dataGridView1.DataSource = DBInven;


            Excel.Range r;

            Microsoft.Office.Interop.Excel.Application excel = new Microsoft.Office.Interop.Excel.Application();
            excel.Application.Workbooks.Add();

            int Tope = 20000;
            int ii = 0; int jj = dataGridView1.Rows.Count, xx = 0;
            if (dataGridView1.Rows.Count > Tope)
            {
                do
                {
                    if (ii + Tope > jj)
                        ii = jj;
                    else
                        ii += Tope;
                    for (int ini = xx; ini < ii; ini++)
                        dataGridView1.Rows[ini].Selected = true;
                    dataGridView1.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableWithoutHeaderText;
                    Clipboard.SetDataObject(dataGridView1.GetClipboardContent().GetText());
                    excel.ActiveSheet.Cells[xx + 2, 1].Select();
                    excel.ActiveSheet.Paste();
                    //for (int ini = xx; ini < ii; ini++)
                    //    dataGridView1.Rows[ini].Selected = false;
                    dataGridView1.ClearSelection();
                    xx += Tope;
                } while (ii < jj);
            }
            else
            {
                dataGridView1.SelectAll();
                dataGridView1.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableWithoutHeaderText;
                Clipboard.SetDataObject(dataGridView1.GetClipboardContent().GetText());
                excel.ActiveSheet.Cells[2, 1].Select();
                excel.ActiveSheet.Paste();
            }
            //MessageBox.Show("worksheet");
            excel.ActiveSheet.Name = "Datos";
            for (int i = 0; i < dataGridView1.ColumnCount; i++)
                excel.ActiveSheet.Cells[1, i + 1] = dataGridView1.Columns[i].HeaderText.ToString();
            excel.Application.Columns.AutoFit();
            int fila_ultima = dataGridView1.Rows.Count;
            int columna_ultima = dataGridView1.ColumnCount;
            //if (fila_ultima > 65000)
            //    fila_ultima = 65000;


            excel.Columns.AutoFit();
            excel.Rows.AutoFit();
            progressBar1.Minimum = 0;
            progressBar1.Visible = false;
            label32.Visible = false;
            MessageBox.Show("Archivo Generado Con Exito!!!!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            excel.Visible = true;
        }

    }
}
