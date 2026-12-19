namespace c_windows_forms4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void distritosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            formDistritos fd = new formDistritos();
            fd.MdiParent = this;
            fd.Show();
        }

        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Tem a certeza que quer sair?", "Sair",
       MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
