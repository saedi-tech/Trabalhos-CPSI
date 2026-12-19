namespace Projeto_Gestao_Produtos_WinForms;

public class Produto
{
    public int Codigo { get; set; }
    public string Designacao { get; set; }
    public int Stock { get; set; }
    public decimal Preco { get; set; }
    public int IVA { get; set; }
    public decimal PrecoFinal
    {
        get { return Preco + (Preco * IVA / 100); }
    }
}
