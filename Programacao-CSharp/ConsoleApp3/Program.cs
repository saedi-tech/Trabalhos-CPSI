using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double a, b, c;
            Console.Write("Introduza a primeira nota: ");
             a=double.Parse(Console.ReadLine());
            Console.Write("Introduza a segunda nota: ");
            b=double.Parse(Console.ReadLine());
            c = (a + b) / 2;
            if
                (c >= 9.5) 
            Console.WriteLine("Aluno Aprovado");
            else
                Console.WriteLine("Aluno Reprovado");
            Console.ReadKey();
        }
    }
}
