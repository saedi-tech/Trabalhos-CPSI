using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace modulo_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string opc;
            Console.Write("Escolha a versão do luis cardona (a. Malanjinho ; b. Mabululu ; c. Sávio:");
            opc=Console.ReadLine();
            switch (opc)
            {
                case "a":
                    Console.Write("Luis malanjinho cardona");
                    break;
                case "b":
                    Console.Write("Luis cardona Mabululu");
                    break;
                case "c":
                    Console.Write("Luis Sávio Cardona");
                    break;
                default:
                    Console.Write("Opção inválida");
                    break;
            }


        }
    }
}
