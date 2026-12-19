using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ficha_2_mod_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] vetor = new int[10];
            Random x = new Random();
            int soma = 0;
            double media = 0;
            for (int i = 0;i< 10; i++)
            {
                vetor[i] = x.Next(1, 200);
                soma += vetor[i];
            }
            media = soma / 10;
            Console.WriteLine("Nº abaixo da média");
            foreach (int i in vetor)
            { 
                if (i<media)
                    Console.WriteLine(i);
            }
            Console.WriteLine("Nºs do vetor");
            foreach (int i in vetor)
                Console.WriteLine(i);
        }
    }
}
