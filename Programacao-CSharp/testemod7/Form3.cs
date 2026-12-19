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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            listar_ficheiros();
        }

        private void listar_ficheiros()
        {
            string pasta = @"C:\Users\Saedi\Desktop\Teste\Dados";
            string[] linha = new string[3];
            dataGridView1.Rows.Clear();

            if (Directory.Exists(pasta))
            {
                DirectoryInfo dir = new DirectoryInfo(pasta);
                FileInfo[] ficheiros = dir.GetFiles();

                foreach (FileInfo f in ficheiros)
                {
                    linha[0] = f.Name;
                    linha[1] = f.Length.ToString();
                    linha[2] = f.LastWriteTime.ToString();
                    dataGridView1.Rows.Add(linha);
                }
            }
            else
                MessageBox.Show("A pasta Dados não existe!");
        }

        private void btnatualizar_Click(object sender, EventArgs e)
        {
            listar_ficheiros();
        }
    }
}
