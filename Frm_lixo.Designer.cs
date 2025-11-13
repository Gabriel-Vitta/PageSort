namespace PageSort
{
    partial class Frm_lixo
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_lixo));
            panelLixeira = new Panel();
            button2 = new Button();
            SuspendLayout();
            // 
            // panelLixeira
            // 
            panelLixeira.AutoScroll = true;
            panelLixeira.BackColor = Color.Transparent;
            panelLixeira.Dock = DockStyle.Fill;
            panelLixeira.Location = new Point(0, 0);
            panelLixeira.Name = "panelLixeira";
            panelLixeira.Size = new Size(914, 651);
            panelLixeira.TabIndex = 0;
            // 
            // button2
            // 
            button2.BackgroundImage = (Image)resources.GetObject("button2.BackgroundImage");
            button2.BackgroundImageLayout = ImageLayout.Zoom;
            button2.Location = new Point(14, 550);
            button2.Name = "button2";
            button2.Size = new Size(100, 60);
            button2.TabIndex = 42;
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // Frm_lixo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(914, 651);
            Controls.Add(button2);
            Controls.Add(panelLixeira);
            DoubleBuffered = true;
            Name = "Frm_lixo";
            Text = "Frm_lixo";
            Load += Frm_lixo_Load;
            ResumeLayout(false);
        }

        #endregion

        private Panel panelLixeira;
        private Button button2;
    }
}