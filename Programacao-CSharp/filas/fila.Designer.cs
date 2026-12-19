namespace filas
{
    partial class fila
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
            this.txtmorada = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.inserir = new System.Windows.Forms.Button();
            this.txtidade = new System.Windows.Forms.TextBox();
            this.txtnprocesso = new System.Windows.Forms.TextBox();
            this.txtnome = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Nome = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nprocesso = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.idade = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.morada = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtmorada
            // 
            this.txtmorada.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtmorada.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtmorada.Location = new System.Drawing.Point(534, 720);
            this.txtmorada.Name = "txtmorada";
            this.txtmorada.Size = new System.Drawing.Size(539, 56);
            this.txtmorada.TabIndex = 53;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Franklin Gothic Demi", 16F);
            this.label1.Location = new System.Drawing.Point(82, 630);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(126, 50);
            this.label1.TabIndex = 52;
            this.label1.Text = "Idade";
            // 
            // inserir
            // 
            this.inserir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.inserir.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.inserir.Location = new System.Drawing.Point(1168, 710);
            this.inserir.Name = "inserir";
            this.inserir.Size = new System.Drawing.Size(254, 134);
            this.inserir.TabIndex = 51;
            this.inserir.Text = "Inserir";
            this.inserir.UseVisualStyleBackColor = true;
            this.inserir.Click += new System.EventHandler(this.inserir_Click);
            // 
            // txtidade
            // 
            this.txtidade.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtidade.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtidade.Location = new System.Drawing.Point(534, 628);
            this.txtidade.Name = "txtidade";
            this.txtidade.Size = new System.Drawing.Size(539, 56);
            this.txtidade.TabIndex = 50;
            // 
            // txtnprocesso
            // 
            this.txtnprocesso.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtnprocesso.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtnprocesso.Location = new System.Drawing.Point(534, 532);
            this.txtnprocesso.Name = "txtnprocesso";
            this.txtnprocesso.Size = new System.Drawing.Size(539, 56);
            this.txtnprocesso.TabIndex = 49;
            // 
            // txtnome
            // 
            this.txtnome.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtnome.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtnome.Location = new System.Drawing.Point(534, 442);
            this.txtnome.Name = "txtnome";
            this.txtnome.Size = new System.Drawing.Size(539, 56);
            this.txtnome.TabIndex = 48;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Franklin Gothic Demi", 16F);
            this.label4.Location = new System.Drawing.Point(82, 720);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(166, 50);
            this.label4.TabIndex = 47;
            this.label4.Text = "Morada";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Franklin Gothic Demi", 16F);
            this.label3.Location = new System.Drawing.Point(82, 538);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(302, 50);
            this.label3.TabIndex = 46;
            this.label3.Text = "Nº de processo";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Franklin Gothic Demi", 16F);
            this.label2.Location = new System.Drawing.Point(82, 444);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(131, 50);
            this.label2.TabIndex = 45;
            this.label2.Text = "Nome";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Nome,
            this.nprocesso,
            this.idade,
            this.morada});
            this.dataGridView1.Location = new System.Drawing.Point(91, 98);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 82;
            this.dataGridView1.RowTemplate.Height = 33;
            this.dataGridView1.Size = new System.Drawing.Size(1006, 289);
            this.dataGridView1.TabIndex = 44;
            // 
            // Nome
            // 
            this.Nome.HeaderText = "Nome";
            this.Nome.MinimumWidth = 10;
            this.Nome.Name = "Nome";
            this.Nome.ReadOnly = true;
            this.Nome.Width = 200;
            // 
            // nprocesso
            // 
            this.nprocesso.HeaderText = "Nº de processo";
            this.nprocesso.MinimumWidth = 10;
            this.nprocesso.Name = "nprocesso";
            this.nprocesso.ReadOnly = true;
            this.nprocesso.Width = 200;
            // 
            // idade
            // 
            this.idade.HeaderText = "Idade";
            this.idade.MinimumWidth = 10;
            this.idade.Name = "idade";
            this.idade.ReadOnly = true;
            this.idade.Width = 200;
            // 
            // morada
            // 
            this.morada.HeaderText = "Morada";
            this.morada.MinimumWidth = 10;
            this.morada.Name = "morada";
            this.morada.ReadOnly = true;
            this.morada.Width = 200;
            // 
            // fila
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1483, 1145);
            this.Controls.Add(this.txtmorada);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.inserir);
            this.Controls.Add(this.txtidade);
            this.Controls.Add(this.txtnprocesso);
            this.Controls.Add(this.txtnome);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dataGridView1);
            this.Name = "fila";
            this.Text = "fila";
            this.Load += new System.EventHandler(this.fila_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtmorada;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button inserir;
        private System.Windows.Forms.TextBox txtidade;
        private System.Windows.Forms.TextBox txtnprocesso;
        private System.Windows.Forms.TextBox txtnome;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Nome;
        private System.Windows.Forms.DataGridViewTextBoxColumn nprocesso;
        private System.Windows.Forms.DataGridViewTextBoxColumn idade;
        private System.Windows.Forms.DataGridViewTextBoxColumn morada;
    }
}