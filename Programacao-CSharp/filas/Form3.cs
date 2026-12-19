using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace filas
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }
        struct refugiados 
        {  
            public string nome;
            public int nascimento;
            public string cidade;
            public string apelido;
        }
        Stack <refugiados> stack = new Stack<refugiados>();
        
        private void inserir_Click(object sender, EventArgs e)
        {
            refugiados x = new refugiados();
            if (txtnome.Text != "" && txtnascimento.Text != "" && txtcidade.Text != "" && txtapelido.Text != "")
            {
                x.nome = txtnome.Text;
                x.nascimento = Convert.ToInt16(txtnascimento.Text);
                x.cidade = txtcidade.Text;
                x.cidade= txtcidade.Text;
                stack.Push(x);
                atualiza_grid();
            }
            else
                MessageBox.Show("Falta de informação!!!");
        }
        private void atualiza_grid()
        {
            string[] linha = new string[5];
            dataGridView1.Rows.Clear();
            foreach (refugiados y in stack)
            {
                linha[0] = y.nome;
                linha[1] = y.apelido;
                linha[2] = y.cidade;
                linha[3] = y.nascimento.ToString();
                dataGridView1.Rows.Add(linha);
            }

        }

        private void list_apelido_Click(object sender, EventArgs e)
        {
            string[] linha = new string[5];
            dataGridView2.Rows.Clear();
            foreach (refugiados x in stack)
            {
                if (x.apelido == txtprocurar.Text)
                {
                    linha[0] = x.nome;
                    linha[1] = x.apelido;
                    linha[2] = x.cidade;
                    linha[3] = x.nascimento.ToString();
                    dataGridView2.Rows.Add(linha);
                }
                else
                    MessageBox.Show("O apelido não existe");
            }
        }

        private void procurar_Click(object sender, EventArgs e)
        {
            string[] linha = new string[5];
            dataGridView2.Rows.Clear();
            foreach (refugiados x in stack)
            {
                if (x.nome == txtprocurar.Text)
                {
                    linha[0] = x.nome;
                    linha[1] = x.apelido;
                    linha[2] = x.cidade;
                    linha[3] = x.nascimento.ToString();
                    dataGridView2.Rows.Add(linha);
                }
                else
                    MessageBox.Show("O nome não existe");
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
