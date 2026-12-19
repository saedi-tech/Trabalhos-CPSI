namespace aula_22_setembro
{
    partial class formTabuada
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
            numericUpDown1 = new NumericUpDown();
            btnCalcular = new Button();
            btnLimpar = new Button();
            label_tabuada = new Label();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            SuspendLayout();
            // 
            // numericUpDown1
            // 
            numericUpDown1.Font = new Font("Segoe UI", 16.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            numericUpDown1.Location = new Point(156, 102);
            numericUpDown1.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numericUpDown1.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(240, 65);
            numericUpDown1.TabIndex = 0;
            numericUpDown1.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnCalcular
            // 
            btnCalcular.Location = new Point(179, 191);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(187, 71);
            btnCalcular.TabIndex = 1;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = true;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // btnLimpar
            // 
            btnLimpar.Location = new Point(179, 705);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(187, 75);
            btnLimpar.TabIndex = 2;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = true;
            btnLimpar.Click += btnLimpar_Click;
            // 
            // label_tabuada
            // 
            label_tabuada.Font = new Font("Segoe UI", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label_tabuada.Location = new Point(156, 281);
            label_tabuada.Name = "label_tabuada";
            label_tabuada.Size = new Size(245, 404);
            label_tabuada.TabIndex = 3;
            label_tabuada.Click += label1_Click;
            // 
            // formTabuada
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(567, 857);
            Controls.Add(label_tabuada);
            Controls.Add(btnLimpar);
            Controls.Add(btnCalcular);
            Controls.Add(numericUpDown1);
            Name = "formTabuada";
            Text = "formTabuada";
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private NumericUpDown numericUpDown1;
        private Button btnCalcular;
        private Button btnLimpar;
        private Label label_tabuada;
    }
}