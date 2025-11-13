using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO; // <-- ADICIONADO: Necessário para 'Path' e 'File'

namespace PageSort
{
    public partial class Frm_lixo : Form
    {
        public Frm_lixo()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen; // (Boa prática)
        }

        private void Frm_lixo_Load(object sender, EventArgs e)
        {
            CarregarLivrosExcluidos();
        }

        private void CarregarLivrosExcluidos()
        {
            // "Congela" o painel para desenhar mais rápido
            panelLixeira.SuspendLayout();
            panelLixeira.Controls.Clear(); // Limpa o painel

            LivroDAO dao = new LivroDAO();
            List<Livro> livrosExcluidos = dao.ListarExcluidos();

            // --- LÓGICA DE LAYOUT (COPIADA DO SEU FRM_MENU) ---
            int x = 60;
            int y = 75;
            int espacamento = 130;
            int porLinha = 10;
            int contador = 0;
            int alturaLinha = 220;
            // --- FIM DA LÓGICA DE LAYOUT ---

            foreach (Livro livro in livrosExcluidos)
            {
                // --- CRIAÇÃO DO PICTUREBOX (COMPLETO) ---
                PictureBox picLivro = new PictureBox
                {
                    Size = new Size(100, 120),
                    Left = x,
                    Top = y,
                    SizeMode = PictureBoxSizeMode.Zoom,
                    BackColor = Color.Transparent,
                    Cursor = Cursors.Hand,
                    Name = "livro_" + livro.Id,
                    Tag = livro // Salva o objeto Livro no PictureBox
                };

                // --- Carrega a IMAGEM DA CAPA (não do status) ---
                string caminhoAbsoluto = Path.Combine(Application.StartupPath, livro.Imagem);
                picLivro.Image = CarregarImagemSemTravar(caminhoAbsoluto);

                // --- CRIAÇÃO DO LABEL (COPIADO DO FRM_MENU) ---
                Label nome = new Label
                {
                    Text = livro.Nome,
                    Width = 100,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Top = picLivro.Bottom + 5,
                    Left = picLivro.Left,
                    ForeColor = Color.White, // (Ajuste a cor se o fundo for branco)
                    BackColor = Color.Transparent,
                    Name = picLivro.Name + "_label"
                };

                picLivro.Click += LivroExcluido_Click; // Associa o evento de clique

                panelLixeira.Controls.Add(picLivro);
                panelLixeira.Controls.Add(nome); // <-- ADICIONADO

                // --- LÓGICA DE LAYOUT (COPIADA DO SEU FRM_MENU) ---
                contador++;
                x += espacamento;
                if (contador % porLinha == 0)
                {
                    x = 60;
                    y += 220; // (Ajuste a altura da linha conforme necessário)
                }
                // --- FIM DA LÓGICA DE LAYOUT ---
            }

            // "Descongela" o painel
            panelLixeira.ResumeLayout();
        }

        private void LivroExcluido_Click(object sender, EventArgs e)
        {
            // (Seu código aqui estava PERFEITO, sem alterações)
            PictureBox picClicado = sender as PictureBox;
            Livro livroParaRestaurar = picClicado.Tag as Livro;

            if (livroParaRestaurar == null) return;

            var resposta = MessageBox.Show($"Deseja restaurar o livro '{livroParaRestaurar.Nome}' para sua estante?",
                                            "Restaurar Livro",
                                            MessageBoxButtons.YesNo,
                                            MessageBoxIcon.Question);

            if (resposta == DialogResult.Yes)
            {
                try
                {
                    LivroDAO dao = new LivroDAO();
                    dao.Restaurar(livroParaRestaurar.Id); // Usa o método Restaurar!

                    // Recarrega a lixeira (o livro vai sumir daqui)
                    CarregarLivrosExcluidos();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao restaurar: " + ex.Message);
                }
            }
        }

        // <-- MÉTODO ADICIONADO (COPIADO DO SEU FRM_LIVRO) -->
        /// <summary>
        /// Carrega uma imagem do disco para a memória sem travar o arquivo original.
        /// </summary>
        private Image CarregarImagemSemTravar(string caminho)
        {
            if (string.IsNullOrEmpty(caminho) || !File.Exists(caminho))
            {
                return null; // Retorna nulo se a imagem não existir
            }

            // Lê todos os bytes do arquivo e o fecha imediatamente
            byte[] bytes = File.ReadAllBytes(caminho);
            // Cria a imagem a partir da memória
            using (MemoryStream ms = new MemoryStream(bytes))
            {
                return Image.FromStream(ms);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}