using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ficha5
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
            //double m = 0, l, x, c = 0, s = 0;
            //Console.Write("Introduza o limite:");
            //l = int.Parse(Console.ReadLine());
            //while (m < l)
            //{
            //    Console.Write("Introduza o nº:");
            //    x = int.Parse(Console.ReadLine());
            //    c++;
            //    s = s + x;
            //    m = s / c;
            //}
            //Console.ReadKey();

            //Exercicio4

            string nome;
            double n1, n2,m;
            for (double i = 0; i < 10; i++)
            {
                Console.Write("Introduza o nome do aluno: ");
                nome = Console.ReadLine();
                Console.Write("Introduza a primeira nota:");
                n1 = double.Parse(Console.ReadLine());
                Console.Write("Introduza a segunda nota:");
                n2 = double.Parse(Console.ReadLine());
                m= (n1 + n2) / 2;
                Console.WriteLine("A média do aluno {0} é de {1}", nome, m);
            }
            
        }
    }
}
