using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace c_poo_02
{
    enum TaxasIva
    {
        Isento = 0,
        Reduzida = 6,
        Intermédia = 13,
        Normal = 23,
    }
    internal class Produto
    {
        public decimal PrecoFinal
        {
            get { return Precobase * (1 + (decimal)iva / 100); }
        }
        private int id;// campo- id
        public int ID // propriedade 
        {
            get { return id; }
            set { id = value; }
        }
        private string desig;
        public string Design
        {
            get { return desig; }
            set { desig = value; }
        }


        private decimal precobase;
        public decimal Precobase //propriedade
        {
            get { return precobase; }
            set { precobase = value; }
        }
        private int stock;//valor inteiro 16 bits 
        public int Stock
        {
            get { return stock; ; }
            set { stock = value; }
        }
        private TaxasIva iva;
        // escrever propfull 
        public TaxasIva IVA
        {
            get { return iva; }
            set { iva = value; }
        }
        // metodos
        public void procedimentoatualizarstock(short Quantidade)
        {
            Stock = Stock + Quantidade;
        }
        public void atualizarpreco(decimal Percentagem)
        {
            Precobase = Precobase * (1 + Percentagem / 100);
        }


    }
    internal class Empregado
    {
        //• ID, número inteiro
        //• Sobrenome, texto
        //• Nome, texto
        //• Data de nascimento, Data/Hora
        //• Salário, valor real(decimal)

        private int id;// campo- id
        public int ID // propriedade 
        {
            get { return id; }
            set { id = value; }
        }
        private string sobrenome;// campo- id
        public string Sobrenome // propriedade 
        {
            get { return sobrenome; }
            set { sobrenome = value; }
        }
        private int nome;// campo- id
        public int Nome // propriedade 
        {
            get { return nome; }
            set { nome = value; }
        }
        private DateTime data;
        public DateTime DATA  // propriedade 
        {
            get { return data; }
            set { data = value; }
        }
        private decimal salario;
        public decimal Salario //propriedade
        {
            get { return salario; }
            set { salario = value; }
        }
        public void idade()
        {
            DateTime Data = new DateTime();
            int idade = DateTime.Now.Year - Data.Year;
            if (Data.Month > DateTime.Now.Month)
                idade--;
            if (Data.Month == DateTime.Now.Month && Data.Day > DateTime.Now.Day)
                idade--;
            Console.WriteLine(idade);
        }
        public int Idade
        {
            get
            {
                int idade = DateTime.Now.Year - DATA.Year;
                if
                    (DateTime.Now.AddYears(-idade) < data)
                    idade--;
                return idade;
            }
        }


        public string Dados
        {
            get
            {
                return $"{Nome} {Sobrenome}, idade={Idade}";
            }
        }
        public decimal SalarioLiquido
        {
            get
            {
                return salario -
                     salario * (decimal)0.15 - salario * (decimal)0.11;
            }
        }
        public void AtualizarSalario(decimal Percentagem)
        {
            salario = salario * (1 + Percentagem / 100);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
        }
    }
}
