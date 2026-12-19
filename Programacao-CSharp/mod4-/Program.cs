using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mod4_
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //string[] dias = { "Segunda", "Terça", "Quarta", "Quinta", "Sexta", "Sábado", "Domingo" };
            //Console.WriteLine(dias.Length);

            //int[] multiplos = new int[5];
            //for (int i = 0; i < 5; i++)
            //{
            //    multiplos[i] = 5 * (i + 1);
            //    Console.WriteLine(multiplos[i]);
            //}


            //string[] dias = { "Segunda", "Terça", "Quarta", "Quinta", "Sexta", "Sábado", "Domingo" };
            //for (int i = 0; i <7; i++)
            //{
            //    Console.WriteLine(dias[i]);
            //}


            //int n, i;
            //Console.WriteLine("Quantos elementos tem o vetor?");
            //n=int.Parse(Console.ReadLine());
            //int[] a = new int[n];
            //for (i = 0; i <= n-1; i++)
            //{

            //    Console.Write("Elemento {0} = ",i +  1);
            //    a[i]=int.Parse(Console.ReadLine());

            //}
            //foreach (int elemento in a)
            //    Console.Write("{0,4}", elemento);
            //Console.ReadLine();


            //char[] abc = new char[26];
            //char a = 'A';
            //for (int i = 0; i < 26; i++)
            //{
            //    abc[i] = a;
            //    a++;
            //    Console.Write("{0,4}",abc[i]);
            //}


            //int n;
            //double soma=0;
            //Console.Write("Introduza o limite:");
            //n=int.Parse(Console.ReadLine());
            //double[] somatorio = new double[n];
            //for (int i = 0; i < n; i++)
            //{
            //    Console.Write("Nº:");
            //    somatorio[i] = double.Parse(Console.ReadLine());
            //    Console.WriteLine(somatorio[i]);
            //    soma += somatorio[i];

            //}
            //Console.WriteLine(soma);
            //Console.WriteLine(soma/n);


            Random x = new Random();
            int[] vetor = new int[8];
            for (int i = 0; i < 8; i++)
            {
                vetor[i] = x.Next(1, 9);
                Console.Write("{0,3}", vetor[i]);
            }
            for (int i = 0; i < 8; i++)
            {
                int cont = 0;
                int n = vetor[i];
                for (int j = 0; j < 8; j++)
                {
                    if (vetor[j] == n)
                        cont++;
                }
                Console.WriteLine(" §4O Nº {0} existe {1} vezes", n, cont);
            }





        }
    }
}
