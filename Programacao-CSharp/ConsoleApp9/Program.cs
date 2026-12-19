using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp9
{
    internal class Program
    {

        static double reajuste(ref double preco2)
        {
            double aumento2 = preco2 * 0.15;
            preco2 = preco2 * aumento2;
            return aumento2;
        }

        static void par(ref int num)
        {
            if (num % 2 != 0)
                num++;

        }

        static void triplo(ref int num)
        {
            num = num * 3;
        }

        static void TROCA(ref int n1, ref int n2)
        {
            int c;
            c = n1;
            n1 = n2;
            n2= c;
        }

        static void Main(string[] args)
        {
            int opcao, num,numero;
            double preco, aumento;
            do
            {
                Console.WriteLine("1- Ex1");
                Console.WriteLine("2- Ex2");
                Console.WriteLine("3- Ex3");
                Console.WriteLine("4- Ex4");
                Console.WriteLine("10- Sair");
                opcao = int.Parse(Console.ReadLine());
                switch (opcao)
                {
                    case 1:
                       
                        
                            Console.Write("Introduza o preço: ");
                            preco = double.Parse(Console.ReadLine());
                            aumento = reajuste(ref preco);
                            Console.WriteLine("Novo preço {0} com o aumento de {1}", preco, aumento);
                        
                        break;

                    case 2:

                        Console.Write("Introduza um número:");
                        num = int.Parse(Console.ReadLine());
                        par(ref num);
                        Console.WriteLine("Número par:" + num);
                        break;

                    case 3:
                        Console.Write("Introduza um número:");
                        numero = int.Parse(Console.ReadLine());
                        triplo(ref numero);
                        Console.WriteLine("O triplo é: {0}",numero);
                        break;

                    case 4:
                        Console.Write()


                }

            } while(opcao != 10); 









        }
    }
}
