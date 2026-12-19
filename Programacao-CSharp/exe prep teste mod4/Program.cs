using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exe_prep_teste_mod4
{
    internal class Program
    {
        private static void ex2() 
        {
            int soma = 0;
            int cont = 0;
            int n;
            Random x = new Random();
            Console.Write("Introduza o tamanho da matriz:");
            n = int.Parse(Console.ReadLine());
            int[,] v2 = new int[n, n];

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    v2[i, j] = x.Next(-10, 10);
                    Console.Write(v2[i, j] + "\t");
                }
                Console.WriteLine();
            }
            foreach (int i in v2)
            {
                if (i > 0)
                    soma += i;
                else if (i < 0)
                    cont++;

            }

            Console.WriteLine("A soma é: {0}", soma);
            Console.WriteLine("Quantidade de números negativos: {0}", cont);
        }

        private static void ex3()
        {
            int soma=0;
            int[,] v2 = new int[5, 5];
            Random x = new Random();
            for (int i = 0;i < 5;i++)
            {
                for (int j = 0;j < 5;j++)
                {
                    v2[i, j] = x.Next(1, 10);
                    Console.Write(v2[i,j] + "\t");
                    if (i == j)
                    {
                        soma += v2[i, j];
                    }
                }
                Console.WriteLine();
            }
            Console.WriteLine("A soma é: {0}",soma); 
        }

        private static void ex4()
        {
            int soma=0;
            double media=0;
            int[] v = new int[5];
            Random x = new Random();
            for (int i = 0; i < 5;i++)
            {
                v[i]= x.Next(1, 10);
                soma += v[i];
                media = soma / 5;
                Console.Write(v[i] + "\t");
            }
            Console.WriteLine();
            Console.WriteLine("A soma é: {0}", soma);
            Console.WriteLine("A média é: {0}", media);
        }

        private static void ex5() 
        {
            int soma = 0;
            int[,] v1 = new int[5, 5];
            Random x = new Random();
            for (int i = 0;i < 5;i++)
            {
                for (int j = 0; j < 5;j++)
                {
                    v1[i,j]= x.Next(1, 10);
                    Console.Write(v1[i, j] + "\t");
                    if (j == i )
                    {
                        soma += v1[i, j];
                    }
                }
                Console.WriteLine();
            }
            Console.WriteLine("A soma é: {0}", soma);
        }

        private static void ex6()
        {
            int soma1=0, soma2=0, soma3 = 0;
            int mt1=0, mt2=0, mt3 = 0;
            double media1=0, media2=0, media3=0;
            int[] t1 = new int[20];
            int[] t2 = new int[20];
            int[] t3 = new int[20];
            Random x = new Random();
            for (int i = 0; i < 20;i++)
            {
                t1[i]= x.Next(15,22);
                t2[i] = x.Next(15,22);
                t3[i] = x.Next(15,22);
                    soma1 += t1[i];
                soma2 += t2[i];
                    soma3 += t3[i];

                if (t1[i] > mt1) mt1 = t1[i];
                if (t2[i] > mt2) mt2 = t2[i];
                if (t3[i] > mt3) mt3 = t3[i];
            }
            media2 = soma2 / 20;
            media1 = soma1 / 20;
            media3 = soma3 / 20;
            Console.WriteLine("Na turma 1 a idade maior é : {0}", mt1);
            Console.WriteLine("Na turma 2 a idade maior é : {0}", mt2);
            Console.WriteLine("Na turma 3 a idade maior é : {0}", mt3);
            Console.WriteLine();
            Console.WriteLine("A média da turma 1 é: {0}", media1);
            Console.WriteLine("A média da turma 2 é: {0}", media2);
            Console.WriteLine("A média da turma 3 é: {0}", media3);

            if (mt1 == mt2 && mt2 == mt3)
                Console.WriteLine("Em todas as turmas a idade máx é {0}", mt1);
            else if (mt1 > mt2 && mt1 > mt3)
                Console.WriteLine("O aluno mais velho está na turma 1");
            else if (mt2 > mt1 && mt2 > mt3)
                Console.WriteLine("O aluno mais velho está na turma 2");
            else
                Console.WriteLine("O aluno mais velho está na turma 3");

        }

        private static void ex7()
        {

            string[] nome = { "Lisboa", "Porto", "Saedi", "Portugal", "Coimbra" };
            Array.Sort(nome);
            foreach(string c  in nome)
                { 
                Console.WriteLine(c); }

        }
        private static void ex8()
        {
            int n;
            int cont = 0;
            Console.Write("Introduza o tamanho de vetor:");
            n=int.Parse(Console.ReadLine());
            int[,] v2 = new int[n, n];
            Random x = new Random();
            for(int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    v2[i,j] = x.Next(1,10);
                    Console.Write(v2[i,j]+"\t");
                }
                Console.WriteLine();
            }
            foreach (int i in  v2)
            {
                if (i > 5)
                    cont++;
            }
            Console.WriteLine("Neste vetor possuem {0} números maiores que 5",cont);

        }

        static void Main(string[] args)
        {
            int opc;
            Console.WriteLine("1- Ex2");
            Console.WriteLine("2- Ex3");
            Console.WriteLine("3- Ex4");
            Console.WriteLine("4- Ex5");
            Console.WriteLine("5- Ex6");
            Console.WriteLine("6- Ex7");
            Console.WriteLine("7- Ex8");
            opc=int.Parse(Console.ReadLine());
            switch (opc)
            {
            case 1:
                    ex2();
                    break;
            case 2:
                    ex3();
                    break;
            case 3:
                    ex4();
                    break;
            case 4:
                    ex5();
                    break;
            case 5:
                    ex6();
                    break;
            case 6:
                    ex7();
                    break;
            case 7:
                    ex8();
                    break;
            }
        }
    }
}
