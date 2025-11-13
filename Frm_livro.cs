using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace PageSort
{
    public partial class Frm_livro : Form
    {
        private Livro _livroAtual;
        private Frm_Menu _menuPrincipal; // <-- MUDANÇA 1: Declaramos a variável do menu

        // <-- MUDANÇA 2: O construtor agora TAMBÉM recebe o Frm_Menu
        public Frm_livro(Frm_Menu menu, Livro livroselecionado)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;

            _livroAtual = livroselecionado;
            _menuPrincipal = menu; // <-- MUDANÇA 3: Guardamos a referência do menu

            this.Load += new System.EventHandler(this.Frm_livro_Load);
        }

        private void Frm_livro_Load(object sender, EventArgs e)
        {
            if (_livroAtual != null)
            {
                this.Text = _livroAtual.Nome;

                // ATENÇÃO: Verifique se estes nomes (lbl_nome, pictureBox1, etc.)
                // são os mesmos que você deu no Designer.
                lbl_nome.Text = _livroAtual.Nome;
                lbl_descricao.Text = _livroAtual.Descricao;
                lbl_pagina.Text = _livroAtual.Pagina.ToString();
                lbl_status.Text = _livroAtual.Status;
                lbl_nota.Text = _livroAtual.Nota.ToString();

                // --- Carrega a Imagem (Método Rápido) ---
                string caminhoRelativo = _livroAtual.Imagem;
                string caminhoAbsoluto = Path.Combine(Application.StartupPath, caminhoRelativo);

                Image imgCapa = CarregarImagemSemTravar(caminhoAbsoluto);
                if (imgCapa != null)
                {
                    pictureBox1.Image = imgCapa;
                }
                else
                {
                    pictureBox1.BackColor = Color.DarkGray;
                }
            }
            else
            {
                MessageBox.Show("Erro ao carregar o livro.");
                this.Close();
            }
        }

        // (Assumindo que button1 é "Voltar")
        private void button1_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel; // Define o resultado como "Cancelado"
            this.Close();
        }

        // (Assumindo que button2 é "Editar")
        private void button2_Click(object sender, EventArgs e)
        {
            // <-- MUDANÇA 4: Usamos '_livroAtual' (que existe) e '_menuPrincipal' (que agora existe)
            Form1 telaEdicao = new Form1(_menuPrincipal, _livroAtual);

            this.Hide();
            DialogResult resultadoEdicao = telaEdicao.ShowDialog();

            if (resultadoEdicao == DialogResult.OK)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                // Se cancelou a edição, apenas recarregamos os dados desta tela
                // (caso o usuário queira clicar em "apagar" em seguida)
                this.Show();
            }
        }

        // (Assumindo que button3 é "Apagar")
        private void button3_Click(object sender, EventArgs e)
        {
            var resposta = MessageBox.Show("Tem certeza que deseja apagar este livro?",
                                      "Confirmar Exclusão",
                                      MessageBoxButtons.YesNo,
                                      MessageBoxIcon.Warning);

            if (resposta == DialogResult.Yes)
            {
                try
                {
                    LivroDAO dao = new LivroDAO();
                    // <-- MUDANÇA 5: Usamos '_livroAtual' em vez de '_livro'
                    dao.MarcarComoExcluido(_livroAtual.Id);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao apagar: " + ex.Message);
                }
            }
        }

        /// <summary>
        /// Carrega uma imagem do disco para a memória sem travar o arquivo original.
        /// </summary>
        private Image CarregarImagemSemTravar(string caminho)
        {
            if (string.IsNullOrEmpty(caminho) || !File.Exists(caminho))
            {
                return null;
            }
            byte[] bytes = File.ReadAllBytes(caminho);
            using (MemoryStream ms = new MemoryStream(bytes))
            {
                return Image.FromStream(ms);
            }
        }

        private void Frm_livro_Load_1(object sender, EventArgs e)
        {

        }
    }
}