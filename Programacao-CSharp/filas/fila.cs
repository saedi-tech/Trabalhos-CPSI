using System;
using System.Collections;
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
    public partial class fila : Form
    {
        public fila()
        {
            InitializeComponent();
        }

        private void fila_Load(object sender, EventArgs e)
        {

        }
        struct aluno
        {
            public string nome;
            public int n_processo;
            public int idade;
            public string morada;
        }
        Queue<aluno> alunos = new Queue<aluno> ();
        private void inserir_Click(object sender, EventArgs e)
        {
            
           aluno x = new aluno ();
            if (txtnome.Text != "" && txtnprocesso.Text != "" && txtidade.Text != "" && txtmorada.Text != "")
            {
                //alunos.Enqueue(txtnome.Text);
                //txtnome.Text = "";
                //alunos.Enqueue(txtnprocesso.Text);
                //txtnprocesso.Text = "";
                //alunos.Enqueue(txtidade.Text);
                //txtidade.Text = "";
                //alunos.Enqueue(txtmorada.Text);
                //txtmorada.Text = "";
                x.nome = txtnome.Text;
                x.n_processo = Convert.ToInt16(txtnprocesso.Text);
                x.idade = Convert.ToInt16(txtidade.Text);
                x.morada = txtmorada.Text;
                alunos.Enqueue(x);
                atualiza_grid();
            }
            else
                MessageBox.Show("Falta de informação!!!");
        }
        private void atualiza_grid()
        {
            int[] linha = new int[5];
            dataGridView1.Rows.Clear();
            foreach (aluno x in alunos )
            {
                linha[0] = Convert.ToInt16(x.nome);
                linha[1] = Convert.ToInt16(x.n_processo);
                linha[2] = x.idade;
                linha[3] = Convert.ToInt16(x.morada);
                dataGridView1.Rows.Add(x);
            }

        }
    }
}
