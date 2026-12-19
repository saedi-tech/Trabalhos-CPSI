using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static c_windows_forms4.Class1;
using static System.Net.Mime.MediaTypeNames;

namespace c_windows_forms4
{
    internal class Class2
    //{
    //    BindingList<Concelho> Concelho;
    //    BindingList<Distrito> Distrito;
    //    public Coneclhos()
    //    {
    //        InitializeComponent();
    //        Concelho = new BindingList<Concelho>();
    //        Distrito = new BindingList<Distrito>();
    //    }

    //    private void button3_Click(object sender, EventArgs e)
    //    {
    //        // obter ID do país selecionado na Grid
    //        string id;
    //        id = (dataGridconcelhos.CurrentRow.
    //        Cells[0].Value.ToString());
    //        //obter o pais selecionado
    //        Concelho p = new Concelho();
    //        foreach (Concelho item in Concelho)
    //        {
    //            if (item.ID == id)
    //                p = item;
    //        }
    //        Concelho.Remove(p);
    //        //limpar dados da Grid
    //        dataGridconcelhos.DataSource = null;
    //        //atualizar a Grid
    //        dataGridconce();
    //    }
    //    void dataGridconce()
    //    {
    //        dataGridconcelhos.DataSource = Concelho;
    //        dataGridconcelhos.Columns[0].Width = 70;
    //        dataGridconcelhos.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
    //        dataGridconcelhos.Columns[2].Width = 150;
    //        dataGridconcelhos.Columns[3].Visible = false;
    //        dataGridconcelhos.Columns[4].Visible = false;

    //    }

    //    private TextBox GetTextpopulacao1()
    //    {
    //        return textpopulacao;
    //    }

    //    private void butadd_Click(object sender, EventArgs e, TextBox textpopulacao1)
    //    {
    //        bool existe = false;
    //        string id = textid.Text;
    //        foreach (var item in Concelho)
    //        {
    //            if (item.ID == id)
    //            {
    //                existe = true;
    //                break;
    //            }
    //        }
    //        if (existe == false)
    //        {
    //            Concelho novo_concelho = new Concelho();
    //            novo_concelho.ID = textid.Text;
    //            novo_concelho.Nome = textnome.Text;
    //            novo_concelho.Distrito = comboconcelhos.Text;
    //            novo_concelho.Area = double.Parse(textarea.Text);
    //            novo_concelho.Populacao = double.Parse(textpopulacao);
    //        }
    //    }
    //    private void Coneclhos_Load(object sender, EventArgs e)
    //    {
    //        string linha = "";
    //        StreamReader reader = new StreamReader("Concelhos.txt");
    //        while ((linha = reader.ReadLine()) != null)
    //        {
    //            string[] dados = linha.Split('*');
    //            Concelho c = new Concelho();
    //            c.ID = dados[0];
    //            c.Nome = dados[1];
    //            c.Distrito = dados[2];
    //            c.Populacao = int.Parse(dados[3]);
    //            c.Area = double.Parse(dados[4]);
    //            Concelho.Add(c);
    //        }
    //        reader.Close();
    //        //atualizar Grid
    //        AtualizarGrids();

    //        List<Distrito> distritoss = new List<Distrito>();
    //        StreamReader readerdistritos = new StreamReader("Distrito.txt");
    //        while ((linha = readerdistritos.ReadLine()) != null)
    //        {
    //            string[] dados = linha.Split('*');
    //            Distrito p = new Distrito();
    //            p.ID = dados[0];
    //            p.Nome = dados[1];
    //            Distrito.Add(p);
    //        }
    //        foreach (Distrito distrito in Distrito)
    //        {
    //            comboconcelhos.Items.Add(distrito.Nome);
    //        }
    //    }
    //    void AtualizarGrids()
    //    {
    //        dataGridconcelhos.DataSource = Concelho;
    //        dataGridconcelhos.Columns[0].Width = 70;
    //        dataGridconcelhos.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
    //        dataGridconcelhos.Columns[2].Width = 150;
    //        dataGridconcelhos.Columns[3].Visible = false;
    //        dataGridconcelhos.Columns[4].Visible = false;

    //    }

    //    private void butsave_Click(object sender, EventArgs e)
    //    {
    //        using (StreamWriter writer = new StreamWriter(
    //         "Concelho.txt", false, Encoding.UTF8))
    //        {
    //            foreach (var item in Concelho)
    //            {
    //                writer.WriteLine(item.ID + "*" + item.Nome);
    //            }
    //        }
    //    }
}
