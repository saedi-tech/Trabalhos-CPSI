using System;

namespace teste_mod_3
{
    internal static class ProgramHelpers
    {
        private static int Somatorio(int n)
        {
            int soma;
            for (int i = 1; i < n; i++)
            {
                if (i % 3 == 0)
                    soma = i + n;
                else
                    Console.WriteLine("o número não é múltiplo de 3");



            }


        }
    }
}