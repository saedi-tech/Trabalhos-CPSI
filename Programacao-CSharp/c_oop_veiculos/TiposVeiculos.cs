using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace c_oop_veiculos
{
    internal class TiposVeiculos
    {
    }
    class Automovel : Veiculo
    {
        public byte NumeroPortas {  get; set; }
        public Automovel(string marca, string modelo, int ano, decimal preco, byte numeroPortas) : base(marca, modelo, ano,preco)
        {
            NumeroPortas=numeroPortas;

        }
        public override void MostrarDados()
        {
            base.MostrarDados();
        }
        public override decimal CalcularPrecofinal()
        {
            return base.CalcularPrecofinal() * 0.1m + Preco;
        }
    }
    class Motociclo : Veiculo
    {
        public int Cilindrada { get; set; }
        public Motociclo(string marca, string modelo, int ano, decimal preco, int cilindrada) : base(marca, modelo, ano, preco)
        {
            Cilindrada=cilindrada;
        }
        public override void MostrarDados()
        {
            base.MostrarDados();
        }
        public override decimal CalcularPrecofinal()
        {
            return base.CalcularPrecofinal() * 0.05m + Preco;
        }
    }
    class AutomovelEletrico : Automovel
    {
        public int Autonomia {  get; set; }
        public AutomovelEletrico(string marca, string modelo, int ano, decimal preco, byte numeroPortas, int autonomia) : base(marca, modelo, ano, preco, numeroPortas)
        {
            Autonomia=autonomia;
        }
        public override void MostrarDados()
        {
            base.MostrarDados();
        }
        public override decimal CalcularPrecofinal()
        {
            return base.CalcularPrecofinal() - 500;
        }
    }

}
