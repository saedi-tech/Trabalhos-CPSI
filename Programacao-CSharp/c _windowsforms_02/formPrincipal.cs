using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace c__windowsforms_02_
{
    public partial class formPrincipal : Form
    {
        public formPrincipal()
        {
            InitializeComponent();
        }

        private void formatosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            formFormatos ff = new formFormatos();
            ff.MdiParent = this;
            ff.Show();
        }

        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Tem a certeza que quer sair?", "Sair",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void validaçõesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            formValidacoes fv = new formValidacoes();
            fv.MdiParent = this;
            fv.Show();
        }
    }
}
