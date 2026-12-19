using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace psi9_saedi_nihefe
{
    internal class Pais
    {
        public string Nome { get; set; }
        private List<Cidade> Cidades
        {
            get
            {
                return Cidades;
            }
        }
        public long Totalpopulacao
        {
            get { return Cidades.Sum(c => c.populacao); }
        }
        public void AdicionarPais(string nome)
        {
            Cidade cidades = new Cidade();
            cidades.Nome = nome;
            Cidades.Add(cidades);
        }
        public void AlterarPais(Pais p, string nome)
        {
            p.Nome = nome;
        }
        public void RemoverPais(Cidade c)
        {
            Cidades.Remove(c);
        }
    }
}
