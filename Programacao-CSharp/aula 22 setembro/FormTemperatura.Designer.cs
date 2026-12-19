namespace aula_22_setembro
{
    partial class FormTemperatura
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
            groupBox1 = new GroupBox();
            radiobtndeKelvin = new RadioButton();
            radiobtndeFahre = new RadioButton();
            radiobtndeCelsius = new RadioButton();
            groupBox2 = new GroupBox();
            radiobtnparaKelvin = new RadioButton();
            radiobtnparaFahre = new RadioButton();
            radiobtnparaCelsius = new RadioButton();
            btnConverter = new Button();
            txtResultado = new TextBox();
            txtTempConv = new TextBox();
            label1 = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(radiobtndeKelvin);
            groupBox1.Controls.Add(radiobtndeFahre);
            groupBox1.Controls.Add(radiobtndeCelsius);
            groupBox1.Font = new Font("Franklin Gothic Medium Cond", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(126, 180);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(333, 306);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Converter de";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // radiobtndeKelvin
            // 
            radiobtndeKelvin.AutoSize = true;
            radiobtndeKelvin.Font = new Font("Franklin Gothic Medium", 10.875F, FontStyle.Italic);
            radiobtndeKelvin.Location = new Point(84, 198);
            radiobtndeKelvin.Name = "radiobtndeKelvin";
            radiobtndeKelvin.Size = new Size(124, 41);
            radiobtndeKelvin.TabIndex = 5;
            radiobtndeKelvin.TabStop = true;
            radiobtndeKelvin.Text = "Kelvin";
            radiobtndeKelvin.UseVisualStyleBackColor = true;
            // 
            // radiobtndeFahre
            // 
            radiobtndeFahre.AutoSize = true;
            radiobtndeFahre.Font = new Font("Franklin Gothic Medium", 10.875F, FontStyle.Italic);
            radiobtndeFahre.Location = new Point(84, 138);
            radiobtndeFahre.Name = "radiobtndeFahre";
            radiobtndeFahre.Size = new Size(182, 41);
            radiobtndeFahre.TabIndex = 4;
            radiobtndeFahre.TabStop = true;
            radiobtndeFahre.Text = "Fahrenheit";
            radiobtndeFahre.UseVisualStyleBackColor = true;
            // 
            // radiobtndeCelsius
            // 
            radiobtndeCelsius.AutoSize = true;
            radiobtndeCelsius.Font = new Font("Franklin Gothic Medium", 10.875F, FontStyle.Italic);
            radiobtndeCelsius.Location = new Point(84, 79);
            radiobtndeCelsius.Name = "radiobtndeCelsius";
            radiobtndeCelsius.Size = new Size(135, 41);
            radiobtndeCelsius.TabIndex = 3;
            radiobtndeCelsius.TabStop = true;
            radiobtndeCelsius.Text = "Celsius";
            radiobtndeCelsius.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.BackColor = SystemColors.Control;
            groupBox2.Controls.Add(radiobtnparaKelvin);
            groupBox2.Controls.Add(radiobtnparaFahre);
            groupBox2.Controls.Add(radiobtnparaCelsius);
            groupBox2.Font = new Font("Franklin Gothic Medium Cond", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(642, 180);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(333, 306);
            groupBox2.TabIndex = 6;
            groupBox2.TabStop = false;
            groupBox2.Text = "Converter para";
            groupBox2.Enter += groupBox2_Enter;
            // 
            // radiobtnparaKelvin
            // 
            radiobtnparaKelvin.AutoSize = true;
            radiobtnparaKelvin.Font = new Font("Franklin Gothic Medium", 10.875F, FontStyle.Italic);
            radiobtnparaKelvin.Location = new Point(84, 198);
            radiobtnparaKelvin.Name = "radiobtnparaKelvin";
            radiobtnparaKelvin.Size = new Size(124, 41);
            radiobtnparaKelvin.TabIndex = 5;
            radiobtnparaKelvin.TabStop = true;
            radiobtnparaKelvin.Text = "Kelvin";
            radiobtnparaKelvin.UseVisualStyleBackColor = true;
            // 
            // radiobtnparaFahre
            // 
            radiobtnparaFahre.AutoSize = true;
            radiobtnparaFahre.Font = new Font("Franklin Gothic Medium", 10.875F, FontStyle.Italic);
            radiobtnparaFahre.Location = new Point(84, 138);
            radiobtnparaFahre.Name = "radiobtnparaFahre";
            radiobtnparaFahre.Size = new Size(182, 41);
            radiobtnparaFahre.TabIndex = 4;
            radiobtnparaFahre.TabStop = true;
            radiobtnparaFahre.Text = "Fahrenheit";
            radiobtnparaFahre.UseVisualStyleBackColor = true;
            // 
            // radiobtnparaCelsius
            // 
            radiobtnparaCelsius.AutoSize = true;
            radiobtnparaCelsius.Font = new Font("Franklin Gothic Medium", 10.875F, FontStyle.Italic);
            radiobtnparaCelsius.Location = new Point(84, 79);
            radiobtnparaCelsius.Name = "radiobtnparaCelsius";
            radiobtnparaCelsius.Size = new Size(135, 41);
            radiobtnparaCelsius.TabIndex = 3;
            radiobtnparaCelsius.TabStop = true;
            radiobtnparaCelsius.Text = "Celsius";
            radiobtnparaCelsius.UseVisualStyleBackColor = true;
            // 
            // btnConverter
            // 
            btnConverter.Font = new Font("Franklin Gothic Demi", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnConverter.Location = new Point(308, 553);
            btnConverter.Name = "btnConverter";
            btnConverter.Size = new Size(159, 68);
            btnConverter.TabIndex = 7;
            btnConverter.Text = "Converter";
            btnConverter.UseVisualStyleBackColor = true;
            btnConverter.Click += btnConverter_Click;
            // 
            // txtResultado
            // 
            txtResultado.BorderStyle = BorderStyle.FixedSingle;
            txtResultado.Enabled = false;
            txtResultado.Font = new Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtResultado.Location = new Point(510, 561);
            txtResultado.Name = "txtResultado";
            txtResultado.Size = new Size(272, 57);
            txtResultado.TabIndex = 8;
            // 
            // txtTempConv
            // 
            txtTempConv.BorderStyle = BorderStyle.FixedSingle;
            txtTempConv.Enabled = false;
            txtTempConv.Font = new Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTempConv.Location = new Point(605, 72);
            txtTempConv.Name = "txtTempConv";
            txtTempConv.Size = new Size(272, 57);
            txtTempConv.TabIndex = 9;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Franklin Gothic Medium", 13.875F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(154, 79);
            label1.Name = "label1";
            label1.Size = new Size(412, 43);
            label1.TabIndex = 10;
            label1.Text = "Temperatura a converter";
            // 
            // FormTemperatura
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1112, 725);
            Controls.Add(label1);
            Controls.Add(txtTempConv);
            Controls.Add(txtResultado);
            Controls.Add(btnConverter);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "FormTemperatura";
            Text = "FormTemperatura";
            Load += FormTemperatura_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private RadioButton radiobtndeKelvin;
        private RadioButton radiobtndeFahre;
        private RadioButton radiobtndeCelsius;
        private GroupBox groupBox2;
        private RadioButton radiobtnparaKelvin;
        private RadioButton radiobtnparaFahre;
        private RadioButton radiobtnparaCelsius;
        private Button btnConverter;
        private TextBox txtResultado;
        private TextBox txtTempConv;
        private Label label1;
    }
}