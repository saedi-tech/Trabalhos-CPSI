namespace c_windows_forms4
{
    partial class formDistritos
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
            btnGuardar = new Button();
            btnAlterar = new Button();
            btnInserir = new Button();
            txtNome = new TextBox();
            label2 = new Label();
            txtID = new TextBox();
            label1 = new Label();
            gridDistritos = new DataGridView();
            erros = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)gridDistritos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)erros).BeginInit();
            SuspendLayout();
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(1134, 474);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(150, 132);
            btnGuardar.TabIndex = 15;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnAlterar
            // 
            btnAlterar.Location = new Point(953, 474);
            btnAlterar.Name = "btnAlterar";
            btnAlterar.Size = new Size(150, 132);
            btnAlterar.TabIndex = 14;
            btnAlterar.Text = "Alterar";
            btnAlterar.UseVisualStyleBackColor = true;
            // 
            // btnInserir
            // 
            btnInserir.Location = new Point(770, 474);
            btnInserir.Name = "btnInserir";
            btnInserir.Size = new Size(150, 132);
            btnInserir.TabIndex = 13;
            btnInserir.Text = "Inserir";
            btnInserir.UseVisualStyleBackColor = true;
            btnInserir.Click += btnInserir_Click;
            // 
            // txtNome
            // 
            txtNome.BorderStyle = BorderStyle.FixedSingle;
            txtNome.Font = new Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNome.Location = new Point(859, 329);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(438, 57);
            txtNome.TabIndex = 12;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Franklin Gothic Medium", 16.125F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(693, 330);
            label2.Name = "label2";
            label2.Size = new Size(132, 50);
            label2.TabIndex = 11;
            label2.Text = "Nome";
            // 
            // txtID
            // 
            txtID.BorderStyle = BorderStyle.FixedSingle;
            txtID.Font = new Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtID.Location = new Point(859, 183);
            txtID.Name = "txtID";
            txtID.Size = new Size(244, 57);
            txtID.TabIndex = 10;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Franklin Gothic Medium", 16.125F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(693, 184);
            label1.Name = "label1";
            label1.Size = new Size(62, 50);
            label1.TabIndex = 9;
            label1.Text = "ID";
            // 
            // gridDistritos
            // 
            gridDistritos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridDistritos.Location = new Point(83, 85);
            gridDistritos.Name = "gridDistritos";
            gridDistritos.RowHeadersWidth = 82;
            gridDistritos.Size = new Size(480, 738);
            gridDistritos.TabIndex = 8;
            gridDistritos.CellContentClick += gridDistritos_CellContentClick;
            // 
            // erros
            // 
            erros.ContainerControl = this;
            // 
            // formDistritos
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1421, 969);
            Controls.Add(btnGuardar);
            Controls.Add(btnAlterar);
            Controls.Add(btnInserir);
            Controls.Add(txtNome);
            Controls.Add(label2);
            Controls.Add(txtID);
            Controls.Add(label1);
            Controls.Add(gridDistritos);
            Name = "formDistritos";
            Text = "formDistritos";
            Load += formDistritos_Load;
            ((System.ComponentModel.ISupportInitialize)gridDistritos).EndInit();
            ((System.ComponentModel.ISupportInitialize)erros).EndInit();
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
        private ErrorProvider erros;
    }
}