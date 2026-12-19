using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace winTurmasAlunos
{
    internal class Turma
    {
        private List<Aluno> alunos = new List<Aluno>();
        public string Nome { get; set; } = "";
        public Professor DiretorTurma { get; set; }
        public string NomeDiretor
        {
            get
            {
                if (DiretorTurma == null) return "";
                return DiretorTurma.Nome;
            }
        }
        public List<Aluno> Alunos
        {
            get { return alunos; }
        }
        public int NumeroAlunos
        {
            get { return alunos.Count; }
        }
        public void AdicionarAluno(int numeroProcesso, string nome)
        {
            Aluno aluno = new Aluno();
            aluno.NumeroProcesso = numeroProcesso;
            aluno.Nome = nome;
            alunos.Add(aluno);
        }
        public void AlterarAluno(Aluno aluno, int numeroProcesso, string nome)
        {
            aluno.NumeroProcesso = numeroProcesso;
            aluno.Nome = nome;
        }
        public void RemoverAluno(Aluno aluno)
        {
            alunos.Remove(aluno);
        }
    }
}
