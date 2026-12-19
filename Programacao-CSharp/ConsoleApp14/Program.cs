using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp14
{
    internal class Program
    {
        private static double nvsalario(double salario)
        {
            return salario + salario * 0.1;
        }

        private static double quadrado(int numero)
        {
            return numero * numero;
        }

        private static void ex3()
        {
            int o;
            double salario,aumento=0,imposto = 0;
            Console.WriteLine("---- Menu de opções ----");
            Console.WriteLine("1. Imposto");
            Console.WriteLine("2. Novo salário");
            Console.WriteLine("3. Classificação");
            Console.WriteLine("4. Sair");
            Console.Write("Escolha a opção:");
            o = int.Parse(Console.ReadLine());
            switch (o)
            {
                case 1:
                    Console.Write("Introduza o salário:");
                    salario = double.Parse(Console.ReadLine());
                    if (salario <= 500)
                        imposto = salario * 0.05;
                    else if (salario > 500 && salario <= 850)
                        imposto = salario * 0.1;
                    else if (salario > 850)
                        imposto = salario * 0.15;
                    Console.Write("Valor do imposto: {0}", imposto);
                    break;

                    case 2:
                    Console.Write("Introduza o salário:");
                    salario= double.Parse(Console.ReadLine());
                    if (salario > 1500)
                        aumento = salario + 25;
                    else if (salario >= 750 && salario <= 1500)
                        aumento = salario + 50;
                    else if (salario >= 450 && salario <= 750)
                        aumento = salario + 75;
                    else if (salario < 450)
                        aumento = salario + 100;
                    Console.WriteLine("O novo salário é:{0}", aumento);
                    break;

                    case 3:
                    Console.Write("Introduza o salário:");
                    salario = double.Parse(Console.ReadLine());
                    if (salario <= 700)
                        Console.WriteLine("Mau renumerado");
                    else if (salario > 700)
                        Console.WriteLine("Bem renumerado");
                            break;

            }
        }
            static void Main(string[] args)
            {
                int opc;
                double salario1 = 1;

                Console.WriteLine("1-Ex1");
                Console.WriteLine("2-Ex2");
                Console.WriteLine("3-Ex3");
                Console.WriteLine("0-Sair");
                opc = int.Parse(Console.ReadLine());
                switch (opc)
                {
                    case 1:
                        do
                        {
                            Console.Write("Valor de Salário: ");
                            salario1 = double.Parse(Console.ReadLine());
                            Console.WriteLine("O novo salário é: {0}", nvsalario(salario1));
                        } while (salario1 != 0);
                        break;
                    case 2:
                        for (int i = 1; i <= 10; i++)
                        {
                            Console.WriteLine("O quadrado é: {0}", quadrado(i));
                        }
                        break;
                    case 3:
                    ex3();
                    break;
                    default:
                        Console.WriteLine("Opção inválida");
                        break;

                }
            }
        
    }
}
