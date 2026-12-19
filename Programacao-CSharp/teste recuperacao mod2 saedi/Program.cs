using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace teste_recuperacao_mod2_saedi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //lados do triângulo

            //int lado1,lado2,lado3;
            //Console.Write("Introduza o lado:");
            //    lado1=int.Parse(Console.ReadLine());
            //Console.Write("Introduza o lado:");
            //    lado2 =int.Parse(Console.ReadLine());
            //Console.Write("Introduza o lado:");
            //    lado3 =int.Parse(Console.ReadLine());
            //if (lado1 == lado2 && lado3 == lado2)
            //    Console.WriteLine("É um triângulo equilátero");
            //else if (lado1 == lado2 && lado2 != lado3)
            //    Console.WriteLine("É um triângulo isósceles");
            //else if (lado1 != lado2 && lado2 != lado3)
            //    Console.WriteLine("É um triângulo escaleno");

            //int idade,maiorIdade=0, contfem = 0;
            //string gen;
            //double média = 0;
            //for (int i = 1; i <= 10; i++)
            //{
            //    Console.Write("Introduza a idade:");
            //    idade = int.Parse(Console.ReadLine());
            //    if(idade > maiorIdade)
            //        maiorIdade = idade;
            //    Console.Write("Introduza o género ( M - Masculino e F - Feminino ) ");
            //    gen = Console.ReadLine();
            //    if (gen.Equals("F"))
            //        contfem++;
            //    média = idade + idade / 10;

            //}
            //Console.WriteLine("A média dos candidatos é:{0}", média);
            //Console.WriteLine("Alunos do sexo Feminino:{0}", contfem);
            //Console.WriteLine("A idade do aluno mais velho é:{0}", maiorIdade);


            //int n1, n2, opc;
            //double oper;
            //Console.Write("introduza um número:");
            //n1 = int.Parse(Console.ReadLine());
            //Console.Write("Introduza outro número:");
            //n2 = int.Parse(Console.ReadLine());
            //Console.Write("Escolha o operador (1. + , 2. - , 3. * , 4. / ):");
            //opc = int.Parse(Console.ReadLine());
            //switch (opc)
            //{

            //    case 1:
            //        oper = n1 + n2;
            //        Console.WriteLine("A soma é:{0}", oper);
            //        break;
            //    case 2:
            //        oper = n1 - n2;
            //        Console.WriteLine("A subtração é:{0}", oper);
            //        break;
            //    case 3:
            //        oper = n1 * n2;
            //        Console.WriteLine("A multiplicação é:{0}", oper);
            //        break;
            //    case 4:
            //        oper = n1 / n2;
            //        Console.WriteLine("A divisão é {0}", oper);
            //        break;
            //    default:
            //        Console.WriteLine("Opção Inválida");
            //        break;
            //}


            int n,maiorNumero=0,qtd=0;
            double media=0;
            do
            {
                Console.Write("Introduza um número:");
                n=int.Parse(Console.ReadLine());
                qtd++;
                media = n + n / n;
                if (n > maiorNumero)
                    maiorNumero = n;
                Console.WriteLine("Quantidade de números inseridos:{0}", qtd++);
                Console.WriteLine("A média é:{0}", media);
                Console.WriteLine("O maior número é: {0}", maiorNumero);
            } while (n != 0);



        }
    }
}
