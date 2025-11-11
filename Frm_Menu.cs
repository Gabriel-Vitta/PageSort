// Frm_Menu.cs
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace PageSort
{
    public partial class Frm_Menu : Form
    {
        public Frm_Menu()
        {
            InitializeComponent();
            this.Load += Frm_Menu_Load;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormClosed += Frm_Menu_FormClosed;
        }

        private void Frm_Menu_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit(); // encerra o app quando fechar essa tela
        }

        // ==========================================================
        //  1. CORREÇÃO AQUI
        //  O 'Load' agora apenas CHAMA o 'RecarregarEstante'
        // ==========================================================
        private void Frm_Menu_Load(object sender, EventArgs e)
        {
            RecarregarEstante();
        }

        // ==========================================================
        //  2. CORREÇÃO AQUI
        //  O 'PicAdicionar_Click' usa 'ShowDialog' e CHAMA 'RecarregarEstante'
        // ==========================================================
        private void PicAdicionar_Click(object sender, EventArgs e)
        {
            Form1 telaCadastro = new Form1();

            this.Hide(); // Esconde o menu
            telaCadastro.ShowDialog(); // Mostra o cadastro e ESPERA ele fechar

            this.Show(); // Mostra o menu novamente
            RecarregarEstante(); // RECARREGA a estante para mostrar o novo livro
        }

        private void PicAdicionar_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            int largura = (sender as PictureBox).Width;
            int altura = (sender as PictureBox).Height;
            using (Pen caneta = new Pen(Color.White, 5))
            {
                g.DrawLine(caneta, largura / 4, altura / 2, largura * 3 / 4, altura / 2);
                g.DrawLine(caneta, largura / 2, altura / 4, largura / 2, altura * 3 / 4);
            }
        }

        // ==========================================================
        //  3. CORREÇÃO AQUI
        //  O 'LivroEstante_Click' usa 'ShowDialog' e CHAMA 'RecarregarEstante'
        // ==========================================================
        private void LivroEstante_Click(object sender, EventArgs e)
        {
            PictureBox picClicado = sender as PictureBox;
            if (picClicado == null) return;

            Livro livroClicado = picClicado.Tag as Livro;
            if (livroClicado == null) return;

            Frm_livro telaDetalhes = new Frm_livro(livroClicado);

            // Mostra a tela de detalhes e ESPERA ela fechar
            telaDetalhes.ShowDialog();

            // RECARREGA a estante para mostrar mudanças (caso edite ou apague)
            RecarregarEstante();
        }


        // ==========================================================
        //  4. ESTE É O SEU MÉTODO CORRETO
        //  Ele agora será chamado (note que seu 'Frm_Menu_Load' antigo foi removido)
        // ==========================================================
        private void RecarregarEstante()
        {
            // --- INÍCIO DA LIMPEZA ---
            foreach (Control ctrl in this.Controls.OfType<PictureBox>().ToList())
            {
                if (ctrl.Name != "picAdicionar")
                {
                    this.Controls.Remove(ctrl);
                    Control lbl = this.Controls.Find(ctrl.Name + "_label", false).FirstOrDefault();
                    if (lbl != null)
                    {
                        this.Controls.Remove(lbl);
                    }
                    ctrl.Dispose();
                }
            }
            Control picAdd = this.Controls.Find("picAdicionar", false).FirstOrDefault();
            if (picAdd != null)
            {
                this.Controls.Remove(picAdd);
                picAdd.Dispose();
            }
            // --- FIM DA LIMPEZA ---


            // --- INÍCIO DO CÓDIGO DE DESENHAR (COM O 'FLOAT' CORRIGIDO) ---
            try
            {
                LivroDAO dao = new LivroDAO();
                List<Livro> livros = dao.ListarTodos();

                int x = 60;
                int y = 80;
                int espacamento = 140;
                int porLinha = 5;
                int contador = 0;

                foreach (var livro in livros)
                {
                    PictureBox livroEstante = new PictureBox
                    {
                        Size = new Size(100, 120),  // <--- Correção do Float
                        Left = x,                   // <--- Correção do Float
                        Top = y,                    // <--- Correção do Float
                        SizeMode = PictureBoxSizeMode.Zoom,
                        BackColor = Color.Transparent,
                        Cursor = Cursors.Hand,
                        Name = "livro_" + livro.Id
                    };

                    string caminhoImagemStatus = ObterImagemLivroPorStatus(livro.Status);
                    if (File.Exists(caminhoImagemStatus))
                    {
                        livroEstante.Image = Image.FromFile(caminhoImagemStatus);
                    }
                    else
                    {
                        livroEstante.BackColor = Color.DarkGray;
                    }

                    Label nome = new Label
                    {
                        Text = livro.Nome,
                        Width = 100,
                        TextAlign = ContentAlignment.MiddleCenter,
                        Top = livroEstante.Bottom + 5, // <--- Correção do Float
                        Left = livroEstante.Left,      // <--- Correção do Float
                        ForeColor = Color.White,
                        BackColor = Color.Transparent,
                        Name = livroEstante.Name + "_label"
                    };

                    livroEstante.Tag = livro;
                    livroEstante.Click += LivroEstante_Click;

                    this.Controls.Add(livroEstante);
                    this.Controls.Add(nome);

                    contador++;
                    x += espacamento;
                    if (contador % porLinha == 0)
                    {
                        x = 60;
                        y += 180;
                    }
                }

                // --- Desenha o botão "+" no final ---
                PictureBox picAdicionar = new PictureBox
                {
                    Size = new Size(100, 120),
                    Left = x,
                    Top = y,
                    Cursor = Cursors.Hand,
                    BackColor = Color.FromArgb(50, 50, 50),
                    BorderStyle = BorderStyle.FixedSingle,
                    Name = "picAdicionar"
                };
                picAdicionar.Click += new EventHandler(this.PicAdicionar_Click);
                picAdicionar.Paint += new PaintEventHandler(this.PicAdicionar_Paint);
                this.Controls.Add(picAdicionar);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar livros: {ex.Message}");
            }
        }


        private string ObterImagemLivroPorStatus(string status)
        {
            string pastaProjeto = Directory.GetParent(Application.StartupPath).Parent.Parent.Parent.FullName;
            string pasta = Path.Combine(pastaProjeto, "img", "livros_estante");

            switch (status?.ToLower())
            {
                case "cancelado": return Path.Combine(pasta, "status_cancelado.png");
                case "hiato": return Path.Combine(pasta, "status_hiato.png");
                case "interessado": return Path.Combine(pasta, "status_interessado.png");
                case "lendo": return Path.Combine(pasta, "status_lendo.png");
                case "semanais":
                case "semanal": return Path.Combine(pasta, "status_semanal.png");
                case "mensal": return Path.Combine(pasta, "status_mensal.png");
                case "finalizado": return Path.Combine(pasta, "status_finalizado.png");
                default: return Path.Combine(pasta, "status_default.png");
            }
        }
    }
}
