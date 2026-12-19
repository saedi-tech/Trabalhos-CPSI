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
    public partial class produtos : Form
    {
        public produtos()
        {
            InitializeComponent();
        }
        struct produtos1 
        {
            public string nome;
            public int codigo;
            public int data_valid;
            public string fabricante;
            public string local_fabrico;
        }
        produtos1[] v = new produtos1[5];
        int indice = 0;


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int r = dataGridView1.CurrentCell.RowIndex;
            //MessageBox.Show(Convert.ToString(r));
            produtos1 x = new produtos1();
            x = v[r];
            txtcodigo.Text = Convert.ToString(x.codigo);
            txtnome.Text = x.nome;
            txtdatavalid.Text = Convert.ToString(x.data_valid);
            txtfabri.Text = x.fabricante;
            txtloc.Text = x.local_fabrico;
        }

        private void produtos_Load(object sender, EventArgs e)
        {

        }

        private void gravar_Click(object sender, EventArgs e)
        {
            produtos1 x = new produtos1();
            if (indice < 10)
            {
                if (txtnome.Text != "" && txtcodigo.Text != "" && txtdatavalid.Text != "" && txtfabri.Text != "" && txtloc.Text != "")
                {
                    
                    x.nome = txtnome.Text;
                    x.codigo = Convert.ToInt32(txtcodigo.Text);
                    x.fabricante = txtfabri.Text;
                    x.local_fabrico = txtloc.Text;
                    x.data_valid = Convert.ToInt32(txtdatavalid.Text);

                    v[indice] = x;
                    indice++;
                    atualiza_grid();
                    Limpa();
                }
                else
                    MessageBox.Show("Informação incompleta!");
            }
            else
                MessageBox.Show("Vetor cheio!");
        }
        private void Limpa()
        {
            txtcodigo.Text = "";
            txtnome.Text = "";
            txtdatavalid.Text = "";
            txtloc.Text = "";
            txtfabri.Text = "";
        }

        private void atualiza_grid()
        {
            produtos1 x = new produtos1();

            string[] grid = new string[5];
            dataGridView1.Rows.Clear();
            for (int i = 0; i < indice; i++)
            {
                x = v[i];
                grid[0] = x.nome;
                grid[1] = Convert.ToString(x.codigo);
                grid[2] = Convert.ToString(x.data_valid);
                grid[3] = x.fabricante;
                grid[4] = x.local_fabrico;
                dataGridView1.Rows.Add(grid);
            }
        }

        private void txtnome_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
