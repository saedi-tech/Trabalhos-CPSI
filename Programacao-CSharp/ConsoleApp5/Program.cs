using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //int x = 1;
            //do
            //{
            //    Console.Write("N: ");
            //    x = int.Parse(Console.ReadLine());
            //}
            //while (x > 0); 

            int cont = 20;
            do
            {
                Console.WriteLine(cont);
                cont++;

            }
            while (cont <= 200);
        }    
    }
}
