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
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace c_windows_03
{

    public partial class formCidades : Form
    {
        List<Cidade> cidade;
        public formCidades()
        {
            InitializeComponent();
            cidade = new List<Cidade>();
        }

        private void btnInserir_Click(object sender, EventArgs e)
        {
            //validar
            bool valido = true;

            if (txtNome.Text == string.Empty)
            {
                erros.SetError(txtNome, "Campo obrigatório");
                valido = false;
            }
            else
                erros.SetError(txtNome, "");

            int pop;
            if (txtPop.Text == string.Empty)
            {
                erros.SetError(txtPop, "Campo obrigatório");
                valido = false;
            }
            else if (int.TryParse(txtPop.Text, out pop) == false || pop <= 0)
            {
                erros.SetError(txtPop, "O valor da população deve ser maior que zero.");
                valido = false;
            }
            else
                erros.SetError(txtPop, "");


            double area;
            if (txtArea.Text == string.Empty)
            {
                erros.SetError(txtArea, "Campo obrigatório");
                valido = false;
            }
            else if (double.TryParse(txtArea.Text, out area) == false || area <= 0)
            {
                erros.SetError(txtArea, "O valor da área deve ser um valor real maior que zero.");
                valido = false;
            }
            else
                erros.SetError(txtArea, "");


            if (valido)
            {
                bool existe = false;
                int id = int.Parse(txtId.Text);
                foreach (Cidade item in cidade)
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
                    Cidade nova_cidade = new Cidade();
                    nova_cidade.ID = int.Parse(txtId.Text);
                    nova_cidade.Nome = txtNome.Text;
                    nova_cidade.Pais = cbPais.Text;
                    nova_cidade.Populacao = int.Parse(txtPop.Text);
                    nova_cidade.Area = double.Parse(txtArea.Text);
                    //adicionar nova cidade à lista de paises
                    cidade.Add(nova_cidade);
                    gridPaises.DataSource = cidade;
                    gridPaises.Columns[0].Width = 70;
                    gridPaises.Columns[1].AutoSizeMode =DataGridViewAutoSizeColumnMode.Fill;



                }
                else
                {
                    MessageBox.Show("O ID já existe.");
                    txtId.Focus();
                    txtId.SelectAll();
                }
            }
            else
                MessageBox.Show("Valide os campos assinalados com erro.");

        }

        private void btnAlterar_Click(object sender, EventArgs e)
        {
            // obter país selecionado na Grid
            string id;
            id = (gridPaises.CurrentRow.Cells[0].Value.ToString());
            //obter o pais selecionado
            Cidade p = new Cidade();
            foreach (Cidade item in cidade)
            {
                if (item.ID.ToString() == id) p = item;

                p = item;
            }
            //atualizar nome do país
            p.Nome = txtNome.Text;
            //limpar dados da Grid
            gridPaises.DataSource = null;
            //atualizar a Grid
            gridPaises.DataSource = cidade;
            gridPaises.Columns[0].Width = 75;
            gridPaises.Columns[1].AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill;
        }

        private void formCidades_Load(object sender, EventArgs e)
        {
            string linha = "";
            StreamReader reader = new StreamReader("cidades.txt");
            while ((linha = reader.ReadLine()) != null)
            {
                {
                    string[] dados = linha.Split(';');
                    Cidade c = new Cidade();
                    c.ID = int.Parse(dados[0]);
                    c.Nome = dados[1];
                    c.Pais = dados[2];
                    c.Populacao = int.Parse(dados[3]);
                    c.Area = double.Parse(dados[4]);
                    cidade.Add(c);
                }


            }
            reader.Close();
            gridPaises.DataSource = cidade;
            gridPaises.Columns[0].Width = 60;
            gridPaises.Columns[1].Width = 100;
            gridPaises.Columns[2].Width = 100;
            gridPaises.Columns[3].Visible = false;
            gridPaises.Columns[4].Visible = false;

            List<string> listaPaises = new List<string>();
            StreamReader readerPaises = new StreamReader("paises.txt");

            while ((linha = readerPaises.ReadLine()) != null)
            {
                string[] dados = linha.Split('*');
                string pais = dados[1];
                if (!listaPaises.Contains(pais))
                {
                    listaPaises.Add(pais);
                }
            }
            foreach (string pais in listaPaises)
            {
                cbPais.Items.Add(pais);
            }
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            // obter ID do país selecionado na Grid
            string id;
            id = (gridPaises.CurrentRow.Cells[0].Value.ToString());
            //obter o pais selecionado
            Cidade p = new Cidade();
            foreach (Cidade item in cidade)
            {
                if (item.ID.ToString() == id) p = item;
                p = item;
            }
            cidade.Remove(p);
            //limpar dados da Grid
            gridPaises.DataSource = null;
            //atualizar a Grid

            gridPaises.DataSource = cidade;
            gridPaises.Columns[0].Width = 75;

            gridPaises.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {

            using (StreamWriter writer = new StreamWriter(@"\cidades.txt", false, Encoding.UTF8))
            {
                foreach (var item in cidade)
                {
                    writer.WriteLine(item.ID + "*" + item.Nome);
                }
            }
        }
    }
}
