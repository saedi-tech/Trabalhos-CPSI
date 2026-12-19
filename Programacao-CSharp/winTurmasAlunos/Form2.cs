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
    public partial class Form2 : Form
    {

        List<Turma> turmas = new List<Turma>();
        Turma turmaSelecionada = null;
        Aluno alunoSelecionado = null;
        public Form2()
        {
            InitializeComponent();
        }
        private void ConfigurarTurmas()
        {
            gridTurma.DataSource = null;
            gridTurma.DataSource = turmas;
            gridTurma.Columns[0].HeaderText = "Turma";
            gridTurma.Columns[1].HeaderText = "Nº de alunos";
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
                gridAluno.Columns[0].HeaderText = "Nº de processo";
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

        private void button2_Click(object sender, EventArgs e)
        {
            //adicionar turma
            Turma turma = new Turma();
            turma.Nome = txtTurma.Text;
            turmas.Add(turma);
            LimparCamposTurma();
            ConfigurarTurmas();
            ConfigurarAlunos();
        }

        private void btnRemover_Click(object sender, EventArgs e)
        {
            if (turmaSelecionada == null) return;
            turmas.Remove(turmaSelecionada);
            LimparCamposTurma();
            ConfigurarTurmas();
            ConfigurarAlunos();
        }

        private void btnAlterarTurma_Click(object sender, EventArgs e)
        {
            if (turmaSelecionada == null) return;
            turmaSelecionada.Nome = txtnomealuno.Text;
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

        private void btnAddaluno_Click(object sender, EventArgs e)
        {
            if (turmaSelecionada == null) return;
            int numero;
            if (!int.TryParse(txtnprocesso.Text, out numero))
            {
                MessageBox.Show("Indique um número de processo válido.");
                return;
            }
            turmaSelecionada.AdicionarAluno(numero, txtnomealuno.Text);
            LimparCamposAluno();
            ConfigurarAlunos();
            ConfigurarTurmas();
        }

        private void gridAluno_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (turmaSelecionada != null && e.RowIndex >= 0)
            {
                alunoSelecionado = turmaSelecionada.Alunos[e.RowIndex];
                txtnprocesso.Text =
                alunoSelecionado.NumeroProcesso.ToString();
                txtnomealuno.Text = alunoSelecionado.Nome;
            }
        }

        private void btnAlterarAluno_Click(object sender, EventArgs e)
        {
            if (turmaSelecionada == null || alunoSelecionado == null)
                return;
            int numero;
            if (!int.TryParse(txtnprocesso.Text, out numero))
            {
                MessageBox.Show("Indique um número de processo válido.");
                return;
            }
            turmaSelecionada.AlterarAluno(
            alunoSelecionado, numero, txtnomealuno.Text);
            LimparCamposAluno();
            ConfigurarAlunos();
        }

        private void btnRemoverAluno_Click(object sender, EventArgs e)
        {
            if (turmaSelecionada == null || alunoSelecionado == null)
                return;
            turmaSelecionada.RemoverAluno(alunoSelecionado);
            LimparCamposAluno();
            ConfigurarAlunos();
            ConfigurarTurmas();
        }
    }
}
