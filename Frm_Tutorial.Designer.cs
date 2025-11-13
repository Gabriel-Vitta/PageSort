namespace PageSort
{
    partial class Frm_Tutorial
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_Tutorial));
            btnFechar = new Button();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox4 = new PictureBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            pictureBox5 = new PictureBox();
            label6 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            SuspendLayout();
            // 
            // btnFechar
            // 
            btnFechar.BackgroundImageLayout = ImageLayout.None;
            btnFechar.Location = new Point(687, 526);
            btnFechar.Name = "btnFechar";
            btnFechar.Size = new Size(86, 23);
            btnFechar.TabIndex = 1;
            btnFechar.Text = "Ok";
            btnFechar.UseVisualStyleBackColor = true;
            btnFechar.Click += btnFechar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(119, 44);
            label1.Name = "label1";
            label1.Size = new Size(370, 30);
            label1.TabIndex = 2;
            label1.Text = "O símbolo de lixeira serve para excluir o livro da sua lista. \r\nAo clicar nele, o livro será removido permanentemente do aplicativo.";
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = Properties.Resources.lixo;
            pictureBox1.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(26, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(65, 89);
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.BackgroundImage = Properties.Resources.caneta;
            pictureBox2.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox2.Image = Properties.Resources.caneta;
            pictureBox2.Location = new Point(26, 119);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(62, 81);
            pictureBox2.TabIndex = 4;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.BackgroundImage = Properties.Resources.adicionar;
            pictureBox3.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox3.Location = new Point(27, 227);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(61, 71);
            pictureBox3.TabIndex = 5;
            pictureBox3.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.BackgroundImage = Properties.Resources.livro;
            pictureBox4.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox4.Location = new Point(26, 332);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(61, 70);
            pictureBox4.TabIndex = 6;
            pictureBox4.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(119, 142);
            label2.Name = "label2";
            label2.Size = new Size(455, 30);
            label2.TabIndex = 7;
            label2.Text = "O símbolo de pena permite editar as informações do livro. Ao clicar nele, \r\nvocê poderá alterar dados como título, página, notas ou outros detalhes cadastrados.";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(119, 248);
            label3.Name = "label3";
            label3.Size = new Size(438, 30);
            label3.TabIndex = 8;
            label3.Text = "O símbolo de adição serve para adicionar um novo livro à sua lista. Ao clicar nele, \r\nvocê poderá cadastrar as informações do livro que deseja incluir.";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(119, 341);
            label4.Name = "label4";
            label4.Size = new Size(559, 45);
            label4.TabIndex = 9;
            label4.Text = resources.GetString("label4.Text");
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(661, 332);
            label5.Name = "label5";
            label5.Size = new Size(0, 15);
            label5.TabIndex = 10;
            // 
            // pictureBox5
            // 
            pictureBox5.BackColor = Color.Transparent;
            pictureBox5.BackgroundImage = Properties.Resources.recupera;
            pictureBox5.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox5.Location = new Point(26, 426);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(61, 84);
            pictureBox5.TabIndex = 11;
            pictureBox5.TabStop = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(119, 445);
            label6.Name = "label6";
            label6.Size = new Size(391, 45);
            label6.TabIndex = 12;
            label6.Text = "Esse botão serve para recuperar livros que foram excluídos. \r\nAo clicar nele, basta selecionar o livro desejado e confirmar a restauração\r\n para que ele volte à sua lista principal.";
            // 
            // Frm_Tutorial
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 561);
            Controls.Add(label6);
            Controls.Add(pictureBox5);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(pictureBox4);
            Controls.Add(pictureBox3);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Controls.Add(label1);
            Controls.Add(btnFechar);
            Name = "Frm_Tutorial";
            Text = "Frm_Tutorial";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnFechar;
        private Label label1;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private PictureBox pictureBox4;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private PictureBox pictureBox5;
        private Label label6;
    }
}