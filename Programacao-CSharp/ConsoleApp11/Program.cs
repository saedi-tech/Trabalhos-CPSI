using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp11
{
    internal class Program
    {

        static void contagem(int numero)
        {

            if (numero < 2)
                Console.WriteLine(numero);
            else
            { 
                contagem(numero - 1);
                Console.WriteLine(numero);
            }

        }

        static int expoente(int x,int y)
        {
            int s;
            if (y < 2)
                s = x;
            else
                s = x * expoente(x, y - 1);
            return s;
        }

        static int exp(int a, int b)
        { 
            int s;
            if (a < 2)
                s = b;
            else
                s = 5 + a * exp(a,b-1);
            return s;

        }

        static void Main(string[] args)
        {
            int opcao,n,ex;
            Console.WriteLine("1- Ex1");
            Console.WriteLine("10- Sair");
            opcao=int.Parse(Console.ReadLine());
            switch (opcao)
            {
                case 1:
                    do
                    {
                        Console.Write("Introduza um número:");
                        n = int.Parse(Console.ReadLine());
                        contagem (n);
                    } while (n != 20);
                    break;

                case 2:
                    Console.Write("Introduza um número:");
                    n=int.Parse(Console.ReadLine());
                    expoente();
                    break;

                case 3:
                    Console.Write("Introduza o valor da base:");
                    n=int.Parse(Console.ReadLine());
                    Console.Write("Introduza o expoente:");
                    ex=int.Parse(Console.ReadLine());
                    Console.Write


            }

        }
    }
}
