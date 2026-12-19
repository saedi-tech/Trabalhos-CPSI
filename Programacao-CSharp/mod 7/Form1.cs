using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace mod_7
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)/* Criar subpasta*/
        {
            DirectoryInfo pasta = new DirectoryInfo(@"C:\Users\Saedi\Desktop\First");
            pasta.Create();
            pasta.CreateSubdirectory("Second");
        }

        private void button2_Click(object sender, EventArgs e)/* Criar ficheiro txt*/
        {
            string fich = @"C:\Users\Saedi\Desktop\novo.txt";
            using (FileStream fs = File.Create(fich))
            using (StreamWriter sw = new StreamWriter(fs))
            {
                sw.WriteLine("Olá");
                sw.WriteLine("Hoje vou criar um ficheiro");
            }   
        }

        private void ficheiroexiste_Click(object sender, EventArgs e)/* Verificar se o ficheiro existe */
        {
            FileInfo fich = new FileInfo(@"C:\Users\Saedi\Desktop\novo.txt");
            if (fich.Exists)
                MessageBox.Show("O ficheiro existe!");
            else
                MessageBox.Show("O ficheiro não existe!");
        }

        private void criar_pasta_Click(object sender, EventArgs e)/* Criar pasta */
        {
            DirectoryInfo pasta = new DirectoryInfo(@"C:\Users\Saedi\Desktop\Trabalhos");
            pasta.Create();
            pasta.CreateSubdirectory("PSI");
            pasta.CreateSubdirectory("RC");
            string fx = @"C:\Users\Admin\Downloads\Trabalhos\PSI\novo.txt";
            using (FileStream fs = File.Create(fx))
            using (StreamWriter sw = new StreamWriter(fs))
            {
                sw.WriteLine(DateTime.Now);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
