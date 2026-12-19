using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aulaex3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double a, b, total;
            int o;
            Console.Write("Introduza um número: ");
            a = double.Parse(Console.ReadLine());
            Console.Write("Introduza outro número: ");
            b = double.Parse(Console.ReadLine());
            Console.Write("Escolha o operador: 1. + , 2. - , 3. / , 4. * : ");
            o = int.Parse(Console.ReadLine());
            if (o == 1)
            {
                total = a + b;
                Console.WriteLine("O resultado da soma é: " + total);
            }
            else if (o == 2)
            {
                total = a - b;
                Console.WriteLine("O resultado da subtração é:" + total);
            }
            else if (o == 3)
            {

                total = a / b;
                Console.WriteLine(" O resultado da divisão é:" + total);
            }
            else if (o == 4)
            {

                total = a * b;
                Console.WriteLine(" O resultado da multiplicação é: " + total);
            }
            else
                Console.WriteLine("Opção Inválida");
                Console.ReadKey();
        }
    }
}
