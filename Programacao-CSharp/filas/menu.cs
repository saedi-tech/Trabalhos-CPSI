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
    public partial class menu : Form
    {
        public menu()
        {
            InitializeComponent();
        }

        private void inserir_Click_Click(object sender, EventArgs e)
        {
            //data x = new data();
            //x.Show();
        }

        private void eliminar_Click_Click(object sender, EventArgs e)
        {
            Form1 x = new Form1();
            x.Show();
        }

        private void lista_Click(object sender, EventArgs e)
        {
            Form3 x = new Form3();
            x.Show();
        }

        private void contar_Click_Click(object sender, EventArgs e)
        {
            fila x = new fila();
            x.Show();
        }
    }
}
