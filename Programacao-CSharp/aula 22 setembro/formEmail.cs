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
    public partial class formEmail : Form
    {
        public formEmail()
        {
            InitializeComponent();
        }

        private void btnVer_Click(object sender, EventArgs e)
        {
            string[] nomecompleto = txtNome.Text.Split(' ');
            string primeiro = nomecompleto[0];
            string ultimo = nomecompleto[nomecompleto.Length - 1];
            label_nome.Text = (primeiro + " " + ultimo);

            label_email1.Text = (primeiro + "." + ultimo + "@xpto.pt").ToLower();

            char primeiraletra = nomecompleto[0][0];
            label_email2.Text = (primeiraletra.ToString() + "." + ultimo + "@xpto.pt").ToLower();
        }

        private void btnApagar_Click(object sender, EventArgs e)
        {
            txtNome.Text = "";
            label_nome.Text = "";
            label_email1.Text = "";
            label_email2.Text = "";
        }
    }
}
