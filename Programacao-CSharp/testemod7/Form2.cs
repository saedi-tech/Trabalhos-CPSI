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

namespace testemod7
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
        public class Habitante
        {
            public string nome { get; set; }
            public string apelido { get; set; }
            public int idade { get; set; }
            public double salario { get; set; }
        }

        ArrayList dados = new ArrayList();

        private void Limpa()
        {
            txtnome.Text = "";
            txtapelido.Text = "";
            txtidade.Text = "";
            txtsalario.Text = "";
        }

     

        private void atualiza_grid()
        {
            string[] linha = new string[4];
            dataGridView1.Rows.Clear();
            foreach (Habitante x in dados)
            {
                linha[0] = x.nome;
                linha[1] = x.apelido;
                linha[2] = x.idade.ToString();
                linha[3] = x.salario.ToString();
                dataGridView1.Rows.Add(linha);
            }
        }
        private void Form2_Load(object sender, EventArgs e)
        {
            Habitante r = new Habitante();
            FileInfo fich = new FileInfo(
                @"C:\Users\Saedi\Desktop\Teste\habitantes.txt");
            if (fich.Exists)
            {
                string linha = null;
                int x = 0;
                using (StreamReader sr = new StreamReader(fich.FullName))
                {
                    while ((linha = sr.ReadLine()) != null)
                    {
                        if (x == 0) r = new Habitante();
                        switch (x)
                        {
                            case 0: r.nome = linha; 
                                break;
                            case 1: r.apelido = linha; 
                                break;
                            case 2: r.idade = Convert.ToInt16(linha); 
                                break;
                            case 3:
                                r.salario = Convert.ToDouble(linha);
                                dados.Add(r);
                                x = -1;
                                break;
                        }
                        x++;
                    }
                }
            }
            atualiza_grid();
        }

        private void inserir_Click(object sender, EventArgs e)
        {
            Habitante x = new Habitante();
            if (txtnome.Text != "" && txtapelido.Text != "" && txtidade.Text != "" && txtsalario.Text != "")
            {
                x.nome = txtnome.Text;
                x.apelido = txtapelido.Text;
                x.idade = Convert.ToInt16(txtidade.Text);
                x.salario = Convert.ToDouble(txtsalario.Text);
                dados.Add(x);
                Limpa();
                atualiza_grid();
            }
            else
                MessageBox.Show("Informação incompleta!");
        }

        private void gravar_fich_Click(object sender, EventArgs e)
        {
            string fx = @"C:\Users\Saedi\Desktop\Teste\Dados\habitantes.txt";
            using (FileStream fs = File.Create(fx))
            using (StreamWriter sw = new StreamWriter(fs))
            {
                foreach (Habitante x in dados)
                {
                    sw.WriteLine(x.nome);
                    sw.WriteLine(x.apelido);
                    sw.WriteLine(x.idade);
                    sw.WriteLine(x.salario);
                }
            }
            MessageBox.Show("Informação Guardada!");
        }

        private void btnmaisvelho_Click(object sender, EventArgs e)
        {
            int idadeMax = 0;
            Habitante maisvelho = new Habitante();

            foreach (Habitante x in dados)
            {
                if (x.idade > idadeMax)
                {
                    idadeMax = x.idade;
                    maisvelho = x;
                }
            }

            string fx = @"C:\Users\Saedi\Desktop\Teste\Dados\maisvelho.txt";
            using (FileStream fs = File.Create(fx))
            using (StreamWriter sw = new StreamWriter(fs))
            {
                sw.WriteLine(maisvelho.nome);
                sw.WriteLine(maisvelho.apelido);
                sw.WriteLine(maisvelho.idade);
                sw.WriteLine(maisvelho.salario);
            }
        }

        private void btnSortudos_Click(object sender, EventArgs e)
        {
            double totalSalarios = 0;
            double media = 0;

            foreach (Habitante x in dados)
            {
                totalSalarios = totalSalarios + x.salario;
            }

            media = totalSalarios / dados.Count;

            string fx = @"C:\Users\Saedi\Desktop\Teste\Dados\sortudos.txt";
            using (FileStream fs = File.Create(fx))
            using (StreamWriter sw = new StreamWriter(fs))
            {
                foreach (Habitante x in dados)
                {
                    if (x.salario > media)
                    {
                        sw.WriteLine(x.nome);
                        sw.WriteLine(x.apelido);
                        sw.WriteLine(x.idade);
                        sw.WriteLine(x.salario);
                    }
                }
            }
        }
    }
}
