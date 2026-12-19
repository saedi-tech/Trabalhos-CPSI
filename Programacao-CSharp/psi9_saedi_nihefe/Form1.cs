using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace psi9_saedi_nihefe
{
    public partial class formPaisesCidades : Form
    {
        private Cidade cidadeSelecionada = null;
        private Pais paisSelecionado = null;
        private List<Pais> pais = new List<Pais>();
        public formPaisesCidades()
        {
            InitializeComponent();
        }
        private bool ValidarPais()
        {
            // Verificar os dois campos obrigatórios da equipa.
            if (string.IsNullOrWhiteSpace(txtnomepais.Text))
            {
                MessageBox.Show("Introduza o nome do País");
                return false;
            }
            return true;
        }
        private void LimparFormulario(Control controlo)
        {
            // Limpar os controlos sem eliminar objetos das listas.
            foreach (Control item in controlo.Controls)
            {
                if (item is TextBox)
                    ((TextBox)item).Text = string.Empty;
                else if (item is DataGridView)
                    ((DataGridView)item).ClearSelection();
                else if (item is GroupBox)
                    ((GroupBox)item).Text = string.Empty;

                else if (item.HasChildren)
                    LimparFormulario(item);
            }
        }
        private void btnaddpais_Click(object sender, EventArgs e)
        {
            // Criar uma equipa com a sua própria lista de jogadores.
            Pais paiss = new Pais();
            paiss.Nome = txtnomepais.Text.Trim();
            pais.Add(paiss);
            // Add notifica automaticamente a grelha das equipas.
            
            // O utilizador seleciona a equipa depois de a adicionar.
            cidadeSelecionada = null;
            paisSelecionado = null;
            ConfigurarPais();
            LimparFormulario(this);
        }
        private void ConfigurarPais()
        {
            // Associar a lista de equipas uma única vez, no evento Load.
            gridPais.DataSource = pais;
            // Formatar as colunas geradas automaticamente.
            gridPais.Columns[0].HeaderText = "País";
            gridPais.Columns[1].HeaderText = "Total da população";
            gridPais.Columns[1].DefaultCellStyle.Format = "0.00";
            // Manter as linhas na mesma ordem da lista.
            foreach (DataGridViewColumn coluna in gridPais.Columns)
                coluna.SortMode = DataGridViewColumnSortMode.NotSortable;
            gridPais.ClearSelection();
        }

        private void btnalterarpais_Click(object sender, EventArgs e)
        {
            if (paisSelecionado == null)
            {
                MessageBox.Show("Escreva um País.");
                return;
            }
            
            // Alterar a equipa existente, mantendo a lista de jogadores.
            paisSelecionado.Nome = txtnomepais.Text.Trim();
            paisSelecionado = null;
            cidadeSelecionada = null;
            // O objeto existente mudou; notificar a grelha das equipas.
         
            LimparFormulario(this);
        }

        private void btnremoverpais_Click(object sender, EventArgs e)
        {
            if (paisSelecionado == null)
            {
                MessageBox.Show("Selecione primeiro uma equipa.");
                return;
            }
            // Remover a equipa retira também o acesso aos seus jogadores.
            // Remove notifica automaticamente a grelha das equipas.
            pais.Remove(paisSelecionado);
            paisSelecionado = null;
            cidadeSelecionada = null;
            ConfigurarPais();
            LimparFormulario(this);
        }

        private void formPaisesCidades_Load(object sender, EventArgs e)
        {
            ConfigurarPais();
            LimparFormulario(this);
        }
    }
}
