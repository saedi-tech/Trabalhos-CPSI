namespace testemod7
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
            this.gravar_fich = new System.Windows.Forms.Button();
            this.inserir = new System.Windows.Forms.Button();
            this.txtidade = new System.Windows.Forms.TextBox();
            this.txtapelido = new System.Windows.Forms.TextBox();
            this.txtnome = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.codigo = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.txtsalario = new System.Windows.Forms.TextBox();
            this.Nome = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Altura = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.a_nascimento = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnmaisvelho = new System.Windows.Forms.Button();
            this.btnSortudos = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // gravar_fich
            // 
            this.gravar_fich.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gravar_fich.Location = new System.Drawing.Point(1163, 826);
            this.gravar_fich.Name = "gravar_fich";
            this.gravar_fich.Size = new System.Drawing.Size(203, 116);
            this.gravar_fich.TabIndex = 51;
            this.gravar_fich.Text = "Gravar no ficheiro";
            this.gravar_fich.UseVisualStyleBackColor = true;
            this.gravar_fich.Click += new System.EventHandler(this.gravar_fich_Click);
            // 
            // inserir
            // 
            this.inserir.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.inserir.Location = new System.Drawing.Point(950, 826);
            this.inserir.Name = "inserir";
            this.inserir.Size = new System.Drawing.Size(203, 116);
            this.inserir.TabIndex = 50;
            this.inserir.Text = "Inserir";
            this.inserir.UseVisualStyleBackColor = true;
            this.inserir.Click += new System.EventHandler(this.inserir_Click);
            // 
            // txtidade
            // 
            this.txtidade.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtidade.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtidade.Location = new System.Drawing.Point(633, 616);
            this.txtidade.Name = "txtidade";
            this.txtidade.Size = new System.Drawing.Size(539, 56);
            this.txtidade.TabIndex = 49;
            // 
            // txtapelido
            // 
            this.txtapelido.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtapelido.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtapelido.Location = new System.Drawing.Point(633, 514);
            this.txtapelido.Name = "txtapelido";
            this.txtapelido.Size = new System.Drawing.Size(539, 56);
            this.txtapelido.TabIndex = 48;
            // 
            // txtnome
            // 
            this.txtnome.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtnome.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtnome.Location = new System.Drawing.Point(633, 424);
            this.txtnome.Name = "txtnome";
            this.txtnome.Size = new System.Drawing.Size(539, 56);
            this.txtnome.TabIndex = 47;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Franklin Gothic Demi", 16F);
            this.label4.Location = new System.Drawing.Point(195, 616);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(126, 50);
            this.label4.TabIndex = 46;
            this.label4.Text = "Idade";
            // 
            // codigo
            // 
            this.codigo.AutoSize = true;
            this.codigo.Font = new System.Drawing.Font("Franklin Gothic Demi", 16F);
            this.codigo.Location = new System.Drawing.Point(195, 522);
            this.codigo.Name = "codigo";
            this.codigo.Size = new System.Drawing.Size(162, 50);
            this.codigo.TabIndex = 45;
            this.codigo.Text = "Apelido";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Franklin Gothic Demi", 16F);
            this.label2.Location = new System.Drawing.Point(199, 432);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(131, 50);
            this.label2.TabIndex = 44;
            this.label2.Text = "Nome";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AllowUserToOrderColumns = true;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Nome,
            this.Altura,
            this.a_nascimento,
            this.Column1});
            this.dataGridView1.Location = new System.Drawing.Point(190, 80);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 82;
            this.dataGridView1.RowTemplate.Height = 33;
            this.dataGridView1.Size = new System.Drawing.Size(982, 289);
            this.dataGridView1.TabIndex = 43;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Franklin Gothic Demi", 16F);
            this.label1.Location = new System.Drawing.Point(195, 711);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(153, 50);
            this.label1.TabIndex = 52;
            this.label1.Text = "Salário";
            // 
            // txtsalario
            // 
            this.txtsalario.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtsalario.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtsalario.Location = new System.Drawing.Point(633, 709);
            this.txtsalario.Name = "txtsalario";
            this.txtsalario.Size = new System.Drawing.Size(539, 56);
            this.txtsalario.TabIndex = 53;
            // 
            // Nome
            // 
            this.Nome.HeaderText = "Nome";
            this.Nome.MinimumWidth = 10;
            this.Nome.Name = "Nome";
            this.Nome.ReadOnly = true;
            this.Nome.Width = 200;
            // 
            // Altura
            // 
            this.Altura.HeaderText = "Apelido";
            this.Altura.MinimumWidth = 10;
            this.Altura.Name = "Altura";
            this.Altura.ReadOnly = true;
            this.Altura.Width = 200;
            // 
            // a_nascimento
            // 
            this.a_nascimento.HeaderText = "Idade";
            this.a_nascimento.MinimumWidth = 10;
            this.a_nascimento.Name = "a_nascimento";
            this.a_nascimento.ReadOnly = true;
            this.a_nascimento.Width = 200;
            // 
            // Column1
            // 
            this.Column1.HeaderText = "Salário";
            this.Column1.MinimumWidth = 10;
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            this.Column1.Width = 200;
            // 
            // btnmaisvelho
            // 
            this.btnmaisvelho.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnmaisvelho.Location = new System.Drawing.Point(1163, 967);
            this.btnmaisvelho.Name = "btnmaisvelho";
            this.btnmaisvelho.Size = new System.Drawing.Size(203, 126);
            this.btnmaisvelho.TabIndex = 54;
            this.btnmaisvelho.Text = "Mais velho";
            this.btnmaisvelho.UseVisualStyleBackColor = true;
            this.btnmaisvelho.Click += new System.EventHandler(this.btnmaisvelho_Click);
            // 
            // btnSortudos
            // 
            this.btnSortudos.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSortudos.Location = new System.Drawing.Point(950, 967);
            this.btnSortudos.Name = "btnSortudos";
            this.btnSortudos.Size = new System.Drawing.Size(203, 126);
            this.btnSortudos.TabIndex = 55;
            this.btnSortudos.Text = "Salário superior a média";
            this.btnSortudos.UseVisualStyleBackColor = true;
            this.btnSortudos.Click += new System.EventHandler(this.btnSortudos_Click);
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1413, 1189);
            this.Controls.Add(this.btnSortudos);
            this.Controls.Add(this.btnmaisvelho);
            this.Controls.Add(this.txtsalario);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.gravar_fich);
            this.Controls.Add(this.inserir);
            this.Controls.Add(this.txtidade);
            this.Controls.Add(this.txtapelido);
            this.Controls.Add(this.txtnome);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.codigo);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dataGridView1);
            this.Name = "Form2";
            this.Text = "Form2";
            this.Load += new System.EventHandler(this.Form2_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button gravar_fich;
        private System.Windows.Forms.Button inserir;
        private System.Windows.Forms.TextBox txtidade;
        private System.Windows.Forms.TextBox txtapelido;
        private System.Windows.Forms.TextBox txtnome;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label codigo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtsalario;
        private System.Windows.Forms.DataGridViewTextBoxColumn Nome;
        private System.Windows.Forms.DataGridViewTextBoxColumn Altura;
        private System.Windows.Forms.DataGridViewTextBoxColumn a_nascimento;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.Button btnmaisvelho;
        private System.Windows.Forms.Button btnSortudos;
    }
}