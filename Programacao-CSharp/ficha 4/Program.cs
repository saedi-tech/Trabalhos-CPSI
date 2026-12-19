using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ficha_4
{
    internal class Program
    {
        private static void ex1 ()
        {
            int n;
            int[] A = new int[10];
            for (int i = 0; i < 10; i++)
            {
                Console.Write("Introduza um número:");
                A[i] = int.Parse(Console.ReadLine());
            }
                Console.Write("Introduza um número para pesquisar:");
            n = int.Parse(Console.ReadLine());
            bool existe = false;
            for (int i = 0; i < 10; i++)
            {
                if (A[i] == n)
                    existe = true;
            }
            if (existe)
                Console.WriteLine("O nº existe");
            else
                Console.WriteLine("O nº não existe");
        }
        private static void ex2()
        {
            int[] n = new int[10];
            Random random = new Random();
            for (int i = 0; i < 10; i++)
            {
                n[i] = random.Next(-30, 30);
                if (n[i] < 0)
                    n[i] = 1;
                Console.WriteLine(n[i]);
            }
        }
        private static void ex3()
        {
            int[] vetor = new int[10];
            int[] vetor2 = new int[10];
            Random x = new Random();
            for (int i = 0; i < 10; i++)
            {
                vetor[i] = x.Next(-20, 20);
                if (i % 2 == 0)
                    vetor2[i] = vetor[i] * 2;
                else
                    vetor2[i] = vetor[i] * 3;
                Console.WriteLine(vetor[i]);
            }
            Console.WriteLine();
            foreach (var item in vetor2)
            {
                Console.WriteLine(item); 
            }
        }





        static void Main(string[] args)
        {
            int opc;
            Console.WriteLine("  ---Menu---  ");
            Console.WriteLine();
            Console.WriteLine("  Exercício 1  ");
            Console.WriteLine();
            Console.WriteLine("  Exercício 2  ");
            Console.WriteLine();
            Console.WriteLine("  Exercício 3  ");
            Console.WriteLine();
            Console.Write("  Escolha uma opção: ");
            opc = int.Parse(Console.ReadLine());
            switch (opc)
            {
                case 1:
                    ex1();
                    break;
                case 2:
                    ex2();
                    break;
                case 3:
                    ex3();
                    break;
            }
               

        }
    }
}
