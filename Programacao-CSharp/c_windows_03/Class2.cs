using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace c_windows_03
{
    internal class Class2
    {
        public class Pais
        {

            // Uma linha de paises.txt: ID*Nome
            public int ID { get; set; }
            public string Nome { get; set; }
        }

        // Uma linha de cidades.txt: ID*Nome*Pais*Populacao*Area
        public class Cidade
        {
            public int ID { get; set; }
            public string Nome { get; set; }
            public string Pais { get; set; }
            public int Populacao { get; set; }
            public double Area { get; set; }
        }



    }
}
