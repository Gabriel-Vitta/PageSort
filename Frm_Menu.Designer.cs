namespace PageSort
{
    partial class Frm_Menu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_Menu));
            panel_estante = new DoubleBufferedPanel();
            SuspendLayout();
            // 
            // panel_estante
            // 
            panel_estante.AutoScroll = true;
            panel_estante.BackColor = Color.Transparent;
            panel_estante.Dock = DockStyle.Fill;
            panel_estante.Location = new Point(0, 0);
            panel_estante.Name = "panel_estante";
            panel_estante.Size = new Size(914, 651);
            panel_estante.TabIndex = 0;
            // 
            // Frm_Menu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Zoom;
            ClientSize = new Size(914, 651);
            Controls.Add(panel_estante);
            DoubleBuffered = true;
            Name = "Frm_Menu";
            Text = "Frm_Menu";
            ResumeLayout(false);
        }

        #endregion

        private DoubleBufferedPanel panel_estante;
    }
}