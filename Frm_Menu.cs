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
            Form1 telaCadastro = new Form1(this);

            this.Hide(); // Esconde o menu
            telaCadastro.ShowDialog(); // Mostra o cadastro e ESPERA ele fechar

            this.Show(); // Mostra o menu novamente
            RecarregarEstante(); // RECARREGA a estante para mostrar o novo livro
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

            Frm_livro telaDetalhes = new Frm_livro(this, livroClicado);

            // 1. Capture o "resultado" da tela quando ela fechar
            DialogResult resultado = telaDetalhes.ShowDialog();

            // 2. SÓ RECARREGUE SE O RESULTADO FOR 'OK'
            //    (ou seja, se "Salvar" ou "Excluir" foi clicado)
            if (resultado == DialogResult.OK)
            {
                // O processo lento só acontece agora, quando necessário
                RecarregarEstante();
            }

            // Se o usuário só fechou a tela (Cancel), 
            // nada acontece e a volta é instantânea.
        }


        // ==========================================================
        //  4. ESTE É O SEU MÉTODO CORRETO
        //  Ele agora será chamado (note que seu 'Frm_Menu_Load' antigo foi removido)
        // ==========================================================

        private Image CarregarImagemSemTravar(string caminho)
        {
            if (!File.Exists(caminho))
            {
                return null;
            }

            // Lê todos os bytes do arquivo de uma vez
            byte[] bytes = File.ReadAllBytes(caminho);

            // Cria um 'MemoryStream' (um arquivo em memória)
            using (MemoryStream ms = new MemoryStream(bytes))
            {
                // Cria a imagem a partir da memória
                // Isso é mais rápido e não trava o arquivo original no disco.
                return Image.FromStream(ms);
            }
        }
        private void RecarregarEstante()
        {
            // 1. "CONGELA" O PAINEL E PARA O REDESENHO
            panel_estante.SuspendLayout();

            // Usamos 'finally' para garantir que o painel será 'descongelado'
            try
            {
                // --- INÍCIO DA LIMPEZA ---
                foreach (Control ctrl in panel_estante.Controls.OfType<PictureBox>().ToList())
                {
                    if (ctrl.Name != "picAdicionar")
                    {
                        panel_estante.Controls.Remove(ctrl);
                        Control lbl = panel_estante.Controls.Find(ctrl.Name + "_label", false).FirstOrDefault();
                        if (lbl != null)
                        {
                            panel_estante.Controls.Remove(lbl);
                        }
                        ctrl.Dispose();
                    }
                }
                Control picAdd = panel_estante.Controls.Find("picAdicionar", false).FirstOrDefault();
                if (picAdd != null)
                {
                    panel_estante.Controls.Remove(picAdd);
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
                    int espacamento = 80;
                    int porLinha = 10;
                    int contador = 0;

                    foreach (var livro in livros)
                    {
                        string caminhoImagemStatus = ObterImagemLivroPorStatus(livro.Status);
                        PictureBox livroEstante = new PictureBox
                        {
                            Size = new Size(100, 120),
                            Left = x,
                            Top = y,
                            SizeMode = PictureBoxSizeMode.Zoom,
                            BackColor = Color.Transparent,
                            Cursor = Cursors.Hand,
                            Name = "livro_" + livro.Id,
                        };


                        Image imgCapa = CarregarImagemSemTravar(caminhoImagemStatus);
                        if (imgCapa != null)
                        {
                            livroEstante.Image = imgCapa;
                        }
                        else
                        {
                            // Plano B: se a imagem não for encontrada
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


                        panel_estante.Controls.Add(livroEstante);
                        panel_estante.Controls.Add(nome);

                        contador++;
                        x += espacamento;
                        if (contador % porLinha == 0)
                        {
                            x = 60;
                            y += 220;
                        }
                    }

                    // --- Desenha o botão "+" no final ---
                    PictureBox picAdicionar = new PictureBox
                    {
                        Size = new Size(100, 120),
                        Left = x,
                        Top = y,
                        Cursor = Cursors.Hand,
                        Name = "picAdicionar",

                        // --- ADICIONE AS MUDANÇAS AQUI ---
                        Image = Properties.Resources.adicionar, // <-- O NOME DO SEU RECURSO
                        SizeMode = PictureBoxSizeMode.Zoom,
                        BackColor = Color.Transparent,
                        BorderStyle = BorderStyle.None
                    };
                    picAdicionar.Click += new EventHandler(this.PicAdicionar_Click);
                    panel_estante.Controls.Add(picAdicionar);
                }


                catch (Exception ex)
                {
                    MessageBox.Show($"Erro ao carregar livros: {ex.Message}");
                }

            }
            finally
            {
                // 2. "DESCONGELA" O PAINEL E DESENHA TUDO DE UMA VEZ
                panel_estante.ResumeLayout();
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

        private void picAjuda_Click(object sender, EventArgs e)
        {
            Frm_Tutorial telaTutorial = new Frm_Tutorial();
            telaTutorial.ShowDialog();
        }

        private void picRecupera_Click(object sender, EventArgs e)
        {
            Frm_lixo telaLixeira = new Frm_lixo();
            telaLixeira.ShowDialog(); // Mostra a lixeira e espera ela fechar

            // Quando a telaLixeira fechar, atualiza a estante principal,
            // pois um livro pode ter sido restaurado.
            RecarregarEstante();
        }
    }
}
