using System.ComponentModel;

namespace tudo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }

        //namespace winEquipasJogadores
        //    {
        //        public partial class formEquipasJogadores : Form
        //        {
        //            private BindingList<Equipa> equipas = new BindingList<Equipa>();
        //            private Equipa equipaSelecionada = null;
        //            private Jogador jogadorSelecionado = null;
        //            public formEquipasJogadores()
        //            {
        //                InitializeComponent();
        //            }
        //            private void LimparFormulario(Control controlo)
        //            {
        //                // Limpar os controlos sem eliminar objetos das listas.
        //                foreach (Control item in controlo.Controls)
        //                {
        //                    if (item is TextBox)
        //                        ((TextBox)item).Text = string.Empty;
        //                    else if (item is ComboBox)
        //                        ((ComboBox)item).SelectedIndex = -1;
        //                    else if (item is DataGridView)
        //                        ((DataGridView)item).ClearSelection();
        //                    else if (item.HasChildren)
        //                        LimparFormulario(item);
        //                }
        //            }
        //            private void ConfigurarEquipas()
        //            {
        //                // Associar a lista de equipas uma única vez, no evento Load.
        //                gridEquipas.DataSource = equipas;
        //                // Formatar as colunas geradas automaticamente.
        //                gridEquipas.Columns[0].HeaderText = "Equipa";
        //                gridEquipas.Columns[1].HeaderText = "Escalão";
        //                gridEquipas.Columns[2].HeaderText = "N.o de jogadores";
        //                gridEquipas.Columns[3].HeaderText = "Total de golos";
        //                gridEquipas.Columns[4].HeaderText = "Média de golos";
        //                gridEquipas.Columns[0].Width = 175;
        //                gridEquipas.Columns[1].Width = 100;
        //                gridEquipas.Columns[2].Width = 125;
        //                gridEquipas.Columns[3].Width = 125;
        //                gridEquipas.Columns[4].Width = 125;
        //                gridEquipas.Columns[4].DefaultCellStyle.Format = "0.00";
        //                // Manter as linhas na mesma ordem da lista.
        //                foreach (DataGridViewColumn coluna in gridEquipas.Columns)
        //                    coluna.SortMode = DataGridViewColumnSortMode.NotSortable;
        //                gridEquipas.ClearSelection();
        //            }
        //            private void ReporSelecaoEquipa()
        //            {
        //                gridEquipas.ClearSelection();
        //                // Manter a equipa selecionada, se o índice for válido.
        //                if (equipaSelecionada != null)
        //                {
        //                    int linha = equipas.IndexOf(equipaSelecionada);
        //                    if (linha >= 0 && linha < gridEquipas.Rows.Count)
        //                    {
        //                        gridEquipas.CurrentCell = gridEquipas.Rows[linha].Cells[0];
        //                        gridEquipas.Rows[linha].Selected = true;
        //                    }
        //                }
        //            }

        //            private bool ValidarEquipa()
        //            {
        //                // Verificar os dois campos obrigatórios da equipa.
        //                if (string.IsNullOrWhiteSpace(txtnomeequipa.Text) ||
        //                cbEscalao.SelectedIndex == -1)
        //                {
        //                    MessageBox.Show("Introduza o nome da equipa e selecione o escalão.");
        //                    return false;
        //                }
        //                return true;
        //            }
        //            private void Form1_Load(object sender, EventArgs e)
        //            {
        //                // Iniciar com listas vazias e sem seleções.
        //                ConfigurarEquipas();
        //                ConfigurarJogadores();
        //                LimparFormulario(this);
        //                cbEscalao.Items.AddRange(new string[] { "Sub-15", "Sub-17", "Sub-19", "Sénior" });
        //                cbposicao.Items.AddRange(new string[] { "Guarda-redes", "Defesa", "Médio", "Avançado" });
        //            }
        //            private void btnadd_Click(object sender, EventArgs e)
        //            {
        //                if (!ValidarEquipa())
        //                    return;
        //                // Criar uma equipa com a sua própria lista de jogadores.
        //                Equipa equipa = new Equipa();
        //                equipa.Nome = txtnomeequipa.Text.Trim();
        //                equipa.Escalao = cbEscalao.Text;
        //                // Add notifica automaticamente a grelha das equipas.
        //                equipas.Add(equipa);
        //                // O utilizador seleciona a equipa depois de a adicionar.
        //                equipaSelecionada = null;
        //                jogadorSelecionado = null;
        //                ConfigurarJogadores();
        //                LimparFormulario(this);
        //            }

        //            private void button3_Click(object sender, EventArgs e)
        //            {
        //                if (equipaSelecionada == null)
        //                {
        //                    MessageBox.Show("Selecione primeiro uma equipa.");
        //                    return;
        //                }
        //                if (!ValidarEquipa())
        //                    return;
        //                // Alterar a equipa existente, mantendo a lista de jogadores.
        //                equipaSelecionada.Nome = txtnomeequipa.Text.Trim();
        //                equipaSelecionada.Escalao = cbEscalao.Text;
        //                equipaSelecionada = null;
        //                jogadorSelecionado = null;
        //                // O objeto existente mudou; notificar a grelha das equipas.
        //                equipas.ResetBindings();
        //                ConfigurarJogadores();
        //                LimparFormulario(this);
        //            }

        //            private void button2_Click(object sender, EventArgs e)
        //            {
        //                if (equipaSelecionada == null)
        //                {
        //                    MessageBox.Show("Selecione primeiro uma equipa.");
        //                    return;
        //                }
        //                // Remover a equipa retira também o acesso aos seus jogadores.
        //                // Remove notifica automaticamente a grelha das equipas.
        //                equipas.Remove(equipaSelecionada);
        //                equipaSelecionada = null;
        //                jogadorSelecionado = null;
        //                ConfigurarJogadores();
        //                LimparFormulario(this);
        //            }
        //            private void ConfigurarJogadores()
        //            {
        //                // Atualizar a origem de dados.
        //                gridJogadores.DataSource = null;
        //                if (equipaSelecionada != null)
        //                {
        //                    gridJogadores.DataSource = equipaSelecionada.Jogadores;
        //                    // Formatar as colunas geradas automaticamente.
        //                    gridJogadores.Columns[0].HeaderText = "Jogador";
        //                    gridJogadores.Columns[1].HeaderText = "Número";
        //                    gridJogadores.Columns[2].HeaderText = "Posição";
        //                    gridJogadores.Columns[3].HeaderText = "Golos";
        //                    gridJogadores.Columns[0].Width = 210;
        //                    gridJogadores.Columns[1].Width = 85;
        //                    gridJogadores.Columns[2].Width = 155;
        //                    gridJogadores.Columns[3].Width = 90;
        //                    // Manter as linhas na mesma ordem da lista.
        //                    foreach (DataGridViewColumn coluna in gridJogadores.Columns)
        //                        coluna.SortMode = DataGridViewColumnSortMode.NotSortable;
        //                }
        //                gridJogadores.ClearSelection();
        //                // Ativar a gestão de jogadores apenas se existir equipa.
        //                groupBox1.Enabled = equipaSelecionada != null;
        //            }

        //            private void gridEquipas_CellClick(object sender, DataGridViewCellEventArgs e)
        //            {
        //                // Ignorar cabeçalhos e índices fora dos limites da lista.
        //                if (e.RowIndex < 0 || e.RowIndex >= equipas.Count)
        //                    return;
        //                equipaSelecionada = equipas[e.RowIndex];
        //                // Anular a seleção de jogadores da equipa anterior.
        //                jogadorSelecionado = null;
        //                txtnomeequipa.Text = equipaSelecionada.Nome;
        //                cbEscalao.Text = equipaSelecionada.Escalao;
        //                ConfigurarJogadores();
        //                LimparFormulario(groupBox1);
        //            }
        //            private bool ValidarJogador()
        //            {
        //                // TryParse verifica o texto numérico sem lançar uma exceção.
        //                if (string.IsNullOrWhiteSpace(txtnomejog.Text) ||
        //                cbposicao.SelectedIndex == -1)
        //                {
        //                    MessageBox.Show("Introduza o nome do jogador e selecione a posição");
        //                    return false;
        //                }
        //                if (!int.TryParse(txtnumero.Text, out int numero) || numero <= 0)
        //                {
        //                    MessageBox.Show("Introduza um número inteiro positivo para o jogador.");
        //                    return false;
        //                }
        //                if (!int.TryParse(txtgolos.Text, out int golos) || golos < 0)
        //                {
        //                    MessageBox.Show("Introduza um número inteiro de golos (zero ou superior)");
        //                    return false;
        //                }
        //                return true;
        //            }

        //            private void btnaddequipa_Click(object sender, EventArgs e)
        //            {
        //                // Adicionar um jogador à equipa selecionada.
        //                if (equipaSelecionada == null || !ValidarJogador())
        //                    return;
        //                // A equipa cria o jogador. Parse é seguro após a validação.
        //                equipaSelecionada.AdicionarJogador(txtnomejog.Text.Trim(),
        //                int.Parse(txtnumero.Text), cbposicao.Text,
        //                int.Parse(txtgolos.Text));
        //                // Atualizar a lista de jogadores e os totais da equipa.
        //                // Manter a equipa selecionada e anular a seleção do jogador.
        //                jogadorSelecionado = null;
        //                // A grelha de jogadores atualiza - se automaticamente após Add ou Remove.
        //                // Os totais calculados mudaram; atualizar a grelha de equipas.
        //                equipas.ResetBindings();
        //                ReporSelecaoEquipa();
        //                LimparFormulario(groupBox1);
        //            }

        //            private void gridJogadores_CellClick(object sender, DataGridViewCellEventArgs e)
        //            {
        //                // Verificar se existe uma equipa selecionada.
        //                if (equipaSelecionada == null)
        //                    return;
        //                // Verificar ambos os limites antes de aceder à lista.
        //                // Um cabeçalho tem índice - 1; uma linha extra pode ter índice Count.
        //                if (e.RowIndex < 0 || e.RowIndex >=
        //                equipaSelecionada.Jogadores.Count)
        //                    return;
        //                // A ordenação e a linha de inserção estão desativadas.
        //                // O índice da linha corresponde ao índice na lista de jogadores.
        //                jogadorSelecionado = equipaSelecionada.Jogadores[e.RowIndex];
        //                txtnomejog.Text = jogadorSelecionado.Nome;
        //                txtnumero.Text = jogadorSelecionado.Numero.ToString();
        //                cbposicao.Text = jogadorSelecionado.Posicao;
        //                txtgolos.Text = jogadorSelecionado.Golos.ToString();
        //            }

        //            private void btnalterarequipa_Click(object sender, EventArgs e)
        //            {
        //                // Alterar jogador
        //                if (equipaSelecionada == null || jogadorSelecionado == null)
        //                {
        //                    MessageBox.Show("Selecione primeiro um jogador.");
        //                    return;
        //                }
        //                if (!ValidarJogador())
        //                    return;
        //                // Alterar o jogador selecionado através da classe Equipa.
        //                equipaSelecionada.AlterarJogador(jogadorSelecionado,
        //                txtnomejog.Text.Trim(),
        //                int.Parse(txtnumero.Text), cbposicao.Text,
        //                int.Parse(txtgolos.Text));
        //                jogadorSelecionado = null;
        //                // As propriedades do jogador mudaram; atualizar a grelha de jogadores.
        //                equipaSelecionada.Jogadores.ResetBindings();
        //                // Os totais calculados mudaram; atualizar a grelha de equipas.
        //                equipas.ResetBindings();
        //                ReporSelecaoEquipa();
        //                LimparFormulario(groupBox1);
        //            }

        //            private void btnremoverjogador_Click(object sender, EventArgs e)
        //            {
        //                if (equipaSelecionada == null || jogadorSelecionado == null)
        //                {
        //                    MessageBox.Show("Selecione primeiro um jogador.");
        //                    return;
        //                }
        //                // Remover apenas o jogador, mantendo a equipa selecionada.
        //                equipaSelecionada.RemoverJogador(jogadorSelecionado);
        //                jogadorSelecionado = null;
        //                // A grelha de jogadores atualiza - se automaticamente após Add ou Remove.
        //                // Os totais calculados mudaram; atualizar a grelha de equipas.
        //                equipas.ResetBindings();
        //                ReporSelecaoEquipa();
        //                LimparFormulario(groupBox1);
    //    internal class Jogador
    //    {
    //        public string Nome { get; set; }
    //        public int Numero { get; set; }
    //        public string Posicao { get; set; }
    //        public int Golos { get; set; }
    //    }


    //    internal class Equipa
    //    {
    //        private BindingList<Jogador> jogadores = new BindingList<Jogador>();
    //        public string Nome { get; set; }
    //        public string Escalao { get; set; }
    //        public BindingList<Jogador> Jogadores
    //        {
    //            get { return jogadores; }
    //        }
    //        public int NumeroJogadores
    //        {
    //            get { return jogadores.Count; }
    //        }
    //        public int TotalGolos
    //        {
    //            get { return jogadores.Sum(j => j.Golos); }
    //        }
    //        public double MediaGolos
    //        {
    //            get
    //            {
    //                if (jogadores.Count == 0)
    //                    return 0;
    //                return (double)TotalGolos / jogadores.Count;
    //            }
    //        }
    //        public void AdicionarJogador(string nome, int numero, string posicao, int
    //golos)
    //        {
    //            Jogador j = new Jogador();
    //            j.Nome = nome;
    //            j.Numero = numero;
    //            j.Posicao = posicao;
    //            j.Golos = golos;
    //            jogadores.Add(j);
    //        }
    //        public void AlterarJogador(Jogador j, string nome, int numero,
    //        string posicao, int golos)
    //        {
    //            j.Nome = nome;
    //            j.Numero = numero;
    //            j.Posicao = posicao;
    //            j.Golos = golos;
    //        }
    //        public void RemoverJogador(Jogador j)
    //        {
    //            jogadores.Remove(j);
    //        }


            //            }

        }
    }
