using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace mod_7
{
    public partial class menu : Form
    {
        public menu()
        {
            InitializeComponent();
        }

        private void form1_Click(object sender, EventArgs e)
        {
            Form1 x = new Form1();
            x.Show();
        }

        private void Form2_Click(object sender, EventArgs e)
        {
            numeros x = new numeros();
            x.Show();
        }

        private void criar_subpasta_Click(object sender, EventArgs e)
        {
            alunos x = new alunos();
            x.Show();
        }
    }
}
