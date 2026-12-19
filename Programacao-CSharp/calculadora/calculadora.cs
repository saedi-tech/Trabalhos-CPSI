using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace calculadora
{
    public partial class calculadora : Form
    {
        public int conta = 0;
        string ecra = "";
        int tecla;
        char operacao;
        public calculadora()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void del_Click(object sender, EventArgs e)
        {
            Num1.Text = " ";
            Num2.Text = " ";
            result.Text = " ";
        }

        private void soma_Click(object sender, EventArgs e)
        {
            if (Num1.Text != "" && Num2.Text != "")
            {
                conta = Convert.ToInt16(Num1.Text) + Convert.ToInt16(Num1.Text);
                result.Text = Convert.ToString(conta);
            }
            else
                MessageBox.Show("Falta valores");

        }
        
        private void subtracao_Click(object sender, EventArgs e)
        {
            if (Num1.Text != "" && Num2.Text != "")
            {
                conta = Convert.ToInt16(Num1.Text) - Convert.ToInt16(Num1.Text);
                result.Text = Convert.ToString(conta);
            }
            else
                MessageBox.Show("Falta valores");

        }

        private void divisao_Click(object sender, EventArgs e)
        {
            if (Num1.Text != "" && Num2.Text != "")
            {
                conta = Convert.ToInt16(Num1.Text) / Convert.ToInt16(Num1.Text);
                result.Text = Convert.ToString(conta);
            }
            else
                MessageBox.Show("Falta valores");
        }

        private void multiplicacao_Click(object sender, EventArgs e)
        {
            if (Num1.Text != "" && Num2.Text != "")
            {
                conta = Convert.ToInt16(Num1.Text) * Convert.ToInt16(Num1.Text);
                result.Text = Convert.ToString(conta);
            }
            else
                MessageBox.Show("Falta valores");
        }

        private void Num1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Num2_TextChanged(object sender, EventArgs e)
        {

        }

        private void result_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
