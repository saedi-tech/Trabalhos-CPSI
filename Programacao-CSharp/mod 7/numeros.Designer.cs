namespace mod_7
{
    partial class numeros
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
            this.criar_ficheiro = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // criar_ficheiro
            // 
            this.criar_ficheiro.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.criar_ficheiro.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.criar_ficheiro.Location = new System.Drawing.Point(412, 333);
            this.criar_ficheiro.Name = "criar_ficheiro";
            this.criar_ficheiro.Size = new System.Drawing.Size(220, 91);
            this.criar_ficheiro.TabIndex = 2;
            this.criar_ficheiro.Text = "Criar ficheiro";
            this.criar_ficheiro.UseVisualStyleBackColor = true;
            this.criar_ficheiro.Click += new System.EventHandler(this.criar_ficheiro_Click);
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1067, 795);
            this.Controls.Add(this.criar_ficheiro);
            this.Name = "Form2";
            this.Text = "Form2";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button criar_ficheiro;
    }
}