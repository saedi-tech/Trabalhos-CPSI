using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace testeM3
{
    internal class Program
    {
        private static bool mult(int n)
        { 
        if (n%5==0)
                return true;
        else
                return false;


        }

        private static void bissexto(double ano)
        {
            if (ano % 4 == 0)
                Console.WriteLine("O ano é bissexto");
            else
                Console.WriteLine("O ano não é bissexto");
        }

        private static double perc(double numero)
        {
            double c;
            c= numero*0.35;
            return c;
        }

        private static int Somatorio(int n)
        {
            int soma = 0;
            for (int i = 1; i <= n; i++)
            {
               if (i % 3 == 0)
                    soma = i+ soma;
            }
            return soma;

        }

        private static double quadrado(double n)
        {
            double c=0;
            c = n *2; 
            return c;

        }

        private static double fatorial(double f)
        {
            double n = 0;
            if (n < 2)
                f = 1;
            else
                f = n * fatorial(n - 1);
            return f;
        }
        static void Main(string[] args)
        {
            int opc, x;
            Console.WriteLine("---Menu de opções---");
            Console.WriteLine("1. Fatorial");
            Console.WriteLine("2. Somatório");
            Console.WriteLine("3. Percentagem");
            Console.WriteLine("4. Bissexto");
            Console.WriteLine("5. Múltiplos");
            Console.WriteLine("6. Quadrado");
            opc = int.Parse(Console.ReadLine());
            switch (opc)
            {
                case 1:
                    Console.Write("Introduza um número:");
                    x = int.Parse(Console.ReadLine());
                    Console.WriteLine("O fatorial é: {0}", fatorial(x));
                    break;

                case 2:
                    Console.Write("Introduza o limite: ");
                    x = int.Parse(Console.ReadLine());
                   Console.WriteLine("o somatorio é: {0}", Somatorio(x));
                    break;

                case 3:
                    Console.Write("Introduza um número: ");
                    x = int.Parse(Console.ReadLine());
                    Console.WriteLine("35% de {0} é: {1}",x,perc(x));
                    break;

                case 4:
                    Console.Write("Introduza o ano: ");
                    x = int.Parse(Console.ReadLine());
                    bissexto(x);
                    break;

                case 5:
                    Console.Write("Introduza um número:");
                    x = int.Parse(Console.ReadLine());
                    Console.WriteLine(mult(x));
                    break;

                    case 6:
                    Console.Write("Introduza o número:");
                    x = int.Parse(Console.ReadLine());
                    Console.WriteLine("O quadrado de {0} é: {1}",x, quadrado(x));
                    break;
                default:
                    Console.WriteLine("Opção inválida");
                    break;




            }
        }
    }
}
