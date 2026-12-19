using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aula1_ex2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int horaspordia = 8;
            int total,dias,opcao;
            Console.Write("Introduza o nº de dias de trabalho: ");
            dias= int.Parse(Console.ReadLine());
            Console.Write("Escolha a unidade (1. horas,2. minutos,3. segundos):");
            opcao = int.Parse(Console.ReadLine());
            switch (opcao)
            {
                case 1:
                    total = dias * horaspordia;
                    Console.WriteLine("Total em horas:" + total);
                    break;
                case 2:
                    total = dias * horaspordia * 60;
                    Console.WriteLine("Total em minutos: " + total);
                    break;
                case 3:
                    total = dias * horaspordia * 60 * 60;
                    Console.WriteLine("Total em segundos: " +total);
                    break;
                default:
                    Console.WriteLine("Opção Inválida");
                    break;


            }   
        }
    }
}
