using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PARoIMPAR
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnChequear_Click(object sender, EventArgs e) {

            try{
                int numero = int.Parse(txtNumero.Text);

                for (int i = 1; i <= numero; i++)
                if (numero % 2 == 0) {
                    lblRespuesta.Text = $"El numero {i} es par";
                 }
                else {
                    lblRespuesta.Text = $"El numero {i} es Impar";
                 }
            }
            catch (Exception error) {
                lblRespuesta.Text = "Error " + error.Message;
            }

            
        }

        private void label1_Click_2(object sender, EventArgs e)
        {

        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNumero.Clear();
            lblRespuesta.Text = "";
        }
    }
}
