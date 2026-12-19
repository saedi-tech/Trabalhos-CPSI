using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aula1_ex3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double a, b,total;
            int o;
            Console.Write("Introduza um número: ");
            a= double.Parse(Console.ReadLine());
            Console.Write("Introduza outro número: ");
            b= double.Parse(Console.ReadLine());
            Console.Write("Escolha o operador: 1. + , 2. - , 3. / :");
            o = int.Parse(Console.ReadLine());
            switch (o)
            {
                case 1:
                    total = a + b;
                    Console.WriteLine("O resultado da soma é: " + total);
                    break;
                case 2:
                    total = a - b;
                    Console.WriteLine("O resultado da subtração é: " + total);
                    break;
                case 3:
                    total = a * b;
                    Console.WriteLine("O total da multiplicação é: " + total);
                    break;
                case 4:
                    total = a / b;
                    Console.WriteLine("O resultado da divisão é: " + total);
                    break;
            }

            
        }
    }
}
