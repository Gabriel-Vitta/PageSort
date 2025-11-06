namespace PageSort
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            checkBox1 = new CheckBox();
            pictureBox1 = new PictureBox();
            cbox_status = new ComboBox();
            txt_image = new TextBox();
            txt_desc = new TextBox();
            txt_pagina = new TextBox();
            txt_nome = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            bnt_enviar = new Button();
            label1 = new Label();
            button1 = new Button();
            button2 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(244, 103);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(96, 19);
            checkBox1.TabIndex = 39;
            checkBox1.Text = "Não comecei";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(389, 83);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(276, 288);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 38;
            pictureBox1.TabStop = false;
            // 
            // cbox_status
            // 
            cbox_status.FormattingEnabled = true;
            cbox_status.Items.AddRange(new object[] { "Cancelado", "Hiato", "Interessado", "Lendo", "Semanais", "Finalizado" });
            cbox_status.Location = new Point(126, 203);
            cbox_status.Name = "cbox_status";
            cbox_status.Size = new Size(121, 23);
            cbox_status.TabIndex = 37;
            // 
            // txt_image
            // 
            txt_image.Location = new Point(389, 46);
            txt_image.Name = "txt_image";
            txt_image.Size = new Size(276, 23);
            txt_image.TabIndex = 36;
            // 
            // txt_desc
            // 
            txt_desc.Location = new Point(148, 153);
            txt_desc.Name = "txt_desc";
            txt_desc.Size = new Size(100, 23);
            txt_desc.TabIndex = 35;
            // 
            // txt_pagina
            // 
            txt_pagina.Location = new Point(120, 99);
            txt_pagina.Name = "txt_pagina";
            txt_pagina.Size = new Size(100, 23);
            txt_pagina.TabIndex = 34;
            // 
            // txt_nome
            // 
            txt_nome.Location = new Point(99, 40);
            txt_nome.Name = "txt_nome";
            txt_nome.Size = new Size(100, 23);
            txt_nome.TabIndex = 33;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 13F);
            label5.Location = new Point(32, 142);
            label5.Name = "label5";
            label5.Size = new Size(92, 25);
            label5.TabIndex = 32;
            label5.Text = "Descrição:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 13F);
            label4.Location = new Point(301, 46);
            label4.Name = "label4";
            label4.Size = new Size(82, 25);
            label4.TabIndex = 31;
            label4.Text = "Imagem:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 13F);
            label3.Location = new Point(32, 199);
            label3.Name = "label3";
            label3.Size = new Size(64, 25);
            label3.TabIndex = 30;
            label3.Text = "Status:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13F);
            label2.Location = new Point(32, 96);
            label2.Name = "label2";
            label2.Size = new Size(68, 25);
            label2.TabIndex = 29;
            label2.Text = "Página:";
            // 
            // bnt_enviar
            // 
            bnt_enviar.Location = new Point(36, 320);
            bnt_enviar.Name = "bnt_enviar";
            bnt_enviar.Size = new Size(123, 36);
            bnt_enviar.TabIndex = 28;
            bnt_enviar.Text = "Cadastrar";
            bnt_enviar.UseVisualStyleBackColor = true;
            bnt_enviar.Click += bnt_enviar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13F);
            label1.Location = new Point(32, 37);
            label1.Name = "label1";
            label1.Size = new Size(65, 25);
            label1.TabIndex = 27;
            label1.Text = "Nome:";
            // 
            // button1
            // 
            button1.Location = new Point(679, 45);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 40;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(279, 353);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 41;
            button2.Text = "button2";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click_1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(checkBox1);
            Controls.Add(pictureBox1);
            Controls.Add(cbox_status);
            Controls.Add(txt_image);
            Controls.Add(txt_desc);
            Controls.Add(txt_pagina);
            Controls.Add(txt_nome);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(bnt_enviar);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox checkBox1;
        private PictureBox pictureBox1;
        private ComboBox cbox_status;
        private TextBox txt_image;
        private TextBox txt_desc;
        private TextBox txt_pagina;
        private TextBox txt_nome;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Button bnt_enviar;
        private Label label1;
        private Button button1;
        private Button button2;
    }
}
