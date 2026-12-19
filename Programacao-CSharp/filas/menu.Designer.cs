namespace filas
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
            this.contar_Click = new System.Windows.Forms.Button();
            this.lista = new System.Windows.Forms.Button();
            this.fila2_Click = new System.Windows.Forms.Button();
            this.filas_Click = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // contar_Click
            // 
            this.contar_Click.BackColor = System.Drawing.SystemColors.ControlLight;
            this.contar_Click.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.contar_Click.Location = new System.Drawing.Point(203, 518);
            this.contar_Click.Name = "contar_Click";
            this.contar_Click.Size = new System.Drawing.Size(219, 100);
            this.contar_Click.TabIndex = 13;
            this.contar_Click.Text = "Fila";
            this.contar_Click.UseVisualStyleBackColor = false;
            this.contar_Click.Click += new System.EventHandler(this.contar_Click_Click);
            // 
            // lista
            // 
            this.lista.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lista.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lista.Location = new System.Drawing.Point(203, 411);
            this.lista.Name = "lista";
            this.lista.Size = new System.Drawing.Size(219, 100);
            this.lista.TabIndex = 12;
            this.lista.Text = "Lista";
            this.lista.UseVisualStyleBackColor = false;
            this.lista.Click += new System.EventHandler(this.lista_Click);
            // 
            // fila2_Click
            // 
            this.fila2_Click.BackColor = System.Drawing.SystemColors.ControlLight;
            this.fila2_Click.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.fila2_Click.Location = new System.Drawing.Point(203, 300);
            this.fila2_Click.Name = "fila2_Click";
            this.fila2_Click.Size = new System.Drawing.Size(219, 100);
            this.fila2_Click.TabIndex = 11;
            this.fila2_Click.Text = "Fila 2";
            this.fila2_Click.UseVisualStyleBackColor = false;
            this.fila2_Click.Click += new System.EventHandler(this.eliminar_Click_Click);
            // 
            // filas_Click
            // 
            this.filas_Click.BackColor = System.Drawing.SystemColors.ControlLight;
            this.filas_Click.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.filas_Click.Location = new System.Drawing.Point(203, 183);
            this.filas_Click.Name = "filas_Click";
            this.filas_Click.Size = new System.Drawing.Size(219, 100);
            this.filas_Click.TabIndex = 10;
            this.filas_Click.Text = "Filas";
            this.filas_Click.UseVisualStyleBackColor = false;
            this.filas_Click.Click += new System.EventHandler(this.inserir_Click_Click);
            // 
            // menu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1087, 820);
            this.Controls.Add(this.contar_Click);
            this.Controls.Add(this.lista);
            this.Controls.Add(this.fila2_Click);
            this.Controls.Add(this.filas_Click);
            this.Name = "menu";
            this.Text = "Form2";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button contar_Click;
        private System.Windows.Forms.Button lista;
        private System.Windows.Forms.Button fila2_Click;
        private System.Windows.Forms.Button filas_Click;
    }
}