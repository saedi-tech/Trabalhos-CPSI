using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static c_windows_forms4.Class1;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace c_windows_forms4
{
    public partial class formDistritos : Form
    {
        string appPath = Path.GetDirectoryName(Application.ExecutablePath).ToString();
        BindingList<Distrito> distritos = new BindingList<Distrito>();
        public formDistritos()
        {
            InitializeComponent();
        }

        private void formDistritos_Load(object sender, EventArgs e)
        {
            //ler dados do ficheiro
            StreamReader ficheiro = new StreamReader("distritos.txt", Encoding.UTF8);
            if (ficheiro != null)
            {
                string linha = "";
                while ((linha = ficheiro.ReadLine()) != null)
                {
                    string[] valores = linha.Split('*');
                    distritos.Add(new Distrito()
                    {
                        Id = int.Parse(valores[0]),
                        Nome = valores[1]
                    });
                }

            }
            ficheiro.Close();
            //colocar informação na GridView
            FillGridDistritos();
        }
        void FillGridDistritos()
        {
            gridDistritos.DataSource = new BindingSource(distritos, null);
            gridDistritos.Columns[0].Width = 75;
            gridDistritos.Columns[0].HeaderText = "ID";
            gridDistritos.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            gridDistritos.Columns[1].HeaderText = "Distrito";
            //limpar controlos
            foreach (Control item in this.Controls)
            {
                if (item is TextBox)
                    item.Text = "";
            }
        }

        private void btnInserir_Click(object sender, EventArgs e)
        {
            //validar nome - obrigatório
            if (txtNome.Text.Length == 0)
            {
                erros.SetError(txtNome, "O nome é obrigatório");
                return;
            }
            else
                erros.SetError(txtNome, "");
            //obter o próximo ID disponível
            int id = distritos.Max(c => c.Id) + 1;
            //criar o novo distrito
            Distrito distrito = new Distrito();
            distrito.Id = id;
            distrito.Nome = txtNome.Text;
            //adicionar à lista de distritos
            distritos.Add(distrito);
            //atualizar GridView e limpar campos
            FillGridDistritos();
        }

        private void gridDistritos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {

        }
    }
}
