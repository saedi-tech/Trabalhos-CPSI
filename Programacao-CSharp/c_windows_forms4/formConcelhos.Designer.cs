namespace c_windows_forms4
{
    partial class formConcelhos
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
            btnGuardar = new Button();
            btnAlterar = new Button();
            btnInserir = new Button();
            txtNome = new TextBox();
            label2 = new Label();
            txtID = new TextBox();
            label1 = new Label();
            gridDistritos = new DataGridView();
            cbdistritos = new ComboBox();
            label3 = new Label();
            txtPop = new TextBox();
            label4 = new Label();
            txtArea = new TextBox();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)gridDistritos).BeginInit();
            SuspendLayout();
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(1172, 647);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(150, 132);
            btnGuardar.TabIndex = 23;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            // 
            // btnAlterar
            // 
            btnAlterar.Location = new Point(991, 647);
            btnAlterar.Name = "btnAlterar";
            btnAlterar.Size = new Size(150, 132);
            btnAlterar.TabIndex = 22;
            btnAlterar.Text = "Alterar";
            btnAlterar.UseVisualStyleBackColor = true;
            // 
            // btnInserir
            // 
            btnInserir.Location = new Point(808, 647);
            btnInserir.Name = "btnInserir";
            btnInserir.Size = new Size(150, 132);
            btnInserir.TabIndex = 21;
            btnInserir.Text = "Inserir";
            btnInserir.UseVisualStyleBackColor = true;
            btnInserir.Click += btnInserir_Click;
            // 
            // txtNome
            // 
            txtNome.BorderStyle = BorderStyle.FixedSingle;
            txtNome.Font = new Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNome.Location = new Point(897, 255);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(438, 57);
            txtNome.TabIndex = 20;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Franklin Gothic Medium", 16.125F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(641, 255);
            label2.Name = "label2";
            label2.Size = new Size(132, 50);
            label2.TabIndex = 19;
            label2.Text = "Nome";
            // 
            // txtID
            // 
            txtID.BorderStyle = BorderStyle.FixedSingle;
            txtID.Font = new Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtID.Location = new Point(897, 168);
            txtID.Name = "txtID";
            txtID.Size = new Size(244, 57);
            txtID.TabIndex = 18;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Franklin Gothic Medium", 16.125F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(653, 168);
            label1.Name = "label1";
            label1.Size = new Size(62, 50);
            label1.TabIndex = 17;
            label1.Text = "ID";
            // 
            // gridDistritos
            // 
            gridDistritos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridDistritos.Location = new Point(24, 70);
            gridDistritos.Name = "gridDistritos";
            gridDistritos.RowHeadersWidth = 82;
            gridDistritos.Size = new Size(549, 738);
            gridDistritos.TabIndex = 16;
            // 
            // cbdistritos
            // 
            cbdistritos.Font = new Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbdistritos.FormattingEnabled = true;
            cbdistritos.Location = new Point(897, 340);
            cbdistritos.Name = "cbdistritos";
            cbdistritos.Size = new Size(438, 58);
            cbdistritos.TabIndex = 24;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Franklin Gothic Medium", 16.125F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.Location = new Point(641, 347);
            label3.Name = "label3";
            label3.Size = new Size(178, 50);
            label3.TabIndex = 25;
            label3.Text = "Distritos";
            // 
            // txtPop
            // 
            txtPop.BorderStyle = BorderStyle.FixedSingle;
            txtPop.Font = new Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPop.Location = new Point(897, 431);
            txtPop.Name = "txtPop";
            txtPop.Size = new Size(438, 57);
            txtPop.TabIndex = 27;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Franklin Gothic Medium", 16.125F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.Location = new Point(641, 431);
            label4.Name = "label4";
            label4.Size = new Size(218, 50);
            label4.TabIndex = 26;
            label4.Text = "População";
            // 
            // txtArea
            // 
            txtArea.BorderStyle = BorderStyle.FixedSingle;
            txtArea.Font = new Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtArea.Location = new Point(897, 512);
            txtArea.Name = "txtArea";
            txtArea.Size = new Size(244, 57);
            txtArea.TabIndex = 29;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Franklin Gothic Medium", 16.125F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label5.Location = new Point(653, 512);
            label5.Name = "label5";
            label5.Size = new Size(108, 50);
            label5.TabIndex = 28;
            label5.Text = "Área";
            // 
            // formConcelhos
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1519, 1016);
            Controls.Add(txtArea);
            Controls.Add(label5);
            Controls.Add(txtPop);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(cbdistritos);
            Controls.Add(btnGuardar);
            Controls.Add(btnAlterar);
            Controls.Add(btnInserir);
            Controls.Add(txtNome);
            Controls.Add(label2);
            Controls.Add(txtID);
            Controls.Add(label1);
            Controls.Add(gridDistritos);
            Name = "formConcelhos";
            Text = "formConcelhos";
            Load += formConcelhos_Load;
            ((System.ComponentModel.ISupportInitialize)gridDistritos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnGuardar;
        private Button btnAlterar;
        private Button btnInserir;
        private TextBox txtNome;
        private Label label2;
        private TextBox txtID;
        private Label label1;
        private DataGridView gridDistritos;
        private ComboBox cbdistritos;
        private Label label3;
        private TextBox txtPop;
        private Label label4;
        private TextBox txtArea;
        private Label label5;
    }
}