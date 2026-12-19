namespace Projeto_Gestao_Produtos_WinForms;

partial class formProdutos
{
    private System.ComponentModel.IContainer components = null;
    private DataGridView gridProdutos;
    private TextBox textCodigo;
    private TextBox textDesignacao;
    private TextBox textStock;
    private TextBox textPreco;
    private ComboBox comboIVA;
    private Button buttonAdicionar;
    private Button buttonAlterar;
    private Button buttonEliminar;
    private Button buttonGuardar;
    private Button buttonNovo;
    private ErrorProvider erros;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        gridProdutos = new DataGridView();
        textCodigo = new TextBox();
        textDesignacao = new TextBox();
        textStock = new TextBox();
        textPreco = new TextBox();
        comboIVA = new ComboBox();
        buttonAdicionar = new Button();
        buttonAlterar = new Button();
        buttonEliminar = new Button();
        buttonGuardar = new Button();
        buttonNovo = new Button();
        erros = new ErrorProvider(components);
        labelCodigo = new Label();
        labelDesignacao = new Label();
        labelStock = new Label();
        labelPreco = new Label();
        labelIVA = new Label();
        label1 = new Label();
        label2 = new Label();
        label3 = new Label();
        label4 = new Label();
        label5 = new Label();
        ((System.ComponentModel.ISupportInitialize)gridProdutos).BeginInit();
        ((System.ComponentModel.ISupportInitialize)erros).BeginInit();
        SuspendLayout();
        // 
        // gridProdutos
        // 
        gridProdutos.AllowUserToAddRows = false;
        gridProdutos.AllowUserToDeleteRows = false;
        gridProdutos.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        gridProdutos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        gridProdutos.ColumnHeadersHeight = 34;
        gridProdutos.Location = new Point(22, 22);
        gridProdutos.MultiSelect = false;
        gridProdutos.Name = "gridProdutos";
        gridProdutos.ReadOnly = true;
        gridProdutos.RowHeadersWidth = 62;
        gridProdutos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridProdutos.Size = new Size(1361, 315);
        gridProdutos.TabIndex = 0;
        gridProdutos.CellClick += gridProdutos_CellClick;
        // 
        // textCodigo
        // 
        textCodigo.Location = new Point(150, 403);
        textCodigo.Name = "textCodigo";
        textCodigo.Size = new Size(125, 43);
        textCodigo.TabIndex = 0;
        textCodigo.Validating += textCodigo_Validating;
        textCodigo.Validated += textCodigo_Validated;
        // 
        // textDesignacao
        // 
        textDesignacao.Location = new Point(462, 403);
        textDesignacao.Name = "textDesignacao";
        textDesignacao.Size = new Size(270, 43);
        textDesignacao.TabIndex = 1;
        textDesignacao.Validating += textDesignacao_Validating;
        textDesignacao.Validated += textDesignacao_Validated;
        // 
        // textStock
        // 
        textStock.Location = new Point(880, 403);
        textStock.Name = "textStock";
        textStock.Size = new Size(125, 43);
        textStock.TabIndex = 2;
        textStock.Validating += textStock_Validating;
        textStock.Validated += textStock_Validated;
        // 
        // textPreco
        // 
        textPreco.Location = new Point(148, 466);
        textPreco.Name = "textPreco";
        textPreco.Size = new Size(127, 43);
        textPreco.TabIndex = 3;
        textPreco.Validating += textPreco_Validating;
        textPreco.Validated += textPreco_Validated;
        // 
        // comboIVA
        // 
        comboIVA.DropDownStyle = ComboBoxStyle.DropDownList;
        comboIVA.Location = new Point(462, 469);
        comboIVA.Name = "comboIVA";
        comboIVA.Size = new Size(165, 45);
        comboIVA.TabIndex = 4;
        comboIVA.Validating += comboIVA_Validating;
        comboIVA.Validated += comboIVA_Validated;
        // 
        // buttonAdicionar
        // 
        buttonAdicionar.BackColor = SystemColors.ButtonShadow;
        buttonAdicionar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        buttonAdicionar.Location = new Point(24, 537);
        buttonAdicionar.Name = "buttonAdicionar";
        buttonAdicionar.Size = new Size(120, 51);
        buttonAdicionar.TabIndex = 6;
        buttonAdicionar.Text = "Adicionar";
        buttonAdicionar.UseVisualStyleBackColor = false;
        buttonAdicionar.Click += buttonAdicionar_Click;
        // 
        // buttonAlterar
        // 
        buttonAlterar.BackColor = SystemColors.ButtonShadow;
        buttonAlterar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        buttonAlterar.Location = new Point(155, 537);
        buttonAlterar.Name = "buttonAlterar";
        buttonAlterar.Size = new Size(120, 51);
        buttonAlterar.TabIndex = 7;
        buttonAlterar.Text = "Alterar";
        buttonAlterar.UseVisualStyleBackColor = false;
        buttonAlterar.Click += buttonAlterar_Click;
        // 
        // buttonEliminar
        // 
        buttonEliminar.BackColor = SystemColors.ButtonShadow;
        buttonEliminar.CausesValidation = false;
        buttonEliminar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        buttonEliminar.Location = new Point(286, 537);
        buttonEliminar.Name = "buttonEliminar";
        buttonEliminar.Size = new Size(120, 51);
        buttonEliminar.TabIndex = 8;
        buttonEliminar.Text = "Eliminar";
        buttonEliminar.UseVisualStyleBackColor = false;
        buttonEliminar.Click += buttonEliminar_Click;
        // 
        // buttonGuardar
        // 
        buttonGuardar.BackColor = SystemColors.ButtonShadow;
        buttonGuardar.CausesValidation = false;
        buttonGuardar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        buttonGuardar.Location = new Point(649, 537);
        buttonGuardar.Name = "buttonGuardar";
        buttonGuardar.Size = new Size(160, 51);
        buttonGuardar.TabIndex = 9;
        buttonGuardar.Text = "Guardar ficheiro";
        buttonGuardar.UseVisualStyleBackColor = false;
        buttonGuardar.Click += buttonGuardar_Click;
        // 
        // buttonNovo
        // 
        buttonNovo.BackColor = SystemColors.ButtonShadow;
        buttonNovo.CausesValidation = false;
        buttonNovo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        buttonNovo.Location = new Point(417, 537);
        buttonNovo.Name = "buttonNovo";
        buttonNovo.Size = new Size(210, 51);
        buttonNovo.TabIndex = 10;
        buttonNovo.Text = "Novo / Limpar";
        buttonNovo.UseVisualStyleBackColor = false;
        buttonNovo.Click += buttonNovo_Click;
        // 
        // erros
        // 
        erros.ContainerControl = this;
        // 
        // labelCodigo
        // 
        labelCodigo.Location = new Point(0, 0);
        labelCodigo.Name = "labelCodigo";
        labelCodigo.Size = new Size(100, 23);
        labelCodigo.TabIndex = 1;
        // 
        // labelDesignacao
        // 
        labelDesignacao.Location = new Point(0, 0);
        labelDesignacao.Name = "labelDesignacao";
        labelDesignacao.Size = new Size(100, 23);
        labelDesignacao.TabIndex = 2;
        // 
        // labelStock
        // 
        labelStock.Location = new Point(0, 0);
        labelStock.Name = "labelStock";
        labelStock.Size = new Size(100, 23);
        labelStock.TabIndex = 3;
        // 
        // labelPreco
        // 
        labelPreco.Location = new Point(0, 0);
        labelPreco.Name = "labelPreco";
        labelPreco.Size = new Size(100, 23);
        labelPreco.TabIndex = 4;
        // 
        // labelIVA
        // 
        labelIVA.Location = new Point(0, 0);
        labelIVA.Name = "labelIVA";
        labelIVA.Size = new Size(100, 23);
        labelIVA.TabIndex = 5;
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Location = new Point(49, 406);
        label1.Name = "label1";
        label1.Size = new Size(105, 37);
        label1.TabIndex = 11;
        label1.Text = "Código";
        // 
        // label2
        // 
        label2.AutoSize = true;
        label2.Location = new Point(329, 403);
        label2.Name = "label2";
        label2.Size = new Size(155, 37);
        label2.TabIndex = 11;
        label2.Text = "Designação";
        // 
        // label3
        // 
        label3.AutoSize = true;
        label3.Location = new Point(793, 403);
        label3.Name = "label3";
        label3.Size = new Size(80, 37);
        label3.TabIndex = 11;
        label3.Text = "Stock";
        // 
        // label4
        // 
        label4.AutoSize = true;
        label4.Location = new Point(49, 472);
        label4.Name = "label4";
        label4.Size = new Size(83, 37);
        label4.TabIndex = 11;
        label4.Text = "Preço";
        // 
        // label5
        // 
        label5.AutoSize = true;
        label5.Location = new Point(381, 477);
        label5.Name = "label5";
        label5.Size = new Size(56, 37);
        label5.TabIndex = 11;
        label5.Text = "IVA";
        // 
        // formProdutos
        // 
        AutoScaleDimensions = new SizeF(15F, 37F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1411, 620);
        Controls.Add(label3);
        Controls.Add(label2);
        Controls.Add(label5);
        Controls.Add(label4);
        Controls.Add(label1);
        Controls.Add(gridProdutos);
        Controls.Add(labelCodigo);
        Controls.Add(labelDesignacao);
        Controls.Add(labelStock);
        Controls.Add(labelPreco);
        Controls.Add(labelIVA);
        Controls.Add(textCodigo);
        Controls.Add(textDesignacao);
        Controls.Add(textStock);
        Controls.Add(textPreco);
        Controls.Add(comboIVA);
        Controls.Add(buttonAdicionar);
        Controls.Add(buttonAlterar);
        Controls.Add(buttonEliminar);
        Controls.Add(buttonGuardar);
        Controls.Add(buttonNovo);
        Font = new Font("Segoe UI", 10F);
        MinimumSize = new Size(850, 650);
        Name = "formProdutos";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Gestão de produtos";
        Load += formProdutos_Load;
        ((System.ComponentModel.ISupportInitialize)gridProdutos).EndInit();
        ((System.ComponentModel.ISupportInitialize)erros).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private Label labelCodigo;
    private Label labelDesignacao;
    private Label labelStock;
    private Label labelPreco;
    private Label labelIVA;
    private Label label3;
    private Label label2;
    private Label label1;
    private Label label4;
    private Label label5;
}
