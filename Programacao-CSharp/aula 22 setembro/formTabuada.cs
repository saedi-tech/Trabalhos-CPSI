using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace aula_22_setembro
{
    public partial class formTabuada : Form
    {
        public formTabuada()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {

            int numero = (int)numericUpDown1.Value;

            label_tabuada.Text = "";


            for (int i = 1; i <= 10; i++)
            {
                int resultado = numero * i;

                label_tabuada.Text += $"{i} * {numero} = {resultado}\n";
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            numericUpDown1.Value = 1;
            label_tabuada.Text = "";
        }
    }
}
