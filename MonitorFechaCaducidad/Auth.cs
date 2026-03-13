using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace MonitorFechaCaducidad
{
    public partial class Auth : Form
    {
        public Auth()
        {
            InitializeComponent();
        }
        string valor = "";

        public string Valor
        {
            get { return valor; }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (pass.Text.Trim() == "CAMFRI2024" || pass.Text.Trim() == "RURR2024")
            {
                valor = "1";
                this.Close();
            }
            else
            {
                MessageBox.Show("Contraseña Incorrecta, Vuelva a intentarlo");
                pass.Text = "";
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
