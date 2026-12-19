using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mod4_ficha_1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //string[] cidade = new string[4];
            //for (int i = 0; i < 4; i++)
            //{
            //    Console.Write("Introduza a cidade: ");
            //    cidade[i] = Console.ReadLine();
            //}
            //foreach (var item in cidade)
            //{
            //    Console.WriteLine("{0,3}", item);
            //}

            //int[] numero = new int[10];
            //int soma = 0;

            //for (int i = 0; i < 10; i++)
            //{
            //    Random rnd = new Random();
            //    numero[i] = rnd.Next(1, 10);
            //    soma += numero[i];
            //}
            //Console.WriteLine("A soma é: {0}", soma);



            int[] numero = new int[8];
            int soma = 0;
            double media = 0;

            for (int i = 0; i < 8; i++)
            {
                Console.Write("Introduza o número:");
                numero[i]=int.Parse(Console.ReadLine());
                soma += numero[i];
                media = soma / 8;
            }
            Console.WriteLine("A média é:{0} ",media);

        }
    }
}
