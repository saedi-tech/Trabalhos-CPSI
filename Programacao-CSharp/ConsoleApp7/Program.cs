using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Exercício1
            //int s = 0;
            //for (int a = 1; a <= 10; a++)
            //{
            //    s = s + a;
            //}
            //Console.WriteLine("A soma é: "+s);

            //Exercício2
            //for (int i = 1; i <= 100; i++)
            //{
            //    Console.WriteLine(i);
            //}

            //Exercício3
            //for (int n = 1; n <= 20; n++)
            //{
            //    Console.WriteLine(n * n);
            //}

            //Exercício4
            //int calculo= 0;
            //for (int i = 10; i <= 100; i++)
            //{
            //    calculo =i * i * i;
            //}
            //Console.WriteLine(calculo);

            //Exercício5
            //for (int i = 0; i <= 20; i++)
            //{
            //    if (i % 2 == 0)
            //    Console.WriteLine(i);
            //}

            //int soma = 0,b;
            //Console.Write("Introduza um valor:");
            //b = int.Parse(Console.ReadLine());
            //for (int i = 0; i < b; i++)
            //{
            //    if (i % 2 != 0)
            //        soma = soma + i;
            //}
            //Console.WriteLine("O valor da soma: " + soma);

            //Exercício1
            //int a;
            //Console.Write("Introduza a idade: ");
            //a= int.Parse(Console.ReadLine());

            //if (a <= 12)
            //    Console.WriteLine("És uma criança");

            //else if (a >= 13 && a <= 17)
            //    Console.WriteLine("És um adolescente");

            //else if (a >= 18 && a <= 64)
            //    Console.WriteLine("És um adulto");

            //else if (a >= 65 && a <= 100)
            //    Console.WriteLine("És um idoso");

            //else 
            //    Console.WriteLine("Opção Inválida");

            //Exercício2
            //int impar=0,par=0;
            //for (int n = 0; n <= 6; n++)
            //{
            //    Console.Write("Introduza um número");
            //    n = int.Parse(Console.ReadLine());
            //    if (n % 2 == 0)
            //        par++;
            //    else 
            //        impar++;
            //}
            //Console.WriteLine("Pares:" + par);
            //Console.WriteLine("Ímpar:" + impar);

            //Exercício3
            double m=0,l,x,c=0,s=0;
            Console.Write("Introduza o limite:");
            l = int.Parse(Console.ReadLine());
            while (m < l)
            {
                Console.Write("Introduza o nº:");
                x = int.Parse(Console.ReadLine());
                c++;
                s = s + x;
                m = s / c;
            }               
            
        }
    }
}
