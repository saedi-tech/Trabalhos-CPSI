using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ficha_7___13_01_26
{
    internal class Program
    {
        private static void parouimpar()
        {
            int somapar, somaimpar;

        }
        private static void tabuada(int x)
        {
            for (int i = 1; i <11; i++)
            {
                Console.WriteLine("{0} * {1}={2}", x,i , i * x);
            }
        }

        private static void contagem()
        {
            for (int i = 1; i <= 2000; i++)
            {
                Console.WriteLine(i);
            }
        }
        private static void imp()
        {
            for (int i = 100; i < 201; i++)
            { 
                if(i%2!=0)
                    Console.WriteLine(i);
            }

        }
       private static int fatorial(int n)
        {
            int f;
            if (n < 2)
                f = 1;
            else
                f = n * fatorial(n - 1);
            return f;
                
        }
        private static void decres()
        {
            for (int i = 100; i >= 1; i--)
            { 
            Console.WriteLine(i);
            }
        }
        static void Main(string[] args)
        {
            double opc;
            int numero;
            Console.WriteLine("1-Ex1");
            Console.WriteLine("2-Ex2");
            Console.WriteLine("3-Ex3");
            Console.WriteLine("4- Ex4 ");
            Console.WriteLine("5- Ex5");
            Console.WriteLine("0-Sair");
            opc = int.Parse(Console.ReadLine());
            switch (opc)
            {
                case 1:
                    decres();
                    break;

                case 2:
                    Console.Write("Introduza o número:");
                    numero = int.Parse(Console.ReadLine());
                    Console.WriteLine("Fatorial: {0}",fatorial(numero));
                    break;

                case 3:
                    imp();
                    break;

                case 4:
                    contagem();
                    break;

                case 5:
                    Console.Write("Introduza um número: ");
                    numero= int.Parse(Console.ReadLine());
                    tabuada(numero);
                    break;
            }
        }
    }
}
