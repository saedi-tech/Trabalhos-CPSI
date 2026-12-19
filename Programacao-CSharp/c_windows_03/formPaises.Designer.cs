namespace c_windows_03
{
    partial class formPaises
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
            gridPaises = new DataGridView();
            txtId = new TextBox();
            ID = new Label();
            label2 = new Label();
            txtNome = new TextBox();
            btnInserir = new Button();
            btnAlterar = new Button();
            btnGuardar = new Button();
            btnLimpar = new Button();
            ((System.ComponentModel.ISupportInitialize)gridPaises).BeginInit();
            SuspendLayout();
            // 
            // gridPaises
            // 
            gridPaises.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridPaises.Location = new Point(67, 58);
            gridPaises.Name = "gridPaises";
            gridPaises.RowHeadersWidth = 82;
            gridPaises.Size = new Size(508, 813);
            gridPaises.TabIndex = 0;
            gridPaises.CellContentClick += dataGridView1_CellContentClick;
            // 
            // txtId
            // 
            txtId.BorderStyle = BorderStyle.FixedSingle;
            txtId.Font = new Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtId.Location = new Point(828, 135);
            txtId.Name = "txtId";
            txtId.Size = new Size(264, 57);
            txtId.TabIndex = 1;
            txtId.TextChanged += textBox1_TextChanged;
            // 
            // ID
            // 
            ID.AutoSize = true;
            ID.Font = new Font("Franklin Gothic Medium", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ID.Location = new Point(683, 142);
            ID.Name = "ID";
            ID.Size = new Size(53, 43);
            ID.TabIndex = 2;
            ID.Text = "ID";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Franklin Gothic Medium", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(669, 362);
            label2.Name = "label2";
            label2.Size = new Size(114, 43);
            label2.TabIndex = 3;
            label2.Text = "Nome";
            // 
            // txtNome
            // 
            txtNome.BorderStyle = BorderStyle.FixedSingle;
            txtNome.Font = new Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNome.Location = new Point(828, 362);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(489, 57);
            txtNome.TabIndex = 4;
            txtNome.TextChanged += txtNome_TextChanged;
            // 
            // btnInserir
            // 
            btnInserir.Image = Properties.Resources.inserir;
            btnInserir.Location = new Point(701, 526);
            btnInserir.Name = "btnInserir";
            btnInserir.Size = new Size(150, 131);
            btnInserir.TabIndex = 5;
            btnInserir.Text = "Inserir";
            btnInserir.TextAlign = ContentAlignment.BottomCenter;
            btnInserir.UseVisualStyleBackColor = true;
            btnInserir.Click += button1_Click;
            // 
            // btnAlterar
            // 
            btnAlterar.Image = Properties.Resources.alterar;
            btnAlterar.Location = new Point(942, 526);
            btnAlterar.Name = "btnAlterar";
            btnAlterar.Size = new Size(150, 131);
            btnAlterar.TabIndex = 6;
            btnAlterar.Text = "Alterar";
            btnAlterar.TextAlign = ContentAlignment.BottomCenter;
            btnAlterar.UseVisualStyleBackColor = true;
            btnAlterar.Click += button2_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Image = Properties.Resources.Guardar;
            btnGuardar.Location = new Point(1167, 526);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(150, 131);
            btnGuardar.TabIndex = 7;
            btnGuardar.Text = "Guardar";
            btnGuardar.TextAlign = ContentAlignment.BottomCenter;
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += button3_Click;
            // 
            // btnLimpar
            // 
            btnLimpar.Location = new Point(904, 690);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(218, 82);
            btnLimpar.TabIndex = 8;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = true;
            btnLimpar.Click += btnLimpar_Click;
            // 
            // formPaises
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1431, 970);
            Controls.Add(btnLimpar);
            Controls.Add(btnGuardar);
            Controls.Add(btnAlterar);
            Controls.Add(btnInserir);
            Controls.Add(txtNome);
            Controls.Add(label2);
            Controls.Add(ID);
            Controls.Add(txtId);
            Controls.Add(gridPaises);
            Name = "formPaises";
            Text = "formPaises";
            Load += formPaises_Load;
            ((System.ComponentModel.ISupportInitialize)gridPaises).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView gridPaises;
        private TextBox txtId;
        private Label ID;
        private Label label2;
        private TextBox txtNome;
        private Button btnInserir;
        private Button btnAlterar;
        private Button btnGuardar;
        private Button btnLimpar;
    }
}