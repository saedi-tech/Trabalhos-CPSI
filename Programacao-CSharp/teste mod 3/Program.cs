using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace teste_mod_3
{
    internal class Program
    {
        private static int Somatorio(int n)
        {
            int soma=0;
            for (int i = 1; i < n; i++)
            {
                do
                {
                    soma = n + i;

                }while(i%3==0);


            }
            return soma;

        }
            
            
        private static double fatorial(double f)
        {
            double n=0;
            if (n < 2)
                f = 1;
            else
                f = n * fatorial(n - 1);
          return f;
        }
        static void Main(string[] args)
        {
            int opc,x;
            Console.WriteLine("---Menu de opções---");
            Console.WriteLine("1. Ex1");
            Console.WriteLine("2. Ex2");
            Console.WriteLine("3. Ex3");
            Console.WriteLine("4. Ex4");
            Console.WriteLine("5. Ex5");
            Console.WriteLine("6. Ex6");
            opc=int.Parse(Console.ReadLine());
            switch (opc)
            {
                case 1:
                    Console.Write("Introduza um número");
                    x=int.Parse(Console.ReadLine());
                    Console.WriteLine("O fatorial é: {0}", fatorial(x));
                    break;

                    case 2:
                    Console.Write("Introduza o limite");
                    x=int.Parse(Console.ReadLine());
                    Console.WriteLine("O somatório é: {0}",Somatorio(x));
                    break;

            }
        }
    }
}
