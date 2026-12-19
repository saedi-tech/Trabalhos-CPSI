using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ficha3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //string[] cidades = { "Lisboa", "Porto", "Faro", "Coimbra" };
            //Array.Reverse(cidades);
            //foreach (string cid in cidades)
            //    Console.WriteLine(cid);


            //int n;
            //Console.Write("Introduza o limite:");
            //n=int.Parse(Console.ReadLine());
            //int[] vetor = new int[n];
            //Random r = new Random();
            //for (int i = 0; i < n; i++)
            //{ 
            //    vetor[i] = r.Next(1,15);
            //}
            //Array.Sort(vetor);
            //foreach(int i in vetor)
            //    Console.WriteLine(i);


            string[] cidades = { "Lisboa", "Porto", "Faro", "Coimbra" };
            Array.Sort(cidades);
            Array.Reverse(cidades);
            foreach (string cid in cidades)
                Console.WriteLine(cid);


        }
    }
}
