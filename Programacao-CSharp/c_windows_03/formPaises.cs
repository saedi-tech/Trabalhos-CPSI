using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static c_windows_03.Class2;
using static System.Net.Mime.MediaTypeNames;

namespace c_windows_03
{
    public partial class formPaises : Form
    {
        List<Pais> pais;
        public formPaises()
        {
            InitializeComponent();
            pais = new List<Pais>();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            bool existe = false;
            int id = int.Parse(txtId.Text);
            foreach (Pais item in pais)
            {
                if (item.ID == id)
                {
                    existe = true;
                    break;
                }
            }
            if (existe == false)
            {
                //criar um novo país
                Pais novo_pais = new Pais();
                novo_pais.ID = int.Parse(txtId.Text);
                novo_pais.Nome = txtNome.Text;
                //adicionar novo país à lista de paises
                pais.Add(novo_pais);
                //mostrar dados no DataGridView
                var lista_ordenada_paises =
                 from p in pais
                 orderby p.Nome ascending
                 select p;
                gridPaises.DataSource =
                 lista_ordenada_paises.ToList();
                gridPaises.DataSource = pais;
                gridPaises.Columns[0].Width = 70;
                gridPaises.Columns[1].AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill;
            }
            else
            {
                MessageBox.Show("O ID já existe.");
                txtId.Focus();
                txtId.SelectAll();
            }

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void formPaises_Load(object sender, EventArgs e)
        {
            string linha = "";
            StreamReader reader = new StreamReader("paises.txt");
            while ((linha = reader.ReadLine()) != null)
            {
                {
                    string[] dados = linha.Split('*');
                    Pais p = new Pais();
                    p.ID = int.Parse(dados[0]);
                    p.Nome = dados[1];
                    pais.Add(p);
                }


            }
            reader.Close();
            gridPaises.DataSource = pais;
            gridPaises.Columns[0].Width = 70;
            gridPaises.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;



        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            // obter país selecionado na Grid
            int id = 0;
            id = int.Parse(gridPaises.CurrentRow.Cells[0].Value.ToString());
            //obter o pais selecionado
            Pais p = new Pais();
            foreach (Pais item in pais)
            {
                if (item.ID == id)
                    p = item;
            }
            //atualizar nome do país
            p.Nome = txtNome.Text;
            //limpar dados da Grid
            gridPaises.DataSource = null;
            //atualizar a Grid
            gridPaises.DataSource = pais;
            gridPaises.Columns[0].Width = 75;
            gridPaises.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            using (StreamWriter writer = new StreamWriter(@"\paises.txt", false, Encoding.UTF8))
            {
                foreach (var item in pais)
                {
                    writer.WriteLine(item.ID + "*" + item.Nome);
                }
            }
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            // obter ID do país selecionado na Grid
            int id = 0;
            id = int.Parse(gridPaises.CurrentRow.Cells[0].Value.ToString());
            //obter o pais selecionado
            Pais p = new Pais();
            foreach (Pais item in pais)
            {
                if (item.ID == id)
                    p = item;
            }
            pais.Remove(p);
            //limpar dados da Grid
            gridPaises.DataSource = null;
            //atualizar a Grid
            gridPaises.DataSource = pais;
            gridPaises.Columns[0].Width = 75;
            gridPaises.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        private void txtNome_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
