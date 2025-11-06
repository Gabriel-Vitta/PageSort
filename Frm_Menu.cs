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
            this.Load += Frm_Menu_Load; // garante que o evento está vinculado
        }

        private void Frm_Menu_Load(object sender, EventArgs e)
        {
            try
            {
                // Instancia o DAO e busca os livros
                LivroDAO dao = new LivroDAO();
                List<Livro> livros = dao.ListarTodos();

                // Mostra quantos livros foram carregados
                MessageBox.Show($"Foram carregados {livros.Count} livros do banco.");

                // Se não houver livros, sai
                if (livros.Count == 0)
                    return;

                int x = 60;
                int y = 80;
                int espacamento = 140;
                int porLinha = 5;
                int contador = 0;

                foreach (var livro in livros)
                {
                    // --- LIVRO NA ESTANTE (imagem colorida conforme o status) ---
                    PictureBox livroEstante = new PictureBox();
                    livroEstante.Size = new Size(100, 120);
                    livroEstante.Left = x;
                    livroEstante.Top = y;
                    livroEstante.SizeMode = PictureBoxSizeMode.Zoom;

                    string caminhoLivro = ObterImagemLivroPorStatus(livro.Status);
                    if (File.Exists(caminhoLivro))
                        livroEstante.Image = Image.FromFile(caminhoLivro);
                    else
                        livroEstante.BackColor = Color.DarkGray;

                    // --- NOME ---
                    Label nome = new Label();
                    nome.Text = livro.Nome;
                    nome.Width = 100;
                    nome.TextAlign = ContentAlignment.MiddleCenter;
                    nome.Top = livroEstante.Bottom + 5;
                    nome.Left = livroEstante.Left;
                    nome.ForeColor = Color.White;

                    // --- EVENTO DE CLIQUE (mostra detalhes do livro) ---
                    livroEstante.Cursor = Cursors.Hand;
                    livroEstante.Click += (s, ev) =>
                    {
                        MessageBox.Show(
                            $"📘 Título: {livro.Nome}\n" +
                            $"📄 Página: {livro.Pagina}\n" +
                            $"🗒️ Status: {livro.Status}\n\n" +
                            $"{livro.Descricao}",
                            "Detalhes do Livro"
                        );
                    };

                    // Adiciona à tela
                    this.Controls.Add(livroEstante);
                    this.Controls.Add(nome);

                    // --- POSICIONAMENTO ---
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

        // ===== FUNÇÃO QUE RETORNA A IMAGEM COLORIDA DO LIVRO CONFORME STATUS =====
        private string ObterImagemLivroPorStatus(string status)
        {
            // Sobe 3 níveis saindo de bin\Debug\net8.0-windows\
            string pastaProjeto = Directory.GetParent(Application.StartupPath).Parent.Parent.Parent.FullName;
            string pasta = Path.Combine(pastaProjeto, "img", "livros_estante");

            switch (status?.ToLower())
            {
                case "cancelado": return Path.Combine(pasta, "status_cancelado.png");
                case "hiato": return Path.Combine(pasta, "status_hiato.png");
                case "interessado": return Path.Combine(pasta, "status_interessado.png");
                case "lendo": return Path.Combine(pasta, "status_lendo.png");
                case "semanais": return Path.Combine(pasta, "status_semanal.png");
                case "mensal": return Path.Combine(pasta, "status_mensal.png");
                case "finalizado": return Path.Combine(pasta, "status_finalizado.png");
                default: return Path.Combine(pasta, "status_default.png");
            }
        }

    }
}
