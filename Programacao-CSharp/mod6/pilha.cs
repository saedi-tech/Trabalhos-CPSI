using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace mod6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void atualiza_grid()
        {
            dataGridView1.Rows.Clear();
            foreach(string y in x)
            {
                dataGridView1.Rows.Add(y);
            }
        }
        private void eliminar_Click(object sender, EventArgs e)
        {
            if (x.Count > 0)
            {
                x.Pop();
                atualiza_grid();
            }
            else
                MessageBox.Show("A pilha está vazia!");
               
            
        }

        Stack<string> x = new Stack<string>();

        private void inserir_Click(object sender, EventArgs e)
        {
            if (txtnome.Text != "")
            {

                x.Push(txtnome.Text);
                txtnome.Text = "";
                atualiza_grid();


            }
            else
                MessageBox.Show("Informação incompleta!");
        }

        private void m_topo_Click(object sender, EventArgs e)
        {
            if (x.Count > 0)
            {
                MessageBox.Show(x.Peek());
            }
            else
                MessageBox.Show("A pilha está vazia!");

        }

        private void contar_Click(object sender, EventArgs e)
        {
            if (x.Count > 0)
            {
                MessageBox.Show(x.Count().ToString());
            }
            else
                MessageBox.Show("A pilha está vazia!");

        }
    }
}
