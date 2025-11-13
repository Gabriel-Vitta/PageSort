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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            checkBox1 = new CheckBox();
            pictureBox1 = new PictureBox();
            cbox_status = new ComboBox();
            txt_image = new TextBox();
            txt_desc = new TextBox();
            txt_nome = new TextBox();
            bnt_enviar = new Button();
            button1 = new Button();
            button2 = new Button();
            panelForm = new Panel();
            txt_nota = new TextBox();
            numPagina = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panelForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numPagina).BeginInit();
            SuspendLayout();
            // 
            // checkBox1
            // 
            checkBox1.BackColor = SystemColors.Window;
            checkBox1.Location = new Point(157, 403);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(96, 21);
            checkBox1.TabIndex = 39;
            checkBox1.Text = "Não Iniciado";
            checkBox1.UseVisualStyleBackColor = false;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(301, 214);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(175, 160);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 38;
            pictureBox1.TabStop = false;
            // 
            // cbox_status
            // 
            cbox_status.FormattingEnabled = true;
            cbox_status.Items.AddRange(new object[] { "Cancelado", "Hiato", "Interessado", "Lendo", "Semanais", "Finalizado" });
            cbox_status.Location = new Point(107, 460);
            cbox_status.Name = "cbox_status";
            cbox_status.Size = new Size(90, 23);
            cbox_status.TabIndex = 37;
            // 
            // txt_image
            // 
            txt_image.Location = new Point(759, 12);
            txt_image.Name = "txt_image";
            txt_image.Size = new Size(400, 23);
            txt_image.TabIndex = 36;
            // 
            // txt_desc
            // 
            txt_desc.BorderStyle = BorderStyle.None;
            txt_desc.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txt_desc.Location = new Point(30, 285);
            txt_desc.Multiline = true;
            txt_desc.Name = "txt_desc";
            txt_desc.Size = new Size(250, 112);
            txt_desc.TabIndex = 35;
            // 
            // txt_nome
            // 
            txt_nome.BackColor = Color.SaddleBrown;
            txt_nome.BorderStyle = BorderStyle.None;
            txt_nome.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txt_nome.Location = new Point(30, 194);
            txt_nome.Multiline = true;
            txt_nome.Name = "txt_nome";
            txt_nome.Size = new Size(250, 27);
            txt_nome.TabIndex = 33;
            // 
            // bnt_enviar
            // 
            bnt_enviar.BackColor = Color.Firebrick;
            bnt_enviar.Location = new Point(178, 533);
            bnt_enviar.Name = "bnt_enviar";
            bnt_enviar.Size = new Size(169, 42);
            bnt_enviar.TabIndex = 28;
            bnt_enviar.Text = "Cadastrar";
            bnt_enviar.UseVisualStyleBackColor = false;
            bnt_enviar.Click += bnt_enviar_Click;
            // 
            // button1
            // 
            button1.Location = new Point(351, 404);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 40;
            button1.Text = "...";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackgroundImage = (Image)resources.GetObject("button2.BackgroundImage");
            button2.BackgroundImageLayout = ImageLayout.Zoom;
            button2.Location = new Point(14, 595);
            button2.Name = "button2";
            button2.Size = new Size(100, 60);
            button2.TabIndex = 41;
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click_1;
            // 
            // panelForm
            // 
            panelForm.BackColor = Color.Transparent;
            panelForm.Controls.Add(txt_nota);
            panelForm.Controls.Add(numPagina);
            panelForm.Controls.Add(txt_desc);
            panelForm.Controls.Add(button2);
            panelForm.Controls.Add(button1);
            panelForm.Controls.Add(bnt_enviar);
            panelForm.Controls.Add(pictureBox1);
            panelForm.Controls.Add(checkBox1);
            panelForm.Controls.Add(cbox_status);
            panelForm.Controls.Add(txt_nome);
            panelForm.Location = new Point(-2, 1);
            panelForm.Name = "panelForm";
            panelForm.Size = new Size(1038, 658);
            panelForm.TabIndex = 42;
            // 
            // txt_nota
            // 
            txt_nota.BorderStyle = BorderStyle.None;
            txt_nota.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txt_nota.Location = new Point(85, 430);
            txt_nota.Multiline = true;
            txt_nota.Name = "txt_nota";
            txt_nota.Size = new Size(22, 28);
            txt_nota.TabIndex = 44;
            txt_nota.KeyPress += txt_nota_KeyPress_1;
            // 
            // numPagina
            // 
            numPagina.BorderStyle = BorderStyle.None;
            numPagina.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            numPagina.Location = new Point(107, 398);
            numPagina.Name = "numPagina";
            numPagina.Size = new Size(44, 25);
            numPagina.TabIndex = 42;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(523, 665);
            Controls.Add(panelForm);
            Controls.Add(txt_image);
            DoubleBuffered = true;
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panelForm.ResumeLayout(false);
            panelForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numPagina).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox checkBox1;
        private PictureBox pictureBox1;
        private ComboBox cbox_status;
        private TextBox txt_image;
        private TextBox txt_desc;
        private TextBox txt_nome;
        private Button bnt_enviar;
        private Button button1;
        private Button button2;
        private Panel panelForm;
        private NumericUpDown numPagina;
        private TextBox txt_nota;
    }
}
