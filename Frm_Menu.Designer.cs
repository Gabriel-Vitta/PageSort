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
            picAjuda = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)picAjuda).BeginInit();
            SuspendLayout();
            // 
            // panel_estante
            // 
            panel_estante.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            panel_estante.AutoScroll = true;
            panel_estante.BackColor = Color.Transparent;
            panel_estante.Cursor = Cursors.Hand;
            panel_estante.Location = new Point(0, 0);
            panel_estante.Name = "panel_estante";
            panel_estante.Size = new Size(914, 651);
            panel_estante.TabIndex = 0;
            // 
            // picAjuda
            // 
            picAjuda.BackColor = Color.Transparent;
            picAjuda.Image = Properties.Resources.tutorial;
            picAjuda.Location = new Point(667, 427);
            picAjuda.Name = "picAjuda";
            picAjuda.Size = new Size(265, 224);
            picAjuda.SizeMode = PictureBoxSizeMode.Zoom;
            picAjuda.TabIndex = 0;
            picAjuda.TabStop = false;
            picAjuda.Click += picAjuda_Click;
            // 
            // Frm_Menu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Zoom;
            ClientSize = new Size(914, 651);
            Controls.Add(picAjuda);
            Controls.Add(panel_estante);
            DoubleBuffered = true;
            Name = "Frm_Menu";
            Text = "Frm_Menu";
            ((System.ComponentModel.ISupportInitialize)picAjuda).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DoubleBufferedPanel panel_estante;
        private PictureBox picAjuda;
    }
}