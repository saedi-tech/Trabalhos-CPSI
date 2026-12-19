namespace aula_22_setembro
{
    partial class Formanobissexto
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
            txtAno = new TextBox();
            txtResultado = new TextBox();
            label1 = new Label();
            btnVerificar = new Button();
            SuspendLayout();
            // 
            // txtAno
            // 
            txtAno.BorderStyle = BorderStyle.FixedSingle;
            txtAno.Font = new Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAno.Location = new Point(516, 273);
            txtAno.Name = "txtAno";
            txtAno.Size = new Size(346, 57);
            txtAno.TabIndex = 0;
            // 
            // txtResultado
            // 
            txtResultado.BorderStyle = BorderStyle.FixedSingle;
            txtResultado.Font = new Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtResultado.Location = new Point(516, 406);
            txtResultado.Name = "txtResultado";
            txtResultado.Size = new Size(346, 57);
            txtResultado.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Franklin Gothic Demi", 16.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(349, 280);
            label1.Name = "label1";
            label1.Size = new Size(95, 50);
            label1.TabIndex = 2;
            label1.Text = "Ano";
            // 
            // btnVerificar
            // 
            btnVerificar.Location = new Point(316, 402);
            btnVerificar.Name = "btnVerificar";
            btnVerificar.Size = new Size(173, 72);
            btnVerificar.TabIndex = 3;
            btnVerificar.Text = "Verificar";
            btnVerificar.UseVisualStyleBackColor = true;
            btnVerificar.Click += button1_Click;
            // 
            // Formanobissexto
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1224, 794);
            Controls.Add(btnVerificar);
            Controls.Add(label1);
            Controls.Add(txtResultado);
            Controls.Add(txtAno);
            Name = "Formanobissexto";
            Text = "Formanobissexto";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtAno;
        private TextBox txtResultado;
        private Label label1;
        private Button btnVerificar;
    }
}