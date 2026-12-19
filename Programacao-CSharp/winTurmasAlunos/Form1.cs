using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace winTurmasAlunos
{
    public partial class Form1 : Form
    {
        List<Turma> turmas = new List<Turma>();
        Turma turmaSelecionada = null;
        Aluno alunoSelecionado = null;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void ConfigurarTurmas()
        {
            gridTurma.DataSource = null;
            gridTurma.DataSource = turmas;
            gridTurma.Columns[0].HeaderText = "Turma";
            gridTurma.Columns[1].HeaderText = "N.o de alunos";
            gridTurma.Columns[0].Width = 180;
            gridTurma.Columns[1].Width = 120;
            gridTurma.ClearSelection();
        }
        private void ConfigurarAlunos()
        {
            gridAluno.DataSource = null;
            if (turmaSelecionada != null)
            {
                gridAluno.DataSource = turmaSelecionada.Alunos;
                gridAluno.Columns[0].HeaderText = "N.o de processo";
                gridAluno.Columns[1].HeaderText = "Nome";
                gridAluno.Columns[0].Width = 140;
                gridAluno.Columns[1].Width = 230;
            }
            gridAluno.ClearSelection();
        }
        private void LimparCamposAluno()
        {
            txtnprocesso.Clear();
            txtnomealuno.Clear();
            alunoSelecionado = null;
            gridAluno.ClearSelection();
        }
        private void LimparCamposTurma()
        {
            txtTurma.Clear();
            turmaSelecionada = null;
            alunoSelecionado = null;
            gridTurma.ClearSelection();
            LimparCamposAluno();
        }

        private void btnAdicionarturma_Click(object sender, EventArgs e)
        {
            Turma turma = new Turma();
            turma.Nome = txtTurma.Text;
            turmas.Add(turma);
            LimparCamposTurma();
            ConfigurarTurmas();
            ConfigurarAlunos();
        }

        private void btnAlterarTurma_Click(object sender, EventArgs e)
        {
            if (turmaSelecionada == null) return;
            turmaSelecionada.Nome = txtTurma.Text;
            LimparCamposTurma();
            ConfigurarTurmas();
            ConfigurarAlunos();
        }

        private void btnRemoverTurma_Click(object sender, EventArgs e)
        {
            if (turmaSelecionada == null) return;
            turmas.Remove(turmaSelecionada);
            LimparCamposTurma();
            ConfigurarTurmas();
            ConfigurarAlunos();
        }

        private void gridTurma_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                turmaSelecionada = turmas[e.RowIndex];
                txtTurma.Text = turmaSelecionada.Nome;
                LimparCamposAluno();
                ConfigurarAlunos();
            }
        }
    }
}
