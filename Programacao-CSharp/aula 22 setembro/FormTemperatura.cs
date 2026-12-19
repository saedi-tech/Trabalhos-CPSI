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
    public partial class FormTemperatura : Form
    {
        public FormTemperatura()
        {
            InitializeComponent();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void FormTemperatura_Load(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void btnConverter_Click(object sender, EventArgs e)
        {
            double valor = 0, resultado = 0;

            double.TryParse(txtTempConv.Text, out valor);

            //Converter de Celsius para...
            if (radiobtndeCelsius.Checked == true)
            {
                if (radiobtnparaFahre.Checked == true)
                {
                    resultado = valor * 1.8 + 32;
                    txtResultado.Text = resultado.ToString();
                    return;
                }
                if (radiobtnparaKelvin.Checked == true)
                {
                    resultado = valor + 273.5;
                    txtResultado.Text = resultado.ToString();
                    return;
                }
                if (radiobtnparaCelsius.Checked)
                {
                    txtResultado.Text = valor.ToString();
                }
            }
            //Converter de Fahrennheit para...
            if (radiobtnparaFahre.Checked == true)
            {
                if (radiobtnparaCelsius.Checked == true)
                {
                    resultado = (valor - 32) * 5 / 9;
                    txtResultado.Text = resultado.ToString();
                    return;
                }
                if (radiobtnparaKelvin.Checked == true)
                {
                    resultado = (valor + 459.67) * (5.0 / 9.0);
                    txtResultado.Text = resultado.ToString();
                    return;
                }
                if (radiobtnparaFahre.Checked)
                {
                    txtResultado.Text = valor.ToString();
                }
            }

            //Converter de Kelvin para...
            if (radiobtndeKelvin.Checked == true)
            {
                if (radiobtnparaCelsius.Checked == true)
                {
                    resultado = valor - 273.15;
                    txtResultado.Text = resultado.ToString();
                    return;
                }
                if (radiobtnparaKelvin.Checked == true)
                {
                    resultado = valor * (9 / 5) - 459.67;
                    txtResultado.Text = txtResultado.ToString();
                    return;
                }
                if (radiobtnparaFahre.Checked)
                {
                    txtResultado.Text = valor.ToString();
                }





            }
        }
    }
}
