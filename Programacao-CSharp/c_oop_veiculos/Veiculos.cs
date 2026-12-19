
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace c_oop_veiculos
{
    internal class Veiculos
    {

    }
    class Veiculo
    {
        public virtual string Marca { get; set; }
        public virtual string Modelo { get; set; }
        public virtual int AnoFabrico { get; set; }
        public virtual decimal Preco { get; set; }
        public Veiculo(string marca, string modelo, int ano, decimal preco)
        {
            Marca = marca;
            Modelo = modelo;
            AnoFabrico = ano;
            Preco = preco;

        }
        public virtual void MostrarDados()
        {
            Console.WriteLine($"Marca do automovel: {Marca}");
            Console.WriteLine($"Modelo do automovel: {Modelo}");
            Console.WriteLine($"Ano de Fabrico: {AnoFabrico}");
            Console.WriteLine($"preco: {Preco.ToString("F2") + "€"}");
        }
        public virtual decimal CalcularPrecofinal()
        {
            return Preco;
        }
        
    }
}
