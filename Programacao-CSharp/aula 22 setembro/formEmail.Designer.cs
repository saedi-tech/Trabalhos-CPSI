namespace aula_22_setembro
{
    partial class formEmail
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
            txtNome = new TextBox();
            label1 = new Label();
            btnVer = new Button();
            label2 = new Label();
            label_nome = new Label();
            label3 = new Label();
            label4 = new Label();
            label_email1 = new Label();
            label_email2 = new Label();
            btnApagar = new Button();
            SuspendLayout();
            // 
            // txtNome
            // 
            txtNome.BorderStyle = BorderStyle.FixedSingle;
            txtNome.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNome.Location = new Point(558, 180);
            txtNome.Margin = new Padding(4);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(594, 50);
            txtNome.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Franklin Gothic Medium", 16.125F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(213, 180);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(317, 50);
            label1.TabIndex = 1;
            label1.Text = "Nome completo";
            // 
            // btnVer
            // 
            btnVer.Location = new Point(619, 256);
            btnVer.Name = "btnVer";
            btnVer.Size = new Size(150, 69);
            btnVer.TabIndex = 2;
            btnVer.Text = "Ver";
            btnVer.UseVisualStyleBackColor = true;
            btnVer.Click += btnVer_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Franklin Gothic Medium", 16.125F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(213, 411);
            label2.Name = "label2";
            label2.Size = new Size(142, 50);
            label2.TabIndex = 3;
            label2.Text = "Nome:";
            // 
            // label_nome
            // 
            label_nome.AutoSize = true;
            label_nome.Font = new Font("Franklin Gothic Medium", 16.125F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label_nome.Location = new Point(435, 411);
            label_nome.Name = "label_nome";
            label_nome.Size = new Size(239, 50);
            label_nome.TabIndex = 4;
            label_nome.Text = "label_nome";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Franklin Gothic Medium", 16.125F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.Location = new Point(213, 516);
            label3.Name = "label3";
            label3.Size = new Size(162, 50);
            label3.TabIndex = 5;
            label3.Text = "Email1:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Franklin Gothic Medium", 16.125F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.Location = new Point(213, 611);
            label4.Name = "label4";
            label4.Size = new Size(162, 50);
            label4.TabIndex = 6;
            label4.Text = "Email2:";
            // 
            // label_email1
            // 
            label_email1.AutoSize = true;
            label_email1.Font = new Font("Franklin Gothic Medium", 16.125F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label_email1.Location = new Point(435, 516);
            label_email1.Name = "label_email1";
            label_email1.Size = new Size(263, 50);
            label_email1.TabIndex = 7;
            label_email1.Text = "label_email1";
            // 
            // label_email2
            // 
            label_email2.AutoSize = true;
            label_email2.Font = new Font("Franklin Gothic Medium", 16.125F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label_email2.Location = new Point(435, 611);
            label_email2.Name = "label_email2";
            label_email2.Size = new Size(263, 50);
            label_email2.TabIndex = 8;
            label_email2.Text = "label_email2";
            // 
            // btnApagar
            // 
            btnApagar.Location = new Point(848, 256);
            btnApagar.Name = "btnApagar";
            btnApagar.Size = new Size(150, 69);
            btnApagar.TabIndex = 9;
            btnApagar.Text = "Apagar";
            btnApagar.UseVisualStyleBackColor = true;
            btnApagar.Click += btnApagar_Click;
            // 
            // formEmail
            // 
            AutoScaleDimensions = new SizeF(16F, 40F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1463, 948);
            Controls.Add(btnApagar);
            Controls.Add(label_email2);
            Controls.Add(label_email1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label_nome);
            Controls.Add(label2);
            Controls.Add(btnVer);
            Controls.Add(label1);
            Controls.Add(txtNome);
            Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "formEmail";
            Text = "formEmail";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNome;
        private Label label1;
        private Button btnVer;
        private Label label2;
        private Label label_nome;
        private Label label3;
        private Label label4;
        private Label label_email1;
        private Label label_email2;
        private Button btnApagar;
    }
}