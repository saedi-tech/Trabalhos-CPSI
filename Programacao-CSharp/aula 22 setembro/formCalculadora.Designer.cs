namespace aula_22_setembro
{
    partial class formCalculadora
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
            txtValor1 = new TextBox();
            txtValor2 = new TextBox();
            label1 = new Label();
            label2 = new Label();
            txtResultado = new TextBox();
            btnSoma = new Button();
            btnDivisao = new Button();
            btnMultiplicacao = new Button();
            btnSubtracao = new Button();
            SuspendLayout();
            // 
            // txtValor1
            // 
            txtValor1.BorderStyle = BorderStyle.FixedSingle;
            txtValor1.Font = new Font("Segoe UI", 18F);
            txtValor1.Location = new Point(271, 221);
            txtValor1.Name = "txtValor1";
            txtValor1.Size = new Size(261, 71);
            txtValor1.TabIndex = 0;
            // 
            // txtValor2
            // 
            txtValor2.BorderStyle = BorderStyle.FixedSingle;
            txtValor2.Font = new Font("Segoe UI", 18F);
            txtValor2.Location = new Point(847, 221);
            txtValor2.Name = "txtValor2";
            txtValor2.Size = new Size(261, 71);
            txtValor2.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Franklin Gothic Demi", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(113, 231);
            label1.Name = "label1";
            label1.Size = new Size(134, 43);
            label1.TabIndex = 2;
            label1.Text = "Valor 1";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Franklin Gothic Demi", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(665, 231);
            label2.Name = "label2";
            label2.Size = new Size(134, 43);
            label2.TabIndex = 3;
            label2.Text = "Valor 2";
            // 
            // txtResultado
            // 
            txtResultado.BorderStyle = BorderStyle.FixedSingle;
            txtResultado.Font = new Font("Segoe UI", 18F);
            txtResultado.Location = new Point(446, 425);
            txtResultado.Name = "txtResultado";
            txtResultado.Size = new Size(407, 71);
            txtResultado.TabIndex = 4;
            // 
            // btnSoma
            // 
            btnSoma.FlatStyle = FlatStyle.Flat;
            btnSoma.Font = new Font("Franklin Gothic Demi", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSoma.Image = Properties.Resources.plus;
            btnSoma.Location = new Point(233, 585);
            btnSoma.Name = "btnSoma";
            btnSoma.Size = new Size(150, 132);
            btnSoma.TabIndex = 5;
            btnSoma.UseVisualStyleBackColor = true;
            btnSoma.Click += btnSoma_Click;
            // 
            // btnDivisao
            // 
            btnDivisao.FlatStyle = FlatStyle.Popup;
            btnDivisao.Font = new Font("Franklin Gothic Demi", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDivisao.Image = Properties.Resources.division;
            btnDivisao.Location = new Point(648, 585);
            btnDivisao.Name = "btnDivisao";
            btnDivisao.Size = new Size(150, 132);
            btnDivisao.TabIndex = 6;
            btnDivisao.UseVisualStyleBackColor = true;
            btnDivisao.Click += btnDivisao_Click;
            // 
            // btnMultiplicacao
            // 
            btnMultiplicacao.FlatStyle = FlatStyle.Flat;
            btnMultiplicacao.Font = new Font("Franklin Gothic Demi", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnMultiplicacao.Image = Properties.Resources.multiply;
            btnMultiplicacao.Location = new Point(445, 585);
            btnMultiplicacao.Name = "btnMultiplicacao";
            btnMultiplicacao.Size = new Size(166, 132);
            btnMultiplicacao.TabIndex = 7;
            btnMultiplicacao.UseVisualStyleBackColor = true;
            btnMultiplicacao.Click += btnMultiplicacao_Click;
            // 
            // btnSubtracao
            // 
            btnSubtracao.FlatStyle = FlatStyle.Flat;
            btnSubtracao.Font = new Font("Franklin Gothic Demi", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSubtracao.Image = Properties.Resources.minus;
            btnSubtracao.Location = new Point(846, 585);
            btnSubtracao.Name = "btnSubtracao";
            btnSubtracao.Size = new Size(150, 132);
            btnSubtracao.TabIndex = 8;
            btnSubtracao.UseVisualStyleBackColor = true;
            btnSubtracao.Click += btnSubtracao_Click;
            // 
            // formCalculadora
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1308, 842);
            Controls.Add(btnSubtracao);
            Controls.Add(btnMultiplicacao);
            Controls.Add(btnDivisao);
            Controls.Add(btnSoma);
            Controls.Add(txtResultado);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtValor2);
            Controls.Add(txtValor1);
            Name = "formCalculadora";
            Text = "formCalculadora";
            WindowState = FormWindowState.Maximized;
            Load += formCalculadora_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtValor1;
        private TextBox txtValor2;
        private Label label1;
        private Label label2;
        private TextBox txtResultado;
        private Button btnSoma;
        private Button btnDivisao;
        private Button btnMultiplicacao;
        private Button btnSubtracao;
    }
}