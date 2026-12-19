namespace c_windows_03
{
    partial class formCidades
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            btnLimpar = new Button();
            btnGuardar = new Button();
            btnAlterar = new Button();
            btnInserir = new Button();
            txtNome = new TextBox();
            label2 = new Label();
            ID = new Label();
            txtId = new TextBox();
            gridPaises = new DataGridView();
            label1 = new Label();
            txtPop = new TextBox();
            label3 = new Label();
            txtArea = new TextBox();
            label4 = new Label();
            cbPais = new ComboBox();
            erros = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)gridPaises).BeginInit();
            ((System.ComponentModel.ISupportInitialize)erros).BeginInit();
            SuspendLayout();
            // 
            // btnLimpar
            // 
            btnLimpar.Location = new Point(926, 839);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(218, 82);
            btnLimpar.TabIndex = 17;
            btnLimpar.Text = "Eliminar";
            btnLimpar.UseVisualStyleBackColor = true;
            btnLimpar.Click += btnLimpar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Image = Properties.Resources.Guardar;
            btnGuardar.Location = new Point(1189, 675);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(150, 131);
            btnGuardar.TabIndex = 16;
            btnGuardar.Text = "Guardar";
            btnGuardar.TextAlign = ContentAlignment.BottomCenter;
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnAlterar
            // 
            btnAlterar.Image = Properties.Resources.alterar;
            btnAlterar.Location = new Point(964, 675);
            btnAlterar.Name = "btnAlterar";
            btnAlterar.Size = new Size(150, 131);
            btnAlterar.TabIndex = 15;
            btnAlterar.Text = "Alterar";
            btnAlterar.TextAlign = ContentAlignment.BottomCenter;
            btnAlterar.UseVisualStyleBackColor = true;
            btnAlterar.Click += btnAlterar_Click;
            // 
            // btnInserir
            // 
            btnInserir.Image = Properties.Resources.inserir;
            btnInserir.Location = new Point(723, 675);
            btnInserir.Name = "btnInserir";
            btnInserir.Size = new Size(150, 131);
            btnInserir.TabIndex = 14;
            btnInserir.Text = "Inserir";
            btnInserir.TextAlign = ContentAlignment.BottomCenter;
            btnInserir.UseVisualStyleBackColor = true;
            btnInserir.Click += btnInserir_Click;
            // 
            // txtNome
            // 
            txtNome.BorderStyle = BorderStyle.FixedSingle;
            txtNome.Font = new Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNome.Location = new Point(879, 347);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(489, 57);
            txtNome.TabIndex = 13;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Franklin Gothic Medium", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(674, 354);
            label2.Name = "label2";
            label2.Size = new Size(114, 43);
            label2.TabIndex = 12;
            label2.Text = "Nome";
            // 
            // ID
            // 
            ID.AutoSize = true;
            ID.Font = new Font("Franklin Gothic Medium", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ID.Location = new Point(688, 134);
            ID.Name = "ID";
            ID.Size = new Size(53, 43);
            ID.TabIndex = 11;
            ID.Text = "ID";
            // 
            // txtId
            // 
            txtId.BorderStyle = BorderStyle.FixedSingle;
            txtId.Font = new Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtId.Location = new Point(879, 120);
            txtId.Name = "txtId";
            txtId.Size = new Size(264, 57);
            txtId.TabIndex = 10;
            // 
            // gridPaises
            // 
            gridPaises.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridPaises.Location = new Point(72, 50);
            gridPaises.Name = "gridPaises";
            gridPaises.RowHeadersWidth = 82;
            gridPaises.Size = new Size(508, 813);
            gridPaises.TabIndex = 9;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Franklin Gothic Medium", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(674, 238);
            label1.Name = "label1";
            label1.Size = new Size(87, 43);
            label1.TabIndex = 18;
            label1.Text = "País";
            // 
            // txtPop
            // 
            txtPop.BorderStyle = BorderStyle.FixedSingle;
            txtPop.Font = new Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPop.Location = new Point(879, 437);
            txtPop.Name = "txtPop";
            txtPop.Size = new Size(489, 57);
            txtPop.TabIndex = 21;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Franklin Gothic Medium", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(655, 444);
            label3.Name = "label3";
            label3.Size = new Size(187, 43);
            label3.TabIndex = 20;
            label3.Text = "População";
            // 
            // txtArea
            // 
            txtArea.BorderStyle = BorderStyle.FixedSingle;
            txtArea.Font = new Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtArea.Location = new Point(879, 531);
            txtArea.Name = "txtArea";
            txtArea.Size = new Size(489, 57);
            txtArea.TabIndex = 23;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Franklin Gothic Medium", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(674, 538);
            label4.Name = "label4";
            label4.Size = new Size(92, 43);
            label4.TabIndex = 22;
            label4.Text = "Área";
            // 
            // cbPais
            // 
            cbPais.Font = new Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbPais.FormattingEnabled = true;
            cbPais.Location = new Point(879, 230);
            cbPais.Name = "cbPais";
            cbPais.Size = new Size(489, 58);
            cbPais.TabIndex = 24;
            // 
            // erros
            // 
            erros.ContainerControl = this;
            // 
            // formCidades
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1466, 1002);
            Controls.Add(cbPais);
            Controls.Add(txtArea);
            Controls.Add(label4);
            Controls.Add(txtPop);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(btnLimpar);
            Controls.Add(btnGuardar);
            Controls.Add(btnAlterar);
            Controls.Add(btnInserir);
            Controls.Add(txtNome);
            Controls.Add(label2);
            Controls.Add(ID);
            Controls.Add(txtId);
            Controls.Add(gridPaises);
            Name = "formCidades";
            Text = "formCidades";
            Load += formCidades_Load;
            ((System.ComponentModel.ISupportInitialize)gridPaises).EndInit();
            ((System.ComponentModel.ISupportInitialize)erros).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnLimpar;
        private Button btnGuardar;
        private Button btnAlterar;
        private Button btnInserir;
        private TextBox txtNome;
        private Label label2;
        private Label ID;
        private TextBox txtId;
        private DataGridView gridPaises;
        private Label label1;
        private TextBox txtPop;
        private Label label3;
        private TextBox txtArea;
        private Label label4;
        private ComboBox cbPais;
        private ErrorProvider erros;
    }
}