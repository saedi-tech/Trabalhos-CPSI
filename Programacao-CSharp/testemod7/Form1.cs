using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace testemod7
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void ex1_Load(object sender, EventArgs e)
        {

        }

        private void criar_pasta_Click(object sender, EventArgs e)
        {
            DirectoryInfo pasta = new DirectoryInfo(@"C:\Users\Saedi\Desktop\Teste");
            pasta.Create();
            pasta.CreateSubdirectory("Dados");
        }
    }
}
