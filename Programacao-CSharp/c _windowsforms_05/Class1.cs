using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace c__windowsforms_05
{
    internal class Class1
    {
        internal class Distrito
        {
            private int id;
            private string nome;
            public int Id { get => id; set => id = value; }
            public string Nome { get => nome; set => nome = value; }
        }
        internal class Concelho
        {
            private int id;
            private string nome;
            private string distrito;
            private double area;
            private int população;
            public int Id { get => id; set => id = value; }
            public string Nome { get => nome; set => nome = value; }
            public string Distrito { get => distrito; set => distrito = value; }
            public double Area { get => area; set => area = value; }
            public int População { get => população; set => população = value; }
        }

    }
}
