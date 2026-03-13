using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace MonitorFechaCaducidad
{
    static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Utilerias.Class1.validar_ip();
            Application.Run(new Form1());
        }

        //static string connectionString = "Data Source=201.120.60.21,2351;Initial Catalog=GAB_Irapuato;Connect Timeout=130;User ID=sa; MultipleActiveResultSets=True";
        //static string connectionString = "Data Source=GABIRA1\\SQL2005;Initial Catalog=GAB_Irapuato;Connect Timeout=30;User ID=sa; MultipleActiveResultSets=True";
        //static string connectionStringDBGAB = "Data Source=GABIRA1\\SQL2005;Initial Catalog=DBGAB;Connect Timeout=30;User ID=sa; MultipleActiveResultSets=True";

        
        static SqlConnection cn1 = new SqlConnection(Utilerias.Class1.ConnectionString);

        public class MyGlobal
        {
            public static string PubProd = "";
            public static string PubNom = "";
            public static string PubTar = "";
            public static string PubRecibo = "";
            public static string PubCadena = "";
        }
    }
}
