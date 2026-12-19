using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace revisoes_mod4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //int soma=0;
            //double media;
            //int num;
            //int[] v = new int[20];
            //Random x = new Random();
            //for (int i = 0;i<20;i++)
            //{
            //    v[i] = x.Next(1,10);
            //    soma += v[i];
            //}
            //media = soma / 20;
            //Console.WriteLine("A média é: {0}",media);
            //int cont = 0;
            //Console.Write("Qual nº deseja procurar:");
            //num=int.Parse(Console.ReadLine());
            //foreach (int n in v)
            //{
            //    if (n == num)
            //        cont++;
            //}
            //Console.WriteLine("O nº existe {0} vezes", cont);
            //Array.Sort(v);
            //for (int i = 0; i < 20; i++)
            //{
            //    Console.WriteLine(v[i]);
            //}




            int soma = 0;
            double media;
            int num;
            int[,] v2 = new int[8,8];
            Random x = new Random();
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 20; j++)
                {
                    v2[i,j] = x.Next(1, 10);
                    soma += v2[i, j];
                }
            }
            media = soma / 64;
            Console.WriteLine("A média é: {0}", media);
            int cont = 0;
            Console.Write("Qual nº deseja procurar:");
            num = int.Parse(Console.ReadLine());
            foreach (int n in v2)
            {
                if (n == num)
                    cont++;
            }
            Console.WriteLine("O nº existe {0} vezes", cont);


        }
    }
}
