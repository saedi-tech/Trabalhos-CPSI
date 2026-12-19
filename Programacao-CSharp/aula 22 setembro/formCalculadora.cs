using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace aula_22_setembro
{
    public partial class formCalculadora : Form
    {
        public formCalculadora()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void formCalculadora_Load(object sender, EventArgs e)
        {

        }

        private void btnSoma_Click(object sender, EventArgs e)
        {
            double v1, v2, soma;
            bool conversionSuccess = false;
            conversionSuccess = double.TryParse(txtValor1.Text, out v1);
            if (conversionSuccess == false)
            {
                MessageBox.Show("Defina número para Valor 1");
                txtValor1.SelectAll();
                txtValor1.Focus();
                return;
            }
            conversionSuccess = double.TryParse(txtValor2.Text, out v2);
            if (conversionSuccess == false)
            {
                MessageBox.Show("Defina número para Valor 2");
                txtValor2.SelectAll();
                txtValor2.Focus();
                return;
            }
            soma = v1 + v2;
            txtResultado.Text = soma.ToString();
        }

        private void btnSubtracao_Click(object sender, EventArgs e)
        {
            double v1, v2, sub;
            bool conversionSuccess = false;
            conversionSuccess = double.TryParse(txtValor1.Text, out v1);
            if (conversionSuccess == false)
            {
                MessageBox.Show("Defina número para Valor 1");
                txtValor1.SelectAll();
                txtValor1.Focus();
                return;
            }
            conversionSuccess = double.TryParse(txtValor2.Text, out v2);
            if (conversionSuccess == false)
            {
                MessageBox.Show("Defina número para Valor 2");
                txtValor2.SelectAll();
                txtValor2.Focus();
                return;
            }
            sub = v1 - v2;
            txtResultado.Text = sub.ToString();
        }

        private void btnMultiplicacao_Click(object sender, EventArgs e)
        {
            double v1, v2, mult;
            bool conversionSuccess = false;
            conversionSuccess = double.TryParse(txtValor1.Text, out v1);
            if (conversionSuccess == false)
            {
                MessageBox.Show("Defina número para Valor 1");
                txtValor1.SelectAll();
                txtValor1.Focus();
                return;
            }
            conversionSuccess = double.TryParse(txtValor2.Text, out v2);
            if (conversionSuccess == false)
            {
                MessageBox.Show("Defina número para Valor 2");
                txtValor2.SelectAll();
                txtValor2.Focus();
                return;
            }
            mult = v1 * v2;
            txtResultado.Text = mult.ToString();
        }

        private void btnDivisao_Click(object sender, EventArgs e)
        {
            double v1, v2, divi;
            bool conversionSuccess = false;
            conversionSuccess = double.TryParse(txtValor1.Text, out v1);
            if (conversionSuccess == false)
            {
                MessageBox.Show("Defina número para Valor 1");
                txtValor1.SelectAll();
                txtValor1.Focus();
                return;
            }
            conversionSuccess = double.TryParse(txtValor2.Text, out v2);
            if (conversionSuccess == false)
            {
                MessageBox.Show("Defina número para Valor 2");
                txtValor2.SelectAll();
                txtValor2.Focus();
                return;
            }
            divi = v1 / v2;
            txtResultado.Text = divi.ToString();
        }
    }
}
