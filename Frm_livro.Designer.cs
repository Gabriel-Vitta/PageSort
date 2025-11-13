namespace PageSort
{
    partial class Frm_livro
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_livro));
            button1 = new Button();
            lbl_nome = new Label();
            lbl_pagina = new Label();
            lbl_descricao = new Label();
            lbl_nota = new Label();
            lbl_status = new Label();
            pictureBox1 = new PictureBox();
            bnt_edictar = new Button();
            bnt_excluir = new Button();
            lbl_exnome = new Label();
            lbl_pag = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            panel1 = new Panel();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = Color.Transparent;
            button1.BackgroundImage = (Image)resources.GetObject("button1.BackgroundImage");
            button1.BackgroundImageLayout = ImageLayout.Zoom;
            button1.Location = new Point(3, 380);
            button1.Name = "button1";
            button1.Size = new Size(98, 58);
            button1.TabIndex = 0;
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // lbl_nome
            // 
            lbl_nome.BackColor = Color.Transparent;
            lbl_nome.Location = new Point(218, 223);
            lbl_nome.Name = "lbl_nome";
            lbl_nome.Size = new Size(100, 50);
            lbl_nome.TabIndex = 1;
            lbl_nome.Text = "label1";
            lbl_nome.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lbl_pagina
            // 
            lbl_pagina.BackColor = Color.Transparent;
            lbl_pagina.Location = new Point(126, 3);
            lbl_pagina.Name = "lbl_pagina";
            lbl_pagina.Size = new Size(38, 50);
            lbl_pagina.TabIndex = 2;
            lbl_pagina.Text = "label2";
            lbl_pagina.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lbl_descricao
            // 
            lbl_descricao.BackColor = Color.Transparent;
            lbl_descricao.Location = new Point(126, 235);
            lbl_descricao.Name = "lbl_descricao";
            lbl_descricao.Size = new Size(100, 50);
            lbl_descricao.TabIndex = 3;
            lbl_descricao.Text = "label3";
            lbl_descricao.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lbl_nota
            // 
            lbl_nota.BackColor = Color.Transparent;
            lbl_nota.Location = new Point(126, 80);
            lbl_nota.Name = "lbl_nota";
            lbl_nota.Size = new Size(100, 50);
            lbl_nota.TabIndex = 4;
            lbl_nota.Text = "label4";
            lbl_nota.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lbl_status
            // 
            lbl_status.BackColor = Color.Transparent;
            lbl_status.Location = new Point(126, 157);
            lbl_status.Name = "lbl_status";
            lbl_status.Size = new Size(100, 50);
            lbl_status.TabIndex = 5;
            lbl_status.Text = "label5";
            lbl_status.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Location = new Point(130, 65);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(175, 128);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            // 
            // bnt_edictar
            // 
            bnt_edictar.BackColor = Color.Transparent;
            bnt_edictar.BackgroundImage = (Image)resources.GetObject("bnt_edictar.BackgroundImage");
            bnt_edictar.BackgroundImageLayout = ImageLayout.Zoom;
            bnt_edictar.Location = new Point(246, 1);
            bnt_edictar.Name = "bnt_edictar";
            bnt_edictar.Size = new Size(60, 55);
            bnt_edictar.TabIndex = 7;
            bnt_edictar.UseVisualStyleBackColor = false;
            bnt_edictar.Click += button2_Click;
            // 
            // bnt_excluir
            // 
            bnt_excluir.BackColor = Color.Transparent;
            bnt_excluir.BackgroundImage = (Image)resources.GetObject("bnt_excluir.BackgroundImage");
            bnt_excluir.BackgroundImageLayout = ImageLayout.Zoom;
            bnt_excluir.Location = new Point(246, 58);
            bnt_excluir.Name = "bnt_excluir";
            bnt_excluir.Size = new Size(60, 55);
            bnt_excluir.TabIndex = 8;
            bnt_excluir.UseVisualStyleBackColor = false;
            bnt_excluir.Click += button3_Click;
            // 
            // lbl_exnome
            // 
            lbl_exnome.Location = new Point(72, 223);
            lbl_exnome.Name = "lbl_exnome";
            lbl_exnome.Size = new Size(100, 50);
            lbl_exnome.TabIndex = 9;
            lbl_exnome.Text = "Nome:";
            lbl_exnome.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lbl_pag
            // 
            lbl_pag.BackColor = SystemColors.MenuBar;
            lbl_pag.Location = new Point(3, 0);
            lbl_pag.Name = "lbl_pag";
            lbl_pag.Size = new Size(100, 50);
            lbl_pag.TabIndex = 10;
            lbl_pag.Text = "Pagina:";
            lbl_pag.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            label1.BackColor = SystemColors.MenuBar;
            label1.Location = new Point(0, 231);
            label1.Name = "label1";
            label1.Size = new Size(100, 50);
            label1.TabIndex = 11;
            label1.Text = "Descrição:";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.BackColor = SystemColors.MenuBar;
            label2.Location = new Point(3, 80);
            label2.Name = "label2";
            label2.Size = new Size(100, 50);
            label2.TabIndex = 12;
            label2.Text = "Nota:";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            label3.BackColor = SystemColors.MenuBar;
            label3.Location = new Point(0, 157);
            label3.Name = "label3";
            label3.Size = new Size(100, 50);
            label3.TabIndex = 13;
            label3.Text = "Status:";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ButtonHighlight;
            panel1.Controls.Add(lbl_pag);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(lbl_pagina);
            panel1.Controls.Add(lbl_nota);
            panel1.Controls.Add(lbl_status);
            panel1.Controls.Add(bnt_excluir);
            panel1.Controls.Add(lbl_descricao);
            panel1.Controls.Add(bnt_edictar);
            panel1.Location = new Point(408, 53);
            panel1.Name = "panel1";
            panel1.Size = new Size(306, 285);
            panel1.TabIndex = 14;
            // 
            // Frm_livro
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(781, 475);
            Controls.Add(panel1);
            Controls.Add(lbl_exnome);
            Controls.Add(pictureBox1);
            Controls.Add(lbl_nome);
            Controls.Add(button1);
            DoubleBuffered = true;
            Name = "Frm_livro";
            Text = "Frm_livro";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Button button1;
        private Label lbl_nome;
        private Label lbl_pagina;
        private Label lbl_descricao;
        private Label lbl_nota;
        private Label lbl_status;
        private PictureBox pictureBox1;
        private Button bnt_edictar;
        private Button bnt_excluir;
        private Label lbl_exnome;
        private Label lbl_pag;
        private Label label1;
        private Label label2;
        private Label label3;
        private Panel panel1;
    }
}