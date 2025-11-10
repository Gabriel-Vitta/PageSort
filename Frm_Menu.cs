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

        private void Frm_Menu_Load(object sender, EventArgs e)
        {
            try
            {
                LivroDAO dao = new LivroDAO();
                List<Livro> livros = dao.ListarTodos();

                MessageBox.Show($"Foram carregados {livros.Count} livros do banco.");

                if (livros.Count == 0)
                    return;

                int x = 60;
                int y = 80;
                int espacamento = 140;
                int porLinha = 5;
                int contador = 0;

                foreach (var livro in livros)
                {
                    PictureBox livroEstante = new PictureBox
                    {
                        Size = new Size(100, 120),
                        Left = x,
                        Top = y,
                        SizeMode = PictureBoxSizeMode.Zoom,
                        Cursor = Cursors.Hand
                    };

                    string caminhoLivro = ObterImagemLivroPorStatus(livro.Status);
                    if (!File.Exists(caminhoLivro))
                        MessageBox.Show($"Imagem não encontrada: {caminhoLivro}");

                    if (File.Exists(caminhoLivro))
                        livroEstante.Image = Image.FromFile(caminhoLivro);
                    else
                        livroEstante.BackColor = Color.DarkGray;

                    Label nome = new Label
                    {
                        Text = livro.Nome,
                        Width = 100,
                        TextAlign = ContentAlignment.MiddleCenter,
                        Top = livroEstante.Bottom + 5,
                        Left = livroEstante.Left,
                        ForeColor = Color.White
                    };

                    // Aqui usamos Tag para guardar o objeto Livro para uso no clique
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

                PictureBox picAdicionar = new PictureBox
                {
                    Size = new Size(100, 120), // Mesmo tamanho dos livros
                    Left = x,                  // Posição x final (onde o próximo livro iria)
                    Top = y,                   // Posição y final
                    Cursor = Cursors.Hand,
                    BackColor = Color.FromArgb(50, 50, 50), // Um cinza escuro
                    BorderStyle = BorderStyle.FixedSingle,
                    Name = "picAdicionar"
                };

                // 1. Adiciona o evento de CLIQUE
                picAdicionar.Click += new EventHandler(this.PicAdicionar_Click);

                // 2. Adiciona o evento de DESENHO (para criar o "+")
                picAdicionar.Paint += new PaintEventHandler(this.PicAdicionar_Paint);

                // Adiciona o botão ao formulário
                this.Controls.Add(picAdicionar);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar livros: {ex.Message}");
            }
        }

        private void PicAdicionar_Click(object sender, EventArgs e)
        {
            // Form1 é sua tela de cadastro
            Form1 telaCadastro = new Form1();
            telaCadastro.Show();

            // Esconde a estante (Frm_Menu)
            this.Hide();
        }

        /// <summary>
        /// Chamado quando o PictureBox "picAdicionar" precisa ser desenhado.
        /// Vamos desenhar um símbolo de "+" branco no centro dele.
        /// </summary>
        private void PicAdicionar_Paint(object sender, PaintEventArgs e)
        {
            // Pega o objeto gráfico
            Graphics g = e.Graphics;

            // Define as dimensões do PictureBox
            int largura = (sender as PictureBox).Width;
            int altura = (sender as PictureBox).Height;

            // Cria uma "caneta" branca com 5 pixels de espessura
            using (Pen caneta = new Pen(Color.White, 5))
            {
                // Desenha a linha horizontal (de 1/4 da largura até 3/4 da largura)
                g.DrawLine(caneta, largura / 4, altura / 2, largura * 3 / 4, altura / 2);

                // Desenha a linha vertical (de 1/4 da altura até 3/4 da altura)
                g.DrawLine(caneta, largura / 2, altura / 4, largura / 2, altura * 3 / 4);
            }
        }
        private void LivroEstante_Click(object sender, EventArgs e)
        {
            // 1. Converte o 'sender' (quem disparou o evento) de volta para PictureBox
            PictureBox picClicado = sender as PictureBox;
            if (picClicado == null) return;

            // 2. Pega o objeto 'Livro' que você guardou na 'Tag'
            Livro livroClicado = picClicado.Tag as Livro;
            if (livroClicado == null) return;

            // 3. Cria a nova tela de detalhes, passando o livro para ela
            Frm_livro telaDetalhes = new Frm_livro(livroClicado);

            // 4. Exibe a tela de detalhes
            telaDetalhes.Show(); // Use .Show() para permitir clicar em outros livros
                                 // ou use .ShowDialog() para forçar o usuário a fechar a tela de detalhes
                                 // antes de voltar ao menu.
        }

        private string ObterImagemLivroPorStatus(string status)
        {
            // sobe até a pasta do projeto (se necessário)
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
