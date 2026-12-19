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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        Queue<string> dados = new Queue<string>();
        private void inserir_Click_Click(object sender, EventArgs e)
        {
            if (txtnome.Text != "" && txtnascimento.Text != "" && txtaltura.Text != "" )
            {
                dados.Enqueue(txtnome.Text);
                txtnome.Text = "";
                //atualiza_grid();
            }
            else
                MessageBox.Show("Falta de informação!!!");
        }
        //private void atualiza_grid()
        //{
        //    dataGridView1.Rows.Clear();
        //    foreach (string x in dat)
        //    {
        //        dataGridView1.Rows.Add(x);
        //    }

        //}

        private void txtnome_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
