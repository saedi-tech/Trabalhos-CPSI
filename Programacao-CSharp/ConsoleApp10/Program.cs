using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp10
{
    internal class Program
    {
        static void SOMA (int a)
        {
            int soma;
            if (a < 2)
                soma = 1;
            else
                soma = a + SOMA(a - 1);
        }
        static void Main(string[] args)
        {
            int opc;
            Console.Write("1- Ex1");
            Console.Write("2- Ex2");
            opc =int.Parse(Console.ReadLine());
            switch (opc) 
            {
                case 1:
                    SOMA();
                    break;


        }
    }
}
