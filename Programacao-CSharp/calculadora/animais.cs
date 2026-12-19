using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace calculadora
{
    public partial class animais : Form
    {
        public animais()
        {
            InitializeComponent();
        }

        private void animais_Load(object sender, EventArgs e)
        {

        }
        struct animal
        {
            public int num;
            public string nome, raca, cor, datanasc, obs;
            public double altura, peso;
        }
        animal[] vetor = new animal[10];

        private void gravar_Click(object sender, EventArgs e)
        {
            animal x = new animal();
            //if/* (nome_textBox.Text != "" && numero_txt.Text != "" && peso_textBox.Text != "" && raca_textBox.Text != "" && altura_textBox.Text != "" && cor_textBox )*/
            //{ 
            //}
        }

        private void Nome_txt(object sender, EventArgs e)
        {
            
        }

        private void numero_txt(object sender, EventArgs e)
        {

        }

        private void peso_txt(object sender, EventArgs e)
        {

        }

        private void raca_txt(object sender, EventArgs e)
        {

        }

        private void altura_txt(object sender, EventArgs e)
        {

        }

        private void Cor_txt(object sender, EventArgs e)
        {

        }

        private void nascimento_txt(object sender, EventArgs e)
        {

        }

        private void observacao_txt(object sender, EventArgs e)
        {

        }

        private void nome_textBox(object sender, EventArgs e)
        {

        }

        private void numero_textBox(object sender, EventArgs e)
        {

        }

        private void peso_textBox(object sender, EventArgs e)
        {

        }

        private void raca_textBox(object sender, EventArgs e)
        {

        }

        private void altura_textBox(object sender, EventArgs e)
        {

        }

        private void cor_textBox(object sender, EventArgs e)
        {

        }

        private void nascimento_textBox(object sender, EventArgs e)
        {

        }

        private void observacao_textBox(object sender, EventArgs e)
        {

        }
    }
}
