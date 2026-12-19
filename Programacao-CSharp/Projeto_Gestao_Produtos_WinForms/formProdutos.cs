using System.ComponentModel;
using System.Globalization;
using System.Text;

namespace Projeto_Gestao_Produtos_WinForms;

public partial class formProdutos : Form
{
    List<Produto> produtos = new List<Produto>();
    bool aAlterar = false;

    public formProdutos()
    {
        InitializeComponent();
    }

    private void formProdutos_Load(object sender, EventArgs e)
    {
        comboIVA.Items.Add(0);
        comboIVA.Items.Add(6);
        comboIVA.Items.Add(13);
        comboIVA.Items.Add(23);
        comboIVA.SelectedIndex = 0;
        LerProdutos();
        AtualizarGrid();
        LimparCampos();
    }

    private void LerProdutos()
    {
        string caminho = Path.Combine(Application.StartupPath, "produtos.txt");
        produtos.Clear();
        if (File.Exists(caminho) == false)
        {
            MessageBox.Show("O ficheiro produtos.txt não foi encontrado na pasta de execução.");
            return;
        }
        try
        {
            using (StreamReader reader = new StreamReader(caminho, Encoding.UTF8))
            {
                string linha;
                while ((linha = reader.ReadLine()) != null)
                {
                    string[] dados = linha.Split('*');
                    if (dados.Length != 5) continue;
                    int codigo, stock, iva;
                    decimal preco;
                    if (int.TryParse(dados[0], out codigo) == false ||
                        int.TryParse(dados[2], out stock) == false ||
                        decimal.TryParse(dados[3], out preco) == false ||
                        int.TryParse(dados[4], out iva) == false) continue;
                    if (codigo <= 0 || stock < 0 || preco <= 0 ||
                        string.IsNullOrWhiteSpace(dados[1]) ||
                        (iva != 0 && iva != 6 && iva != 13 && iva != 23)) continue;
                    bool repetido = false;
                    foreach (Produto p in produtos)
                        if (p.Codigo == codigo) { repetido = true; break; }
                    if (repetido == true) continue;
                    Produto novo = new Produto();
                    novo.Codigo = codigo;
                    novo.Designacao = dados[1];
                    novo.Stock = stock;
                    novo.Preco = preco;
                    novo.IVA = iva;
                    produtos.Add(novo);
                }
            }
        }
        catch (IOException)
        {
            MessageBox.Show("Ocorreu um erro na leitura do ficheiro.");
        }
    }

    private void AtualizarGrid()
    {
        gridProdutos.DataSource = null;
        gridProdutos.DataSource = new BindingSource(produtos, null);
        gridProdutos.Columns["Codigo"].HeaderText = "Código";
        gridProdutos.Columns["Designacao"].HeaderText = "Designação";
        gridProdutos.Columns["Preco"].HeaderText = "Preço (€)";
        gridProdutos.Columns["PrecoFinal"].HeaderText = "Preço final (€)";
        gridProdutos.Columns["Preco"].DefaultCellStyle.Format = "N2";
        gridProdutos.Columns["PrecoFinal"].DefaultCellStyle.Format = "N2";
        gridProdutos.ClearSelection();
        gridProdutos.CurrentCell = null;
    }

    private void LimparCampos()
    {
        aAlterar = false;
        textCodigo.ReadOnly = false;
        textCodigo.Clear();
        textDesignacao.Clear();
        textStock.Clear();
        textPreco.Clear();
        comboIVA.SelectedIndex = 0;
        gridProdutos.ClearSelection();
        gridProdutos.CurrentCell = null;
        erros.Clear();
        textCodigo.Focus();
    }

    private void buttonNovo_Click(object sender, EventArgs e)
    {
        LimparCampos();
    }

    private void gridProdutos_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || gridProdutos.CurrentRow == null) return;
        int codigo = Convert.ToInt32(gridProdutos.CurrentRow.Cells["Codigo"].Value);
        foreach (Produto p in produtos)
        {
            if (p.Codigo == codigo)
            {
                textCodigo.Text = p.Codigo.ToString();
                textDesignacao.Text = p.Designacao;
                textStock.Text = p.Stock.ToString();
                textPreco.Text = p.Preco.ToString();
                comboIVA.SelectedItem = p.IVA;
                aAlterar = true;
                textCodigo.ReadOnly = true;
                erros.Clear();
                break;
            }
        }
    }

    private void buttonAdicionar_Click(object sender, EventArgs e)
    {
        if (aAlterar == true)
        {
            MessageBox.Show("Clique em Novo / Limpar antes de adicionar outro produto.");
            return;
        }
        if (this.ValidateChildren() == false) return;
        int codigo = int.Parse(textCodigo.Text);
        foreach (Produto p in produtos)
        {
            if (p.Codigo == codigo)
            {
                MessageBox.Show("Já existe um produto com este código.");
                return;
            }
        }
        Produto novo = new Produto();
        novo.Codigo = codigo;
        novo.Designacao = textDesignacao.Text.Trim();
        novo.Stock = int.Parse(textStock.Text);
        novo.Preco = decimal.Parse(textPreco.Text);
        novo.IVA = (int)comboIVA.SelectedItem;
        produtos.Add(novo);
        AtualizarGrid();
        LimparCampos();
        MessageBox.Show("Produto adicionado com sucesso.");
    }

    private void buttonAlterar_Click(object sender, EventArgs e)
    {
        if (aAlterar == false || gridProdutos.CurrentRow == null)
        {
            MessageBox.Show("Selecione um produto na tabela.");
            return;
        }
        if (this.ValidateChildren() == false) return;
        int codigo = Convert.ToInt32(gridProdutos.CurrentRow.Cells["Codigo"].Value);
        bool encontrado = false;
        foreach (Produto p in produtos)
        {
            if (p.Codigo == codigo)
            {
                p.Designacao = textDesignacao.Text.Trim();
                p.Stock = int.Parse(textStock.Text);
                p.Preco = decimal.Parse(textPreco.Text);
                p.IVA = (int)comboIVA.SelectedItem;
                encontrado = true;
                break;
            }
        }
        if (encontrado == true)
        {
            AtualizarGrid();
            LimparCampos();
            MessageBox.Show("Produto alterado com sucesso.");
        }
    }

    private void buttonEliminar_Click(object sender, EventArgs e)
    {
        if (aAlterar == false || gridProdutos.CurrentRow == null)
        {
            MessageBox.Show("Selecione um produto na tabela.");
            return;
        }
        int codigo = Convert.ToInt32(gridProdutos.CurrentRow.Cells["Codigo"].Value);
        DialogResult resposta = MessageBox.Show("Pretende eliminar o produto selecionado?",
            "Confirmar eliminação", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (resposta == DialogResult.No) return;
        Produto eliminar = null;
        foreach (Produto p in produtos)
        {
            if (p.Codigo == codigo) { eliminar = p; break; }
        }
        if (eliminar != null)
        {
            produtos.Remove(eliminar);
            AtualizarGrid();
            LimparCampos();
            MessageBox.Show("Produto eliminado com sucesso.");
        }
    }

    private void buttonGuardar_Click(object sender, EventArgs e)
    {
        string caminho = Path.Combine(Application.StartupPath, "produtos.txt");
        try
        {
            using (StreamWriter writer = new StreamWriter(caminho, false, Encoding.UTF8))
            {
                foreach (Produto p in produtos)
                    writer.WriteLine(p.Codigo + "*" + p.Designacao + "*" + p.Stock + "*" + p.Preco + "*" + p.IVA);
            }
            MessageBox.Show("Produtos guardados com sucesso.");
        }
        catch (IOException)
        {
            MessageBox.Show("Ocorreu um erro ao guardar o ficheiro.");
        }
    }

    private void textCodigo_Validating(object sender, CancelEventArgs e)
    {
        int codigo;
        if (int.TryParse(textCodigo.Text, out codigo) == false || codigo <= 0)
        {
            erros.SetError(textCodigo, "Introduza um código inteiro superior a zero.");
            e.Cancel = true;
        }
    }
    private void textCodigo_Validated(object sender, EventArgs e) { erros.SetError(textCodigo, ""); }

    private void textDesignacao_Validating(object sender, CancelEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(textDesignacao.Text))
        {
            erros.SetError(textDesignacao, "A designação é obrigatória.");
            e.Cancel = true;
        }
        else if (textDesignacao.Text.Contains('*'))
        {
            erros.SetError(textDesignacao, "A designação não pode conter o carácter *.");
            e.Cancel = true;
        }
    }
    private void textDesignacao_Validated(object sender, EventArgs e) { erros.SetError(textDesignacao, ""); }

    private void textStock_Validating(object sender, CancelEventArgs e)
    {
        int stock;
        if (int.TryParse(textStock.Text, out stock) == false || stock < 0)
        {
            erros.SetError(textStock, "Introduza um stock inteiro maior ou igual a zero.");
            e.Cancel = true;
        }
    }
    private void textStock_Validated(object sender, EventArgs e) { erros.SetError(textStock, ""); }

    private void textPreco_Validating(object sender, CancelEventArgs e)
    {
        decimal preco;
        if (decimal.TryParse(textPreco.Text, out preco) == false || preco <= 0)
        {
            erros.SetError(textPreco, "Introduza um preço superior a zero.");
            e.Cancel = true;
        }
    }
    private void textPreco_Validated(object sender, EventArgs e) { erros.SetError(textPreco, ""); }

    private void comboIVA_Validating(object sender, CancelEventArgs e)
    {
        if (comboIVA.SelectedIndex < 0)
        {
            erros.SetError(comboIVA, "Selecione uma taxa de IVA.");
            e.Cancel = true;
        }
    }
    private void comboIVA_Validated(object sender, EventArgs e) { erros.SetError(comboIVA, ""); }
}
