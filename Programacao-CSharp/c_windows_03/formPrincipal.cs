namespace c_windows_03
{
    public partial class formPrincipal : Form
    {
        public formPrincipal()
        {
            InitializeComponent();
        }

        private void paísesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            formPaises fp = new formPaises();
            fp.MdiParent = this;
            fp.Show();
        }

        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Tem a certeza que quer sair?", "Sair",
           MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void cidadesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            formCidades fp = new formCidades();
            fp.MdiParent = this;
            fp.Show();
        }
    }
}
