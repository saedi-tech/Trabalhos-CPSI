using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ficha_8_mod4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] v1 = new int[10];
            Random rnd = new Random();

            for (int i = 0; i < 10; i++)
            {
                v1[i] = rnd.Next(150, 200);
            }
            int opc;
            do
            {
                Console.WriteLine("---Menu---");
                Console.WriteLine();
                Console.WriteLine("Exercício 1");
                Console.WriteLine();
                Console.WriteLine("Exercício 2");
                Console.WriteLine();
                Console.WriteLine("Exercício 3");
                Console.WriteLine();
                Console.WriteLine("Exercício 4");
                Console.WriteLine();
                Console.WriteLine("Exercício 5");
                Console.WriteLine();
                Console.WriteLine("Exercício 6");
                Console.WriteLine();
                Console.WriteLine("Exercício 7");
                Console.WriteLine();
                Console.WriteLine("Pressione 8 para sair");
                Console.WriteLine();
                Console.Write("Escolha uma opção:");
                opc = int.Parse(Console.ReadLine());
                switch (opc)
                {
                    case 1: /*SOMA*/
                        ex1(v1);
                        break;
                    case 2:
                        ex2(v1);
                        break;
                    case 3:
                        ex3(v1);
                        break;
                    default:
                        Console.WriteLine("Opção inválida");
                        break;
                }
            }while (opc!=8);
        }

        private static void ex3(int[] v1)
        {
            int maior = 0, posimaior = 0;
            for (int i = 0; i < v1.Length; i++)
            {
                if (v1[i] > maior)
                {
                    maior = v1[i];
                    posimaior = i;
                }
            }
            Console.WriteLine("O maior é {0} e está na posição {1}", maior, posimaior);
        }
        private static void ex2(int[]v1)
        {
            int soma = 0;
            foreach (var item in v1)
            {
                soma += item;
            }
            Console.WriteLine("A média  das idades é: {0}", soma/10);
        }

        private static void ex1(int[] v1)
        {
            int soma = 0;
            foreach (var item in v1)
            {
                soma += item;
            }
            Console.WriteLine("A soma das idades é: {0}",soma);
        }
    }
}
