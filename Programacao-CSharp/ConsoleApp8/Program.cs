using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp8
{
    internal class Program
    {
        static void ficha11_ex1()
        {
            int numero, c = 1;
            Console.Write("Introduza um número:");
            numero = int.Parse(Console.ReadLine());
            for (int i = 1; i <= numero; i++)
            {
                c = c * i;
            }
            Console.WriteLine("O fatorial de {0} é: {1}", numero, c);


        }


        static void exercicio4()
        {

            int a, b, c;
            Console.Write("Introduza um número:");
            a = int.Parse(Console.ReadLine());
            Console.Write("Introduza outro número:");
            b = int.Parse(Console.ReadLine());
            Console.Write("Introduza outro número:");
            c = int.Parse(Console.ReadLine());
            if (a > b)
                if (b > c)
                    Console.WriteLine("{0}, {1}, {2}", a, b, c);
                else
                    Console.WriteLine("{0}, {1}, {2}", a, c, b);
            else if (b > a)
                if (a > c)
                    Console.WriteLine("{0}, {1}, {2}", b, a, c);
                else
                    Console.WriteLine("{0}, {1}, {2}", b, c, a);
            else if (c > a)
                if (a > b)
                    Console.WriteLine("{0},{1},{2}", c, b, a);
                else
                    Console.WriteLine("{0},{1},{2}", c, a, b);


        }

        static void exercicio2 ()
        {
           
            double salario, nvsalario, aumento = 0;
            Console.Write("Introduza o salário:");
            salario = double.Parse(Console.ReadLine());
            if (salario <= 800)
                aumento = salario * 0.3;
            else if (salario > 800 && salario <= 1000)
                aumento = salario * 0.25;
            else if (salario > 1000 && salario <= 1500)
                aumento = salario * 0.15;
            else if (salario > 1500)
                aumento = salario * 0.05;
            nvsalario = salario + aumento;
            Console.WriteLine("O aumento foi de {0}", aumento);
            Console.WriteLine("O novo salário será: " + nvsalario);


        }



        static void exercicio1()
        {
            int n1, n2, n3;
            Console.Write("Introduza um número:");
            n1 = int.Parse(Console.ReadLine());
            Console.Write("Introduza outro número:");
            n2 = int.Parse(Console.ReadLine());
            Console.Write("Introduza outro número:");
            n3 = int.Parse(Console.ReadLine());
            if (n1 >= n2 && n1 >= n3)
                Console.WriteLine("O maior é:" + n1);
            else if (n2 >= n1 && n2 >= n3)
                Console.WriteLine("O maior é:" + n2);
            else if (n3 >= n1 && n3 >= n2)
                Console.WriteLine("O maior é:" + n3);

        }


        static void Main(string[] args)
        {
            int opc;
            do
            {
                Console.WriteLine("1-- exercicio1");
                Console.WriteLine("2-- exercicio2");
                Console.WriteLine("3-- exercicio4");
                Console.WriteLine("4-- exercicio 1 ficha 11");
                Console.WriteLine("10-- Sair");
                opc = int.Parse(Console.ReadLine());
                switch (opc)
                {
                    case 1:
                        exercicio1();
                        break;
                    case 2:
                        exercicio2();
                        break;
                    case 3:
                        exercicio4();
                        break;
                    case 4:
                        exercicio4();
                        break;
                    case 10:
                        break;
                    default:
                        Console.WriteLine("Opção inválida.");
                        break;
                }

            } while (opc != 10);


















            //int soma=0;
            //for (int i = 100; i <= 200; i++) 
            //{
            //    if (i % 2 == 0)
            //        soma = soma + i;  
            //}
            //Console.WriteLine("A soma dos números pares entre 100 e 200 é: " + soma);  

            //int cont=0, i=1;


            //while(i<=20)
            //{
            //    cont++;
            //    i++;
            //}
            //Console.WriteLine("Existem {0} números entre 1 e 20.", cont);

            //exercicio4
            //int a, b, c;
            //Console.Write("Introduza um número:");
            //a=int.Parse(Console.ReadLine());
            //Console.Write("Introduza outro número:");
            //b=int.Parse(Console.ReadLine());
            //Console.Write("Introduza outro número:");
            //c=int.Parse(Console.ReadLine());
            //if (a > b)
            //    if (b > c)
            //        Console.WriteLine("{0}, {1}, {2}", a, b, c);
            //    else
            //        Console.WriteLine("{0}, {1}, {2}", a, c, b);
            //else if (b > a)
            //    if (a > c)
            //        Console.WriteLine("{0}, {1}, {2}", b, a, c);
            //    else
            //        Console.WriteLine("{0}, {1}, {2}", b, c, a);
            //else if (c > a)
            //    if (a > b)
            //        Console.WriteLine("{0},{1},{2}", c, b, a);
            //    else
            //        Console.WriteLine("{0},{1},{2}",c, a, b);


            //double valor;
            //string destino;
            //Console.Write("Introduza o valor da compra:");
            //valor=int.Parse(Console.ReadLine());
            //Console.Write("Introduza a região: a) Norte ; b) Centro ; c) Sul:");
            //destino=Console.ReadLine();
            //switch (destino)
            //{
            //    case "a":
            //        Console.Write("Valor a pagar: {0}", valor + 20);
            //            break;
            //    case "b":
            //        Console.Write("Valor a pagar: {0}", valor + 25);
            //        break;
            //    case "c":
            //        Console.Write("Valor a pagar: {0}", valor + 15);
            //        break;
            //    default:
            //        Console.Write("Opção Inválida.");
            //        break;
            //}

            //ficha11
            //int numero,c = 1;
            //Console.Write("Introduza um número:");
            //numero=int.Parse(Console.ReadLine());
            //for(int i = 1; i <= numero; i++) 
            //{
            //    c = c * i;
            //}
            //Console.WriteLine("O fatorial de {0} é: {1}", numero, c);

            //double nota1, nota2, media;
            //Console.Write("Introduza a primeira nota: ");
            //nota1=double.Parse(Console.ReadLine());
            //if (nota1 > 0 && nota1 <= 20)
            //    Console.Write("Intrdouza a segunda nota: ");
            //nota2 = double.Parse(Console.ReadLine());
            //else
            //    (Console.WriteLine("Opção inválida")
            //media = nota1 + nota2 / 2;

















        }
    }
}
