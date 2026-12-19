namespace c__windowsforms_02_
{
    partial class formPrincipal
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
            menuStrip1 = new MenuStrip();
            formuláriosToolStripMenuItem = new ToolStripMenuItem();
            formatosToolStripMenuItem = new ToolStripMenuItem();
            sairToolStripMenuItem = new ToolStripMenuItem();
            validaçõesToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(32, 32);
            menuStrip1.Items.AddRange(new ToolStripItem[] { formuláriosToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(961, 42);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // formuláriosToolStripMenuItem
            // 
            formuláriosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { formatosToolStripMenuItem, validaçõesToolStripMenuItem, sairToolStripMenuItem });
            formuláriosToolStripMenuItem.Name = "formuláriosToolStripMenuItem";
            formuláriosToolStripMenuItem.Size = new Size(159, 38);
            formuláriosToolStripMenuItem.Text = "Formulários";
            // 
            // formatosToolStripMenuItem
            // 
            formatosToolStripMenuItem.Name = "formatosToolStripMenuItem";
            formatosToolStripMenuItem.Size = new Size(359, 44);
            formatosToolStripMenuItem.Text = "Formatos";
            formatosToolStripMenuItem.Click += formatosToolStripMenuItem_Click;
            // 
            // sairToolStripMenuItem
            // 
            sairToolStripMenuItem.Name = "sairToolStripMenuItem";
            sairToolStripMenuItem.Size = new Size(359, 44);
            sairToolStripMenuItem.Text = "Sair";
            sairToolStripMenuItem.Click += sairToolStripMenuItem_Click;
            // 
            // validaçõesToolStripMenuItem
            // 
            validaçõesToolStripMenuItem.Name = "validaçõesToolStripMenuItem";
            validaçõesToolStripMenuItem.Size = new Size(359, 44);
            validaçõesToolStripMenuItem.Text = "Validacoes";
            validaçõesToolStripMenuItem.Click += validaçõesToolStripMenuItem_Click;
            // 
            // formPrincipal
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(961, 671);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "formPrincipal";
            Text = "formPrincipal";
            WindowState = FormWindowState.Maximized;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem formuláriosToolStripMenuItem;
        private ToolStripMenuItem formatosToolStripMenuItem;
        private ToolStripMenuItem sairToolStripMenuItem;
        private ToolStripMenuItem validaçõesToolStripMenuItem;
    }
}