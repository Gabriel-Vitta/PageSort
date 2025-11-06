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
                    // --- ÍCONE DO STATUS ---
                    PictureBox icone = new PictureBox();
                    icone.Size = new Size(32, 32);
                    icone.SizeMode = PictureBoxSizeMode.Zoom;
                    icone.Left = x + 34;
                    icone.Top = y - 40;

                    string caminhoIcone = ObterIconeStatus(livro.Status);
                    if (File.Exists(caminhoIcone))
                        icone.Image = Image.FromFile(caminhoIcone);
                    else
                        icone.BackColor = Color.DarkSlateGray; // cor temporária pra teste

                    // --- CAPA ---
                    PictureBox capa = new PictureBox();
                    capa.Size = new Size(100, 120);
                    capa.Left = x;
                    capa.Top = y;
                    capa.SizeMode = PictureBoxSizeMode.Zoom;

                    if (File.Exists(livro.Imagem))
                        capa.Image = Image.FromFile(livro.Imagem);
                    else
                        capa.BackColor = Color.DarkGray; // mostra quadrado se imagem não existir

                    // --- NOME ---
                    Label nome = new Label();
                    nome.Text = livro.Nome;
                    nome.Width = 100;
                    nome.TextAlign = ContentAlignment.MiddleCenter;
                    nome.Top = capa.Bottom + 5;
                    nome.Left = capa.Left;
                    nome.ForeColor = Color.White;

                    // --- Adiciona controles na tela ---
                    this.Controls.Add(icone);
                    this.Controls.Add(capa);
                    this.Controls.Add(nome);

                    Console.WriteLine($"Livro adicionado: {livro.Nome}");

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

        private string ObterIconeStatus(string status)
        {
            switch (status?.ToLower())
            {
                case "cancelado": return "img/status_cancelado.png";
                case "hiato": return "img/status_hiato.png";
                case "interessado": return "img/status_interessado.png";
                case "lendo": return "img/status_lendo.png";
                case "semanais": return "img/status_semanais.png";
                case "finalizado": return "img/status_finalizado.png";
                default: return "img/status_default.png";
            }
        }
    }
}
