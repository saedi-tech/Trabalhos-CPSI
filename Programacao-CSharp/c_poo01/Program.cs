using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace c_poo01
{

    class Retangulo
    {

        private double largura;
        public double Largura
        {
            get { return largura; }
            set
            {
                if (value < 0)
                    largura = 0;
                else
                    largura = value;
            }
        }

        private double comprimento;
        public double Comprimento
        {
            get { return comprimento; }
            set
            {
                if (value < 0)
                    comprimento = 0;
                else
                    comprimento = value;
            }
        }

        public double Perimetro
        {
            get { return 2 * Comprimento + 2 * Largura; }
        }

        public double Area
        {
            get { return Comprimento * Largura; }
        }
    }

    class Circulo
    {

        private double raio;
        public double Raio
        {
            get { return raio; }
            set
            {
                if (value < 0)
                    raio = 0;
                else
                    raio = value;
            }
        }
        public double Perimetro
        {
            get { return 2 * Math.PI * Raio; }
        }


        public double Area
        {
            get { return Math.PI * Math.Pow(Raio, 2); }
        }
    }
    class Quadrado
    {
        private double lado;
        public double Lado
        {
            get { return lado; }
            set
            {
                if (value < 0)
                    lado = 0;
                else
                    lado = value;
            }
        }
        public double perimetro
        {
            get { return 4 * Lado; }
        }


        public double area
        {
            get { return Lado * Lado; }
        }
    }

    internal class Triangulo
    {
        private double lado1, lado2, lado3;

        public double Lado1
        {
            get { return lado1; }
            set { lado1 = value; }
        }
        public double Lado2
        {
            get { return lado2; }
            set { lado2 = value; }
        }
        public double Lado3
        {
            get { return lado3; }
            set { lado3 = value; }
        }

        public double Perimetro
        {
            get { return lado1 + lado2 + lado3; }
        }
        public double Aarea
        {
            get
            {
                double sp = (lado1 + lado2 + lado3) / 2;
                double area = Math.Sqrt(sp * (sp - lado1) * (sp - lado2) * (sp - lado3));
                return area;
            }
        }
        public string Tipo
        {
            get
            {
                if (lado1 == lado2 && lado1 == lado3)
                    return "Equilátero";
                else if (lado1 != lado2 && lado1 != lado3 && lado2 != lado3)
                    return "Isósceles";
                return "Escaleno";
            }
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            int opc;
            Console.WriteLine("--Menu--");
            Console.WriteLine("Retângulos");
            Console.WriteLine("Circunferências");
            Console.WriteLine("Quadrados");
            Console.WriteLine("Triângulos");
            Console.WriteLine("0-Sair");
            opc = int.Parse(Console.ReadLine());
            switch (opc)
            {
                case 1:
                    procedimentoRectangulos();
                    break;
                case 2:
                    procedimentocirculo();
                    break;
                case 3:
                    procedimentoquadrado();
                    break;
                case 4:
                    procedimentotriangulo();
                    break;
                default:
                    Console.WriteLine("Opçao inválida!");
                    break;
            } while (opc != 0) ;      
        }

        static void procedimentoRectangulos()
        {
            Retangulo r1 = new Retangulo();
            Retangulo r2 = new Retangulo();

            Console.WriteLine("Retângulos");
            Console.Write("Largura r1: ");
            r1.Largura = Convert.ToDouble(Console.ReadLine());
            Console.Write("Comprimento r1: ");
            r1.Comprimento = Convert.ToDouble(Console.ReadLine());

            Console.Write("Largura r2: ");
            r2.Largura = Convert.ToDouble(Console.ReadLine());
            Console.Write("Comprimento r2: ");
            r2.Comprimento = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine($"r1 = Área: {r1.Area} | Perímetro: {r1.Perimetro}");
            Console.WriteLine($"r2 = Área: {r2.Area} | Perímetro: {r2.Perimetro}");

            if (r1.Area > r2.Area)
                Console.WriteLine("O Retângulo 1 tem a maior área.");
            else if (r2.Area > r1.Area)
                Console.WriteLine("O Retângulo 2 tem a maior área.");
            else
                Console.WriteLine("Ambos têm a mesma área.");
        }

        static void procedimentocirculo()
        {
            Circulo c1 = new Circulo();
            Circulo c2 = new Circulo();

            Console.WriteLine("Círculos");
            Console.Write("Raio c1:");
            c1.Raio = Convert.ToDouble(Console.ReadLine());
            Console.Write("Raio c2:");
            Console.Write("Raio c2:");
            c2.Raio = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine($"c1 = Área: {c1.Area} | Perímetro: {c1.Perimetro}");
            Console.WriteLine($"c2 = Área: {c2.Area} | Perímetro: {c2.Perimetro}");

            if (c1.Area > c2.Area)
                Console.WriteLine("O Retângulo 1 tem a maior área.");
            else if (c2.Area > c1.Area)
                Console.WriteLine("O Retângulo 2 tem a maior área.");
            else
                Console.WriteLine("Ambos têm a mesma área.");
        }
        static void procedimentoquadrado()
        {
            Quadrado q = new Quadrado();

            Console.WriteLine("Quadrados");
            Console.Write("Lado q1: ");
            q.Lado = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Lado q1: {0}", q.Lado);
            Console.WriteLine("q1 = Área: {0} | Perímetro: {1}", q.area, q.perimetro);

        }
        static void procedimentotriangulo()
        {
            Console.WriteLine("Triângulo");
        
            Triangulo tL = new Triangulo();
            Console.WriteLine("Lado 1:");
            tL.Lado1 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Lado 2: ");
            tL.Lado2 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Lado 3:");
            tL.Lado3 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine($" Área:{tL.Aarea}");
        }
    }
}
