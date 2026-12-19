namespace winTurmasAlunos
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.gridTurma = new System.Windows.Forms.DataGridView();
            this.gridAluno = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtTurma = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btnAdicionarturma = new System.Windows.Forms.Button();
            this.btnRemoverTurma = new System.Windows.Forms.Button();
            this.btnAlterarTurma = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.txtnprocesso = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtnomealuno = new System.Windows.Forms.TextBox();
            this.btnAlterarAluno = new System.Windows.Forms.Button();
            this.btnRemoverAluno = new System.Windows.Forms.Button();
            this.btnAddaluno = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.gridTurma)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridAluno)).BeginInit();
            this.SuspendLayout();
            // 
            // gridTurma
            // 
            this.gridTurma.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridTurma.Location = new System.Drawing.Point(275, 214);
            this.gridTurma.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.gridTurma.Name = "gridTurma";
            this.gridTurma.RowHeadersWidth = 82;
            this.gridTurma.Size = new System.Drawing.Size(755, 539);
            this.gridTurma.TabIndex = 0;
            this.gridTurma.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridTurma_CellContentClick);
            // 
            // gridAluno
            // 
            this.gridAluno.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridAluno.Location = new System.Drawing.Point(1955, 214);
            this.gridAluno.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.gridAluno.Name = "gridAluno";
            this.gridAluno.RowHeadersWidth = 82;
            this.gridAluno.Size = new System.Drawing.Size(755, 539);
            this.gridAluno.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Franklin Gothic Medium", 18F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(502, 62);
            this.label1.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(366, 61);
            this.label1.TabIndex = 2;
            this.label1.Text = "Adicionar Turma";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Franklin Gothic Medium", 18F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(2154, 44);
            this.label2.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(352, 61);
            this.label2.TabIndex = 3;
            this.label2.Text = "Adicionar Aluno";
            // 
            // txtTurma
            // 
            this.txtTurma.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTurma.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTurma.Location = new System.Drawing.Point(516, 876);
            this.txtTurma.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtTurma.Name = "txtTurma";
            this.txtTurma.Size = new System.Drawing.Size(514, 56);
            this.txtTurma.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Franklin Gothic Medium", 18F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(264, 876);
            this.label3.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(158, 61);
            this.label3.TabIndex = 5;
            this.label3.Text = "Turma";
            // 
            // btnAdicionarturma
            // 
            this.btnAdicionarturma.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdicionarturma.Location = new System.Drawing.Point(316, 1032);
            this.btnAdicionarturma.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnAdicionarturma.Name = "btnAdicionarturma";
            this.btnAdicionarturma.Size = new System.Drawing.Size(186, 83);
            this.btnAdicionarturma.TabIndex = 6;
            this.btnAdicionarturma.Text = "Adicionar";
            this.btnAdicionarturma.UseVisualStyleBackColor = true;
            this.btnAdicionarturma.Click += new System.EventHandler(this.btnAdicionarturma_Click);
            // 
            // btnRemoverTurma
            // 
            this.btnRemoverTurma.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRemoverTurma.Location = new System.Drawing.Point(300, 1209);
            this.btnRemoverTurma.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnRemoverTurma.Name = "btnRemoverTurma";
            this.btnRemoverTurma.Size = new System.Drawing.Size(376, 160);
            this.btnRemoverTurma.TabIndex = 7;
            this.btnRemoverTurma.Text = "Remover";
            this.btnRemoverTurma.UseVisualStyleBackColor = true;
            this.btnRemoverTurma.Click += new System.EventHandler(this.btnRemoverTurma_Click);
            // 
            // btnAlterarTurma
            // 
            this.btnAlterarTurma.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAlterarTurma.Location = new System.Drawing.Point(603, 1023);
            this.btnAlterarTurma.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnAlterarTurma.Name = "btnAlterarTurma";
            this.btnAlterarTurma.Size = new System.Drawing.Size(186, 83);
            this.btnAlterarTurma.TabIndex = 8;
            this.btnAlterarTurma.Text = "Alterar";
            this.btnAlterarTurma.UseVisualStyleBackColor = true;
            this.btnAlterarTurma.Click += new System.EventHandler(this.btnAlterarTurma_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Franklin Gothic Medium", 18F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(1742, 846);
            this.label4.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(271, 61);
            this.label4.TabIndex = 10;
            this.label4.Text = "Nº processo";
            // 
            // txtnprocesso
            // 
            this.txtnprocesso.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtnprocesso.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtnprocesso.Location = new System.Drawing.Point(2101, 851);
            this.txtnprocesso.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtnprocesso.Name = "txtnprocesso";
            this.txtnprocesso.Size = new System.Drawing.Size(514, 56);
            this.txtnprocesso.TabIndex = 9;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Franklin Gothic Medium", 18F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(1742, 1027);
            this.label5.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(275, 61);
            this.label5.TabIndex = 12;
            this.label5.Text = "Nome aluno";
            // 
            // txtnomealuno
            // 
            this.txtnomealuno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtnomealuno.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtnomealuno.Location = new System.Drawing.Point(2101, 1032);
            this.txtnomealuno.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtnomealuno.Name = "txtnomealuno";
            this.txtnomealuno.Size = new System.Drawing.Size(514, 56);
            this.txtnomealuno.TabIndex = 11;
            // 
            // btnAlterarAluno
            // 
            this.btnAlterarAluno.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAlterarAluno.Location = new System.Drawing.Point(2334, 1160);
            this.btnAlterarAluno.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnAlterarAluno.Name = "btnAlterarAluno";
            this.btnAlterarAluno.Size = new System.Drawing.Size(376, 160);
            this.btnAlterarAluno.TabIndex = 15;
            this.btnAlterarAluno.Text = "Alterar";
            this.btnAlterarAluno.UseVisualStyleBackColor = true;
            // 
            // btnRemoverAluno
            // 
            this.btnRemoverAluno.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRemoverAluno.Location = new System.Drawing.Point(2076, 1370);
            this.btnRemoverAluno.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnRemoverAluno.Name = "btnRemoverAluno";
            this.btnRemoverAluno.Size = new System.Drawing.Size(376, 160);
            this.btnRemoverAluno.TabIndex = 14;
            this.btnRemoverAluno.Text = "Remover";
            this.btnRemoverAluno.UseVisualStyleBackColor = true;
            // 
            // btnAddaluno
            // 
            this.btnAddaluno.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddaluno.Location = new System.Drawing.Point(1854, 1160);
            this.btnAddaluno.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnAddaluno.Name = "btnAddaluno";
            this.btnAddaluno.Size = new System.Drawing.Size(376, 160);
            this.btnAddaluno.TabIndex = 13;
            this.btnAddaluno.Text = "Adicionar";
            this.btnAddaluno.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(2839, 1879);
            this.Controls.Add(this.btnAlterarAluno);
            this.Controls.Add(this.btnRemoverAluno);
            this.Controls.Add(this.btnAddaluno);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtnomealuno);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtnprocesso);
            this.Controls.Add(this.btnAlterarTurma);
            this.Controls.Add(this.btnRemoverTurma);
            this.Controls.Add(this.btnAdicionarturma);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtTurma);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.gridAluno);
            this.Controls.Add(this.gridTurma);
            this.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridTurma)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridAluno)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView gridTurma;
        private System.Windows.Forms.DataGridView gridAluno;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtTurma;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnAdicionarturma;
        private System.Windows.Forms.Button btnRemoverTurma;
        private System.Windows.Forms.Button btnAlterarTurma;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtnprocesso;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtnomealuno;
        private System.Windows.Forms.Button btnAlterarAluno;
        private System.Windows.Forms.Button btnRemoverAluno;
        private System.Windows.Forms.Button btnAddaluno;
    }
}

