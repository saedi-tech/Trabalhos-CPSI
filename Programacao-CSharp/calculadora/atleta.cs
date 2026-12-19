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
    public partial class Atleta : Form
    {
        public Atleta()
        {
            InitializeComponent();
        }
        struct atleta
        {
            public string nome;
            public int codigo;
            public double altura;
            public double peso;
            public double imc;
        }
        atleta[] v = new atleta[5];
        int indice = 0;
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int r = dataGridView1.CurrentCell.RowIndex;
            //MessageBox.Show(Convert.ToString(r));
            atleta x = new atleta();
            x = v[r];
            txtcodigo.Text = Convert.ToString(x.codigo);
            txtnome.Text = x.nome;
            txtaltura.Text = Convert.ToString(x.altura);
            txtpeso.Text = Convert.ToString(x.peso);
        }

        private void Gravar_Click(object sender, EventArgs e)
        {
            atleta x = new atleta();
            if (indice < 10)
            {
                if (txtnome.Text != "" && txtcodigo.Text != "" && txtaltura.Text != "" && txtpeso.Text != "")
                {

                    x.nome = txtnome.Text;
                    x.codigo = Convert.ToInt16(txtcodigo.Text);
                    x.peso = Convert.ToInt16(txtpeso.Text);
                    x.altura= Convert.ToInt16(txtaltura.Text);

                    v[indice] = x;
                    indice++;
                    atualiza_grid();
                    
                }
                else
                    MessageBox.Show("Informação incompleta!");
            }
            else
                MessageBox.Show("Vetor cheio!");
        }

        private void atualiza_grid()
        {
            atleta x = new atleta();

            string[] grid = new string[5];
            dataGridView1.Rows.Clear();
            for (int i = 0; i < indice; i++)
            {
                x = v[i];
                grid[0] = x.nome;
                grid[1] = Convert.ToString(x.codigo);
                grid[2] = Convert.ToString(x.altura);
                grid[3] = Convert.ToString(x.peso);
                grid[4] = Convert.ToString(x.imc);
                dataGridView1.Rows.Add(grid);
            }
        }

    }
}
