using System;
using System.Collections;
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
    public partial class alunos : Form
    {
        public alunos()
        {
            InitializeComponent();
        }

        private void txtnome_TextChanged(object sender, EventArgs e)
        {

        }

        

        struct aluno
        {
            public int codigo;
            public string nome;
            public string morada;

        }

        ArrayList dados = new ArrayList();

        private void Limpa()
        {
            txtcodigo.Text = "";
            txtnome.Text = "";
            txtmorada.Text = "";
        }


        private void atualiza_grid()
        {
            string[] linha = new string[5];
            dataGridView1.Rows.Clear();
            foreach (aluno x in dados)
            {
                linha[0] = x.nome;
                linha[1] = Convert.ToString(x.codigo);
                linha[2] = x.morada;

                dataGridView1.Rows.Add(linha);
            }
        }



        private void alunos_Load(object sender, EventArgs e)
        {
            aluno r = new aluno();
            FileInfo fich = new FileInfo(@"C:\Users\Saedi\Desktop\Trabalhos\PSI\alunos.txt");
            if (fich.Exists)
            {
                string linha = null;
                int x = 0;
                using (StreamReader sr = new StreamReader(fich.FullName))
                {
                    while ((linha = sr.ReadLine()) != null)
                    {
                        if (x > 2)
                        {
                            x = 0;
                            dados.Add(r);
                        }
                        switch (x)
                        {
                            case 0: r.codigo = Convert.ToInt16(linha); 
                                break;
                            case 1: r.nome = linha; 
                                break;
                            case 2: r.morada = linha; 
                                break;
                        }
                        x++;
                    }
                    dados.Add(r);
                }
            }
            atualiza_grid();
        }



        private void inserir_Click(object sender, EventArgs e)
        {
            aluno x = new aluno();

            if (txtcodigo.Text != "" && txtnome.Text != "" && txtmorada.Text != "")
            {
                x.nome = txtnome.Text;
                x.codigo = Convert.ToInt16(txtcodigo.Text);
                x.morada = txtmorada.Text;
                dados.Add(x);
                Limpa();
                atualiza_grid();
            }
            else
                MessageBox.Show("Informação incompleta!");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string pasta = @"C:\Users\Saedi\Desktop\Trabalhos\PSI";
            if (Directory.Exists(pasta))
            {
                string fx = @"C:\Users\Saedi\Desktop\Trabalhos\PSI\alunos.txt";
                using (FileStream fs = File.Create(fx))
                using (StreamWriter sw = new StreamWriter(fs))
                {
                    foreach (aluno x in dados)
                    {
                        sw.WriteLine(x.nome);
                        sw.WriteLine(x.codigo);
                        sw.WriteLine(x.morada);
                    }
                }
            }
            else
                MessageBox.Show("A pasta não existe!!");
        }
    }
}
