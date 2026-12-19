using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ficha_7
{
    internal class Program
    {
        static void ex2()
        {
            int n;
            int somap = 0;
            int contnegat = 0;
            Random rand = new Random();
            Console.Write("Introduza o nº de elementos: ");
            n = int.Parse(Console.ReadLine());
            int[] x = new int[n];
            for (int i = 0; i < n; i++)
            {
                x[i] = rand.Next(-10, 10);
                if (x[i] > 0)
                    somap += x[i];
                else
                    contnegat++;
            }
            Console.WriteLine("Soma positivos: {0}", somap);
            Console.WriteLine("Total de negativos: {0}", contnegat);

        }
        static void Main(string[] args)
        {
            int opc;
            Console.WriteLine("  ---Menu---  ");
            Console.WriteLine();
            Console.WriteLine("  Exercício 1  ");
            Console.WriteLine();
            Console.WriteLine("  Exercício 2  ");
            Console.WriteLine();
            Console.WriteLine("  Exercício 3  ");
            Console.WriteLine();
            Console.WriteLine("  Escolha uma opção:  ");
            opc = int.Parse(Console.ReadLine());
            switch (opc)
            {
                case 2:
                    ex2 ();
                    break;
            }
        }
    }
}
