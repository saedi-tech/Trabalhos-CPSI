namespace Projeto_Gestao_Produtos_WinForms;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new formProdutos());
    }
}
