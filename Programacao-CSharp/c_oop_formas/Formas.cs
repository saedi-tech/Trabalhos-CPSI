using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace c_oop_formas
{
    internal class Formas
    {
        public void MostrarDados()
        {
            Quadrado quadrado = new Quadrado();
            Console.WriteLine("Quadrado");
            Console.WriteLine("lado",quadrado.lado);

        }
    }
    class Quadrado
    {
        public virtual double lado { get; set; }
        public virtual double perimetro
        {
            get { return 4* lado; }
        }
        public virtual double Area
        {
            get
            {
                return Math.Pow(lado,2);
            }
        }
    }
    class Retangulo:Quadrado
    {
        public double comprimento {  get; set; }
        public double largura { get; set; }
        public override double Area
        {
            get
            {
                return comprimento * largura;            
            }
        }
        public override double perimetro
        {
            get
            {
                return (2*comprimento) + (2* largura);
            }
        }
    }
    class Triangulo:Quadrado
    {
        public override double lado { get; set; }
        public double lado2 {  get; set; }
        public double lado3 { get; set; }
        public override double perimetro
        {
            get { return lado + lado2 + lado3; }
        }

        public override double Area
        {

            get {
                double p = perimetro / 2.0;
                return Math.Sqrt(p * (p - lado) * (p - lado2) * (p - lado3));
            }
        }
    }
    class Circulo:Quadrado 
    {
        public double raio { get; set; }
        public override double Area
        {
            get { return Math.PI * Math.Pow(raio,2); }
        }
        public override double perimetro
        {
            get { return 2 * Math.PI * raio; }
        }
    }
   
}
