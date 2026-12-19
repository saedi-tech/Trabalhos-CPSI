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
    public partial class formPrincipal : Form
    {
        public formPrincipal()
        {
            InitializeComponent();
        }

        private void calculadoraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            formCalculadora fc = new formCalculadora();
            fc.MdiParent = this;
            fc.Show();
        }

        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Tem a certeza que quer sair?", "Sair",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void anoBissextoToolStripMenuItem_Click(object sender, EventArgs e)
        {

            Formanobissexto fa = new Formanobissexto();
            fa.MdiParent = this;
            fa.Show();

        }

        private void temperaturaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormTemperatura ftt = new FormTemperatura();
            ftt.MdiParent = this;
            ftt.Show();
        }

        private void emailToolStripMenuItem_Click(object sender, EventArgs e)
        {
            formEmail formEmail = new formEmail();
            formEmail.MdiParent = this;
            formEmail.Show();
        }

        private void tabuadaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            formTabuada ft = new formTabuada();
            ft.MdiParent = this;
            ft.Show();
        }
    }
}
