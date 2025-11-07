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
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar livros: {ex.Message}");
            }
        }

        private void LivroEstante_Click(object sender, EventArgs e)
        {
            if (sender is PictureBox pic && pic.Tag is Livro livro)
            {
                Frm_livro detalhes = new Frm_livro(livro);
                detalhes.ShowDialog();
            }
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
