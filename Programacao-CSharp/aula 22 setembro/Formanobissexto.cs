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
    public partial class Formanobissexto : Form
    {
        public Formanobissexto()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int ano;
            bool conversionSuccess = false;

            conversionSuccess = int.TryParse(txtAno.Text, out ano);

            if (conversionSuccess == false)
            {
                MessageBox.Show("Defina um ano válido");
                txtAno.SelectAll();
                txtAno.Focus();
                return;
            }

            if (ano % 400 == 0)
            {
                txtResultado.Text = "O ano é bissexto";
            }
            else if (ano % 4 == 0 && ano % 100 != 0)
            {
                txtResultado.Text = "O ano é bissexto";
            }
            else
            {
                txtResultado.Text = "O ano não é bissexto";
            }
        }
    }
}
