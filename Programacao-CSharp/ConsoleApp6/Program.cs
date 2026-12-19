using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //double a;
            //do
            //{
            //    Console.Write("Introduza um número: ");
            //    a = double.Parse(Console.ReadLine());
            //    Console.WriteLine(a * 2.54);
            //}
            //while (a != 0);

            int numero, soma = 0;
            do
            {
                Console.Write("Introduza um numero: ");
                numero= int.Parse(Console.ReadLine());
                soma = numero + soma;
            }while (soma != 0);
            Console.WriteLine("Total: " + soma);
        }
    }
}

