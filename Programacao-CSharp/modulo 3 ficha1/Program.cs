using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace modulo_3_ficha1
{
    internal class Program
    {
        static int menor(int a, int b)
        { 
        if (a<b)
                return a;
        else
                return b;

        }
        static void Main(string[] args)
        {
            int opc;
            int a, b, c;
            do
            {
                Console.Write("1-- Exercício 1 ");
                Console.Write("2-- Exercício 2");
                Console.Write("3-- Exercício 3");
                Console.Write("4-- Exercício 4");
                Console.Write("5-- Exercício 5");
                Console.Write("Escolhe a opção");
                opc = int.Parse(Console.ReadLine());
                switch(opc)
                {
                    case 1:
                        Console.WriteLine("Introduz um número");
                        a = int.Parse(Console.ReadLine());
                        Console.WriteLine("Introduz um número");
                        b = int.Parse(Console.ReadLine());
                        c = menor (a, b);
                        Console.WriteLine("O menor número é {0}",c);
                        break;
                    case 2:
                        


                }
              

                
            } while (opc != 0);
        }

    }
}
