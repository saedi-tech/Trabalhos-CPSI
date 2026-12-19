using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {

            double n,m,s,a;
            Console.Write("Digite a primeira nota:");
            n = double.Parse(Console.ReadLine());
            Console.Write("Digite a segunda nota:");
            m = double.Parse(Console.ReadLine());
            s = (n+m)/2;
            Console.WriteLine("A média é:" + s);
            if (s >= 9.5) Console.WriteLine("Aluno Aprovado");
            else Console.WriteLine("Aluno Reprovado");
                Console.ReadKey();

        }
    }
}
