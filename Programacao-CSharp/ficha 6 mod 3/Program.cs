using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ficha_6_mod_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double salario, nvsalario=0;
            Console.Write("Introduza o salário");
            salario=double.Parse(Console.ReadLine());
            while (salario > 0)
                nvsalario=salario*0.10;
            Console.Write("O novo salário é:{0}",nvsalario);


        }
    }
}
