namespace c__windowsforms_02_
{
    partial class formFormatos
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
            components = new System.ComponentModel.Container();
            label1 = new Label();
            txtNumeroint = new TextBox();
            label2 = new Label();
            label3 = new Label();
            txtNumeroreal = new TextBox();
            txtIntmaiorquezero = new TextBox();
            txtData = new TextBox();
            label4 = new Label();
            label5 = new Label();
            txtDataposterior = new TextBox();
            folderBrowserDialog1 = new FolderBrowserDialog();
            erros = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)erros).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Franklin Gothic Medium", 13.875F, FontStyle.Italic);
            label1.Location = new Point(74, 231);
            label1.Name = "label1";
            label1.Size = new Size(256, 43);
            label1.TabIndex = 0;
            label1.Text = "Número inteiro";
            // 
            // txtNumeroint
            // 
            txtNumeroint.BorderStyle = BorderStyle.FixedSingle;
            txtNumeroint.Font = new Font("Segoe UI", 16.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNumeroint.Location = new Point(749, 216);
            txtNumeroint.Name = "txtNumeroint";
            txtNumeroint.Size = new Size(332, 65);
            txtNumeroint.TabIndex = 0;
            txtNumeroint.Validating += txtNumeroint_Validating;
            txtNumeroint.Validated += txtNumeroint_Validated;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Franklin Gothic Medium", 13.875F, FontStyle.Italic);
            label2.Location = new Point(74, 367);
            label2.Name = "label2";
            label2.Size = new Size(216, 43);
            label2.TabIndex = 2;
            label2.Text = "Número real";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Franklin Gothic Medium", 13.875F, FontStyle.Italic);
            label3.Location = new Point(74, 500);
            label3.Name = "label3";
            label3.Size = new Size(502, 43);
            label3.TabIndex = 3;
            label3.Text = "Número inteiro maior que zero";
            // 
            // txtNumeroreal
            // 
            txtNumeroreal.BorderStyle = BorderStyle.FixedSingle;
            txtNumeroreal.Font = new Font("Segoe UI", 16.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNumeroreal.Location = new Point(749, 352);
            txtNumeroreal.Name = "txtNumeroreal";
            txtNumeroreal.Size = new Size(332, 65);
            txtNumeroreal.TabIndex = 1;
            txtNumeroreal.Validating += txtNumeroreal_Validating;
            txtNumeroreal.Validated += txtNumeroreal_Validated;
            // 
            // txtIntmaiorquezero
            // 
            txtIntmaiorquezero.BorderStyle = BorderStyle.FixedSingle;
            txtIntmaiorquezero.Font = new Font("Segoe UI", 16.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtIntmaiorquezero.Location = new Point(749, 485);
            txtIntmaiorquezero.Name = "txtIntmaiorquezero";
            txtIntmaiorquezero.Size = new Size(332, 65);
            txtIntmaiorquezero.TabIndex = 2;
            txtIntmaiorquezero.Validating += txtIntmaiorquezero_Validating;
            txtIntmaiorquezero.Validated += txtIntmaiorquezero_Validated;
            // 
            // txtData
            // 
            txtData.BorderStyle = BorderStyle.FixedSingle;
            txtData.Font = new Font("Segoe UI", 16.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtData.Location = new Point(749, 617);
            txtData.Name = "txtData";
            txtData.Size = new Size(332, 65);
            txtData.TabIndex = 3;
            txtData.Validating += txtData_Validating;
            txtData.Validated += txtData_Validated;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Franklin Gothic Medium", 13.875F, FontStyle.Italic);
            label4.Location = new Point(74, 625);
            label4.Name = "label4";
            label4.Size = new Size(95, 43);
            label4.TabIndex = 7;
            label4.Text = "Data";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Franklin Gothic Medium", 13.875F, FontStyle.Italic);
            label5.Location = new Point(74, 768);
            label5.Name = "label5";
            label5.Size = new Size(479, 43);
            label5.TabIndex = 8;
            label5.Text = "Data posterior a 1/Jan/2020";
            // 
            // txtDataposterior
            // 
            txtDataposterior.BorderStyle = BorderStyle.FixedSingle;
            txtDataposterior.Font = new Font("Segoe UI", 16.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDataposterior.Location = new Point(749, 760);
            txtDataposterior.Name = "txtDataposterior";
            txtDataposterior.Size = new Size(332, 65);
            txtDataposterior.TabIndex = 4;
            txtDataposterior.Validating += txtDataposterior_Validating;
            // 
            // erros
            // 
            erros.ContainerControl = this;
            // 
            // formFormatos
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1308, 1039);
            Controls.Add(txtDataposterior);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(txtData);
            Controls.Add(txtIntmaiorquezero);
            Controls.Add(txtNumeroreal);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtNumeroint);
            Controls.Add(label1);
            Name = "formFormatos";
            Text = "formFormatos";
            ((System.ComponentModel.ISupportInitialize)erros).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtNumeroint;
        private Label label2;
        private Label label3;
        private TextBox txtNumeroreal;
        private TextBox txtIntmaiorquezero;
        private TextBox txtData;
        private Label label4;
        private Label label5;
        private TextBox txtDataposterior;
        private FolderBrowserDialog folderBrowserDialog1;
        private ErrorProvider erros;
    }
}