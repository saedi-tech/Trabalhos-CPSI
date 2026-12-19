namespace testemod7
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
            this.criar_pasta = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // criar_pasta
            // 
            this.criar_pasta.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.criar_pasta.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.criar_pasta.Location = new System.Drawing.Point(458, 285);
            this.criar_pasta.Name = "criar_pasta";
            this.criar_pasta.Size = new System.Drawing.Size(229, 153);
            this.criar_pasta.TabIndex = 4;
            this.criar_pasta.Text = "Criar pasta e subpasta";
            this.criar_pasta.UseVisualStyleBackColor = true;
            this.criar_pasta.Click += new System.EventHandler(this.criar_pasta_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1136, 793);
            this.Controls.Add(this.criar_pasta);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.ex1_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button criar_pasta;
    }
}

