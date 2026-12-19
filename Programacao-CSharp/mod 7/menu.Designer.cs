namespace mod_7
{
    partial class menu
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
            this.Form2 = new System.Windows.Forms.Button();
            this.form1 = new System.Windows.Forms.Button();
            this.criar_subpasta = new System.Windows.Forms.Button();
            this.criar_ficheiro = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Form2
            // 
            this.Form2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Form2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Form2.Location = new System.Drawing.Point(510, 135);
            this.Form2.Name = "Form2";
            this.Form2.Size = new System.Drawing.Size(220, 95);
            this.Form2.TabIndex = 7;
            this.Form2.Text = "Form 2";
            this.Form2.UseVisualStyleBackColor = true;
            this.Form2.Click += new System.EventHandler(this.Form2_Click);
            // 
            // form1
            // 
            this.form1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.form1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.form1.Location = new System.Drawing.Point(211, 135);
            this.form1.Name = "form1";
            this.form1.Size = new System.Drawing.Size(220, 95);
            this.form1.TabIndex = 6;
            this.form1.Text = "Form 1";
            this.form1.UseVisualStyleBackColor = true;
            this.form1.Click += new System.EventHandler(this.form1_Click);
            // 
            // criar_subpasta
            // 
            this.criar_subpasta.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.criar_subpasta.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.criar_subpasta.Location = new System.Drawing.Point(211, 263);
            this.criar_subpasta.Name = "criar_subpasta";
            this.criar_subpasta.Size = new System.Drawing.Size(220, 95);
            this.criar_subpasta.TabIndex = 4;
            this.criar_subpasta.Text = "Alunos";
            this.criar_subpasta.UseVisualStyleBackColor = true;
            this.criar_subpasta.Click += new System.EventHandler(this.criar_subpasta_Click);
            // 
            // criar_ficheiro
            // 
            this.criar_ficheiro.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.criar_ficheiro.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.criar_ficheiro.Location = new System.Drawing.Point(510, 265);
            this.criar_ficheiro.Name = "criar_ficheiro";
            this.criar_ficheiro.Size = new System.Drawing.Size(220, 91);
            this.criar_ficheiro.TabIndex = 5;
            this.criar_ficheiro.Text = "Criar ficheiro";
            this.criar_ficheiro.UseVisualStyleBackColor = true;
            // 
            // menu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(940, 637);
            this.Controls.Add(this.Form2);
            this.Controls.Add(this.form1);
            this.Controls.Add(this.criar_ficheiro);
            this.Controls.Add(this.criar_subpasta);
            this.Name = "menu";
            this.Text = "menu";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button Form2;
        private System.Windows.Forms.Button form1;
        private System.Windows.Forms.Button criar_subpasta;
        private System.Windows.Forms.Button criar_ficheiro;
    }
}