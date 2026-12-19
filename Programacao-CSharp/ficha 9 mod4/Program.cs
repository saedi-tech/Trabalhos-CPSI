using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ficha_9_mod4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int opc;
            Console.WriteLine("Exercício 1");
            Console.WriteLine("Exercício 2");
            Console.WriteLine("Exercício 3");
            opc=int.Parse(Console.ReadLine());
            switch (opc)
            { 
            case 1:
                    ex1();
            }
        }

        private static void ex1()
        {
            int n;
            int[] vetor1 = new int[n];
            int[] vetor2 = new int[n];
            Random rnd = new Random();

            Console.Write("Introduza o valor de n:");
            n= int.Parse(Console.ReadLine());
            for (int i = 0; i < n; i++)
            {
                vetor1[i] = rnd.Next(1,20);
                if (i % 2 == 0)
                    vetor2[i] = vetor1[i] * 2;
                else
                    vetor2[i] = vetor1[i] * 3;
                Console.WriteLine(vetor1);
            }
            Console.WriteLine("Vetor B");
            foreach(var item in vetor2)
                Console.WriteLine(item);
        }
    }
}
