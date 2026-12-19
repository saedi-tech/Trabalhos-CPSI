using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp13
{
    internal class Program
    {
        private static int Soma(int n)
        {
            int soma;
            if (n < 2)
                soma = 1;
            else
                soma = n + Soma(n - 1);
            return soma;
        }
        private static int Fatorial(int n)
        {
            int f;
            if (n < 2)
                f = 1;
            else
                f = n * Fatorial(n - 1);
            return f;
        }
        static void Main(string[] args)
        {
            int opc, a;
            Console.WriteLine("1- Ex1");
            Console.WriteLine("2- Ex2");
            opc = int.Parse(Console.ReadLine());
            switch (opc)
            {
                case 1:
                    for (int i = 0; i <= 12;i++)
                    {
                        Console.Write("Introduza um número:");
                        a = int.Parse(Console.ReadLine());
                        Console.WriteLine("O fatorial é igual a: {0}", Fatorial(i));
                    }
                    break;

                case 2:
                    Console.Write("Introduza um número:");
                    a=int.Parse(Console.ReadLine());
                    Soma(10);
                    break;

               

            }

        }
    }
}
