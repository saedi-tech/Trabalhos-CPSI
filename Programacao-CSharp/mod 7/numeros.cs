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

namespace mod_7
{
    public partial class numeros : Form
    {
        public numeros()
        {
            InitializeComponent();
        }

        private void criar_ficheiro_Click(object sender, EventArgs e)
        {

            string pasta = @"C:\Users\Saedi\Desktop\Trabalhos\RC";
            if (Directory.Exists(pasta))
            {
                string fx = @"C:\\Users\Saedi\Desktop\Trabalhos\RC\numeros.txt";
                using (FileStream fs = File.Create(fx))
                using (StreamWriter sw = new StreamWriter(fs))
                {
                    for (int i = 1; i < 16; i++)
                    {
                        sw.WriteLine(i);
                    }
                }
            }
            else
                MessageBox.Show("A pasta não existe!!");
        }
    }
}
