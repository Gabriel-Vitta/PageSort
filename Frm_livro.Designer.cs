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
            button1 = new Button();
            lbl_nome = new Label();
            lbl_pagina = new Label();
            lbl_descricao = new Label();
            lbl_nota = new Label();
            lbl_status = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(63, 363);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 0;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // lbl_nome
            // 
            lbl_nome.AutoSize = true;
            lbl_nome.Location = new Point(166, 63);
            lbl_nome.Name = "lbl_nome";
            lbl_nome.Size = new Size(38, 15);
            lbl_nome.TabIndex = 1;
            lbl_nome.Text = "label1";
            // 
            // lbl_pagina
            // 
            lbl_pagina.AutoSize = true;
            lbl_pagina.Location = new Point(166, 95);
            lbl_pagina.Name = "lbl_pagina";
            lbl_pagina.Size = new Size(38, 15);
            lbl_pagina.TabIndex = 2;
            lbl_pagina.Text = "label2";
            // 
            // lbl_descricao
            // 
            lbl_descricao.AutoSize = true;
            lbl_descricao.Location = new Point(166, 130);
            lbl_descricao.Name = "lbl_descricao";
            lbl_descricao.Size = new Size(38, 15);
            lbl_descricao.TabIndex = 3;
            lbl_descricao.Text = "label3";
            // 
            // lbl_nota
            // 
            lbl_nota.AutoSize = true;
            lbl_nota.Location = new Point(166, 167);
            lbl_nota.Name = "lbl_nota";
            lbl_nota.Size = new Size(38, 15);
            lbl_nota.TabIndex = 4;
            lbl_nota.Text = "label4";
            // 
            // lbl_status
            // 
            lbl_status.AutoSize = true;
            lbl_status.Location = new Point(166, 200);
            lbl_status.Name = "lbl_status";
            lbl_status.Size = new Size(38, 15);
            lbl_status.TabIndex = 5;
            lbl_status.Text = "label5";
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(329, 72);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(380, 314);
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            // 
            // Frm_livro
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pictureBox1);
            Controls.Add(lbl_status);
            Controls.Add(lbl_nota);
            Controls.Add(lbl_descricao);
            Controls.Add(lbl_pagina);
            Controls.Add(lbl_nome);
            Controls.Add(button1);
            Name = "Frm_livro";
            Text = "Frm_livro";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Label lbl_nome;
        private Label lbl_pagina;
        private Label lbl_descricao;
        private Label lbl_nota;
        private Label lbl_status;
        private PictureBox pictureBox1;
    }
}