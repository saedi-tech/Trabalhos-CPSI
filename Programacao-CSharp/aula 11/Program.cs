using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace aula_11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int opc;
            Console.WriteLine("  ---Menu---  ");
            Console.WriteLine();
            Console.WriteLine("  Exercício 1  ");
            Console.WriteLine();
            Console.WriteLine("  Exercício 2  ");
            Console.WriteLine();
            Console.WriteLine("  Exercício 3  ");
            Console.WriteLine();
            Console.WriteLine("  Exercício 4  ");
            Console.WriteLine();
            Console.WriteLine("  Exercício 6  ");
            Console.WriteLine();
            Console.Write("  Escolha uma opção:  ");
            opc = int.Parse(Console.ReadLine());
            switch (opc)
            {
                case 1: ex1();
                    break;
                case 2: ex2(); 
                    break;
                case 3:
                        ex3();
                    break;
                case 4:
                    break;
                case 5:
                    break;
                case 6:
                    break;
            }
                
            
        }

        static void ex1()
        {
            double raio = 0, altura = 0, perimetro = 0, area = 0, volume = 0;
            //Pedir valor do raio
            bool valido = false;
            do
            {
                Console.Clear();
                Console.Write("Defina o valor do raio:\t");
                valido=double.TryParse(Console.ReadLine(), out raio);
            }while(valido==false);

            //Pedir o valor da altura
            valido = false;
            do
            {
                Console.Write("Defina o valor da altura:");
                valido= double.TryParse(Console.ReadLine(),out altura);
            }while (valido==false);
            perimetro = 2 * Math.PI * raio;
            area = Math.PI * Math.Pow(raio, 2);
            volume = Math.PI * Math.Pow(raio, 2) * altura;
            Console.WriteLine("O perimetro é: {0}",perimetro);
            Console.WriteLine("A área é:{0}",area);
            Console.WriteLine("O volume é:{0}",volume);
        }
        static void ex2()
        {
            double raio = 0, volume= 0, perimetro = 0;
            //pedir o raio
            bool valido = false;
            do
            {
                Console.Clear();
                Console.Write("Defina o valor do raio:\t");
                valido = double.TryParse(Console.ReadLine(), out raio);
            } while (valido == false);
            perimetro=2 * Math.PI * raio;
            volume=(4*Math.PI*Math.Pow(raio, 3))/3;
            Console.WriteLine("O perimetro é:{0}",perimetro);
            Console.WriteLine("O volume é:{0}", volume);
        }

        static void ex3()
        {
            double numero, maior = int.MinValue, soma = 0, média = 0;
            int cont = 0, menor = int.MaxValue;

          
                
            do
            {
               
                Console.Write("Introduza o valor:\t");
                double.TryParse(Console.ReadLine(), out numero);


                //contador
                if (numero != 0)
                {

                    soma+=numero;
                    if (numero > maior)
                        maior = numero;
                    if (numero < menor)
                        menor = (int)numero;
                    cont++;
                }
              

              
            }while (numero!= 0);
            //mostrar resultado
            média = (double)soma / cont;
            Console.WriteLine("A média é:{0}", média);
            Console.WriteLine("A soma é:{0}", soma);
            Console.WriteLine("O maior número é:{0} e o menor é: {1}", maior, menor);

        }

        static void ex6()
        {
            
            int numero=1234, resto, final=0;
            while (numero > 0)
            {
                resto = numero % 10;
                Console.WriteLine(resto);
                numero = numero / 10;
                
            }


        }

       

    }
}
