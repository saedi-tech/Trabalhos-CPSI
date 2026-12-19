namespace mod_7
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
            this.criar_subpasta = new System.Windows.Forms.Button();
            this.criar_ficheiro = new System.Windows.Forms.Button();
            this.criar_pasta = new System.Windows.Forms.Button();
            this.ficheiroexiste = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // criar_subpasta
            // 
            this.criar_subpasta.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.criar_subpasta.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.criar_subpasta.Location = new System.Drawing.Point(287, 250);
            this.criar_subpasta.Name = "criar_subpasta";
            this.criar_subpasta.Size = new System.Drawing.Size(220, 95);
            this.criar_subpasta.TabIndex = 0;
            this.criar_subpasta.Text = "Criar subpasta";
            this.criar_subpasta.UseVisualStyleBackColor = true;
            this.criar_subpasta.Click += new System.EventHandler(this.button1_Click);
            // 
            // criar_ficheiro
            // 
            this.criar_ficheiro.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.criar_ficheiro.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.criar_ficheiro.Location = new System.Drawing.Point(287, 397);
            this.criar_ficheiro.Name = "criar_ficheiro";
            this.criar_ficheiro.Size = new System.Drawing.Size(220, 91);
            this.criar_ficheiro.TabIndex = 1;
            this.criar_ficheiro.Text = "Criar ficheiro";
            this.criar_ficheiro.UseVisualStyleBackColor = true;
            this.criar_ficheiro.Click += new System.EventHandler(this.button2_Click);
            // 
            // criar_pasta
            // 
            this.criar_pasta.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.criar_pasta.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.criar_pasta.Location = new System.Drawing.Point(287, 122);
            this.criar_pasta.Name = "criar_pasta";
            this.criar_pasta.Size = new System.Drawing.Size(220, 95);
            this.criar_pasta.TabIndex = 2;
            this.criar_pasta.Text = "Criar pasta";
            this.criar_pasta.UseVisualStyleBackColor = true;
            this.criar_pasta.Click += new System.EventHandler(this.criar_pasta_Click);
            // 
            // ficheiroexiste
            // 
            this.ficheiroexiste.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ficheiroexiste.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ficheiroexiste.Location = new System.Drawing.Point(586, 122);
            this.ficheiroexiste.Name = "ficheiroexiste";
            this.ficheiroexiste.Size = new System.Drawing.Size(220, 95);
            this.ficheiroexiste.TabIndex = 3;
            this.ficheiroexiste.Text = "Ver se ficheiro existe";
            this.ficheiroexiste.UseVisualStyleBackColor = true;
            this.ficheiroexiste.Click += new System.EventHandler(this.ficheiroexiste_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1135, 703);
            this.Controls.Add(this.ficheiroexiste);
            this.Controls.Add(this.criar_pasta);
            this.Controls.Add(this.criar_ficheiro);
            this.Controls.Add(this.criar_subpasta);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button criar_subpasta;
        private System.Windows.Forms.Button criar_ficheiro;
        private System.Windows.Forms.Button criar_pasta;
        private System.Windows.Forms.Button ficheiroexiste;
    }
}

