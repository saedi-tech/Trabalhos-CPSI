using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace matrizes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //int soma = 0;
            //int[,] m = new int[5,3];
            //Random x = new Random();
            //for (int i = 0; i < 5; i++)
            //{
            //    for (int j = 0; j < 3; j++)
            //    {
            //        m[i, j] = x.Next(1, 10);
            //        Console.Write("{0,4}", m[i,j]);
            //    }
            //    Console.WriteLine();
            //}
            //for (int i = 0; i < 3; i++)
            //{
            //    soma += m[0, i];
            //}
            //Console.WriteLine("Soma linha:{0}",soma);

            //for (int p = 0;p < 3; p++)
            //{
            //    soma += m[4, p];
            //}
            //Console.WriteLine("Soma coluna: {0}", soma);

            //int soma = 0;
            //int[,] v1 = new int[5, 5];
            //Random x = new Random();
            //for (int i = 0; i < 5; i++)
            //{
            //    for (int j = 0; j < 5; j++) 
            //    {
            //        v1[i, j] = x.Next(1,10);
            //        Console.Write("{0,4}", v1[i,j]);
            //    }
            //    Console.WriteLine();
            //}
            //for (int i = 0; i < 5; i++)
            //{
            //    soma += v1[i, 4 - i];   
            //}
            //Console.WriteLine("Soma:{0}", soma);

            int[,] v2 = new int[5,5];
            Random x = new Random();
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    v2[j, j] = 1;
                    v2[j, 4 - j] = 1;
                    Console.Write("{0,4}", v2[i,j]);
                }
                Console.WriteLine();
            }
        }
    }
}
