using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace psi9_saedi_nihefe
{
    internal class Cidade
    {
        public string Nome { get; set; }
        public int populacao
        {
            get {
                return populacao;
            }
            set
            {
                if (populacao >= 0) 
                { 
                populacao = value;
                }

            }
        }
    }
}
