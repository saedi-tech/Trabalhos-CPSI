using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aula1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //int a;
            //Console.Write("Introduza o número: ");
            //a= int.Parse(Console.ReadLine());
            //switch (a)
            //{
            //    case 1:
            //        Console.WriteLine("O produto vem do Norte");
            //        break;
            //    case 2:
            //        Console.WriteLine("O produto vem do Sul");
            //        break;
            //    case 3:
            //        Console.WriteLine("O produto vem do Este");
            //        break;
            //    case 4:
            //        Console.WriteLine("O produto vem do Oeste");
            //        break;
            //    default:
            //        Console.WriteLine("Opção Inválida");
            //        break;
            //} 
            //Console.ReadKey();

            int numero, soma = 0;

            do
            {
                Console.Write("Digite um número (0 para sair): ");
                numero = int.Parse(Console.ReadLine());
                soma = numero+soma;
            } while (numero != 0);

            Console.WriteLine("Soma total: " + soma);


        }
    }
}
