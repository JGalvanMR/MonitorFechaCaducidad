using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace MonitorFechaCaducidad
{
    public partial class FrmMapaUbica : Form
    {
        public FrmMapaUbica()
        {
            InitializeComponent();
            //this.Height =  Screen.PrimaryScreen.Bounds.Height; //Obtiene el alto de la pantalla principal en pixeles.
            //this.Width =  Screen.PrimaryScreen.Bounds.Width; //Obtiene el ancho de la pantalla principal en 
            this.Height = Screen.PrimaryScreen.WorkingArea.Height; //Obtiene el alto de la pantalla principal DEL AREA DE TRABAJO en pixeles.
            this.Width = Screen.PrimaryScreen.WorkingArea.Width; //Obtiene el ancho de la pantalla principal DEL AREA DE TRABAJO 
        }

        private void FrmMapaUbica_Load(object sender, EventArgs e)
        {
            string ruta = Directory.GetCurrentDirectory();
            ruta += "\\Camaras.jpg";
            if (File.Exists(ruta))
            {
                PtbMapa.Image = System.Drawing.Bitmap.FromFile(ruta);
            }
            string ruta1 = @"C:\SisGabWeb\Camaras.jpg";
            PtbMapa.Image = System.Drawing.Bitmap.FromFile(ruta1);
        }
    }
}
