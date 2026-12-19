namespace winTurmasAlunos
{
    partial class Form2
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
            this.btnAlterarTurma = new System.Windows.Forms.Button();
            this.btnRemoverTurma = new System.Windows.Forms.Button();
            this.btnAdicionarturma = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.txtTurma = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.gridTurma = new System.Windows.Forms.DataGridView();
            this.btnAlterarAluno = new System.Windows.Forms.Button();
            this.btnRemoverAluno = new System.Windows.Forms.Button();
            this.btnAddaluno = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.txtnomealuno = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtnprocesso = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.gridAluno = new System.Windows.Forms.DataGridView();
            this.btnRemover = new System.Windows.Forms.Button();
            this.btnAdicionar = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.gridTurma)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridAluno)).BeginInit();
            this.SuspendLayout();
            // 
            // btnAlterarTurma
            // 
            this.btnAlterarTurma.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAlterarTurma.Location = new System.Drawing.Point(668, 1033);
            this.btnAlterarTurma.Margin = new System.Windows.Forms.Padding(6);
            this.btnAlterarTurma.Name = "btnAlterarTurma";
            this.btnAlterarTurma.Size = new System.Drawing.Size(186, 79);
            this.btnAlterarTurma.TabIndex = 24;
            this.btnAlterarTurma.Text = "Alterar";
            this.btnAlterarTurma.UseVisualStyleBackColor = true;
            this.btnAlterarTurma.Click += new System.EventHandler(this.btnAlterarTurma_Click);
            // 
            // btnRemoverTurma
            // 
            this.btnRemoverTurma.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRemoverTurma.Location = new System.Drawing.Point(-511, 927);
            this.btnRemoverTurma.Margin = new System.Windows.Forms.Padding(6);
            this.btnRemoverTurma.Name = "btnRemoverTurma";
            this.btnRemoverTurma.Size = new System.Drawing.Size(376, 160);
            this.btnRemoverTurma.TabIndex = 23;
            this.btnRemoverTurma.Text = "Remover";
            this.btnRemoverTurma.UseVisualStyleBackColor = true;
            // 
            // btnAdicionarturma
            // 
            this.btnAdicionarturma.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdicionarturma.Location = new System.Drawing.Point(-495, 750);
            this.btnAdicionarturma.Margin = new System.Windows.Forms.Padding(6);
            this.btnAdicionarturma.Name = "btnAdicionarturma";
            this.btnAdicionarturma.Size = new System.Drawing.Size(186, 83);
            this.btnAdicionarturma.TabIndex = 22;
            this.btnAdicionarturma.Text = "Adicionar";
            this.btnAdicionarturma.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Franklin Gothic Medium", 18F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(-547, 594);
            this.label3.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(158, 61);
            this.label3.TabIndex = 21;
            this.label3.Text = "Turma";
            // 
            // txtTurma
            // 
            this.txtTurma.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTurma.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTurma.Location = new System.Drawing.Point(364, 869);
            this.txtTurma.Margin = new System.Windows.Forms.Padding(6);
            this.txtTurma.Name = "txtTurma";
            this.txtTurma.Size = new System.Drawing.Size(514, 56);
            this.txtTurma.TabIndex = 20;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Franklin Gothic Medium", 18F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(395, 86);
            this.label1.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(366, 61);
            this.label1.TabIndex = 18;
            this.label1.Text = "Adicionar Turma";
            // 
            // gridTurma
            // 
            this.gridTurma.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridTurma.Location = new System.Drawing.Point(234, 241);
            this.gridTurma.Margin = new System.Windows.Forms.Padding(6);
            this.gridTurma.Name = "gridTurma";
            this.gridTurma.RowHeadersWidth = 82;
            this.gridTurma.Size = new System.Drawing.Size(705, 505);
            this.gridTurma.TabIndex = 16;
            this.gridTurma.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridTurma_CellContentClick);
            // 
            // btnAlterarAluno
            // 
            this.btnAlterarAluno.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAlterarAluno.Location = new System.Drawing.Point(1886, 1122);
            this.btnAlterarAluno.Margin = new System.Windows.Forms.Padding(6);
            this.btnAlterarAluno.Name = "btnAlterarAluno";
            this.btnAlterarAluno.Size = new System.Drawing.Size(240, 80);
            this.btnAlterarAluno.TabIndex = 33;
            this.btnAlterarAluno.Text = "Alterar";
            this.btnAlterarAluno.UseVisualStyleBackColor = true;
            this.btnAlterarAluno.Click += new System.EventHandler(this.btnAlterarAluno_Click);
            // 
            // btnRemoverAluno
            // 
            this.btnRemoverAluno.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRemoverAluno.Location = new System.Drawing.Point(1575, 1122);
            this.btnRemoverAluno.Margin = new System.Windows.Forms.Padding(6);
            this.btnRemoverAluno.Name = "btnRemoverAluno";
            this.btnRemoverAluno.Size = new System.Drawing.Size(240, 80);
            this.btnRemoverAluno.TabIndex = 32;
            this.btnRemoverAluno.Text = "Remover";
            this.btnRemoverAluno.UseVisualStyleBackColor = true;
            this.btnRemoverAluno.Click += new System.EventHandler(this.btnRemoverAluno_Click);
            // 
            // btnAddaluno
            // 
            this.btnAddaluno.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddaluno.Location = new System.Drawing.Point(1292, 1122);
            this.btnAddaluno.Margin = new System.Windows.Forms.Padding(6);
            this.btnAddaluno.Name = "btnAddaluno";
            this.btnAddaluno.Size = new System.Drawing.Size(240, 80);
            this.btnAddaluno.TabIndex = 31;
            this.btnAddaluno.Text = "Adicionar";
            this.btnAddaluno.UseVisualStyleBackColor = true;
            this.btnAddaluno.Click += new System.EventHandler(this.btnAddaluno_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Franklin Gothic Medium", 18F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(1042, 993);
            this.label5.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(275, 61);
            this.label5.TabIndex = 30;
            this.label5.Text = "Nome aluno";
            // 
            // txtnomealuno
            // 
            this.txtnomealuno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtnomealuno.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtnomealuno.Location = new System.Drawing.Point(1483, 998);
            this.txtnomealuno.Margin = new System.Windows.Forms.Padding(6);
            this.txtnomealuno.Name = "txtnomealuno";
            this.txtnomealuno.Size = new System.Drawing.Size(432, 56);
            this.txtnomealuno.TabIndex = 29;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Franklin Gothic Medium", 18F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(1042, 812);
            this.label4.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(271, 61);
            this.label4.TabIndex = 28;
            this.label4.Text = "Nº processo";
            // 
            // txtnprocesso
            // 
            this.txtnprocesso.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtnprocesso.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtnprocesso.Location = new System.Drawing.Point(1483, 817);
            this.txtnprocesso.Margin = new System.Windows.Forms.Padding(6);
            this.txtnprocesso.Name = "txtnprocesso";
            this.txtnprocesso.Size = new System.Drawing.Size(432, 56);
            this.txtnprocesso.TabIndex = 27;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Franklin Gothic Medium", 18F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(1518, 86);
            this.label2.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(352, 61);
            this.label2.TabIndex = 26;
            this.label2.Text = "Adicionar Aluno";
            // 
            // gridAluno
            // 
            this.gridAluno.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridAluno.Location = new System.Drawing.Point(1337, 241);
            this.gridAluno.Margin = new System.Windows.Forms.Padding(6);
            this.gridAluno.Name = "gridAluno";
            this.gridAluno.RowHeadersWidth = 82;
            this.gridAluno.Size = new System.Drawing.Size(673, 505);
            this.gridAluno.TabIndex = 25;
            this.gridAluno.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridAluno_CellContentClick);
            // 
            // btnRemover
            // 
            this.btnRemover.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRemover.Location = new System.Drawing.Point(381, 1033);
            this.btnRemover.Margin = new System.Windows.Forms.Padding(6);
            this.btnRemover.Name = "btnRemover";
            this.btnRemover.Size = new System.Drawing.Size(235, 79);
            this.btnRemover.TabIndex = 35;
            this.btnRemover.Text = "Remover";
            this.btnRemover.UseVisualStyleBackColor = true;
            this.btnRemover.Click += new System.EventHandler(this.btnRemover_Click);
            // 
            // btnAdicionar
            // 
            this.btnAdicionar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdicionar.Location = new System.Drawing.Point(144, 1033);
            this.btnAdicionar.Margin = new System.Windows.Forms.Padding(6);
            this.btnAdicionar.Name = "btnAdicionar";
            this.btnAdicionar.Size = new System.Drawing.Size(186, 83);
            this.btnAdicionar.TabIndex = 34;
            this.btnAdicionar.Text = "Adicionar";
            this.btnAdicionar.UseVisualStyleBackColor = true;
            this.btnAdicionar.Click += new System.EventHandler(this.button2_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Franklin Gothic Medium", 18F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(173, 864);
            this.label6.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(158, 61);
            this.label6.TabIndex = 36;
            this.label6.Text = "Turma";
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(2195, 1274);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.btnRemover);
            this.Controls.Add(this.btnAdicionar);
            this.Controls.Add(this.btnAlterarAluno);
            this.Controls.Add(this.btnRemoverAluno);
            this.Controls.Add(this.btnAddaluno);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtnomealuno);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtnprocesso);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.gridAluno);
            this.Controls.Add(this.btnAlterarTurma);
            this.Controls.Add(this.btnRemoverTurma);
            this.Controls.Add(this.btnAdicionarturma);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtTurma);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.gridTurma);
            this.Name = "Form2";
            this.Text = "Form2";
            ((System.ComponentModel.ISupportInitialize)(this.gridTurma)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridAluno)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnAlterarTurma;
        private System.Windows.Forms.Button btnRemoverTurma;
        private System.Windows.Forms.Button btnAdicionarturma;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtTurma;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView gridTurma;
        private System.Windows.Forms.Button btnAlterarAluno;
        private System.Windows.Forms.Button btnRemoverAluno;
        private System.Windows.Forms.Button btnAddaluno;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtnomealuno;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtnprocesso;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView gridAluno;
        private System.Windows.Forms.Button btnRemover;
        private System.Windows.Forms.Button btnAdicionar;
        private System.Windows.Forms.Label label6;
    }
}