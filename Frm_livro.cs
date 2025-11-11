using System;
using System.Drawing;
using System.IO; // Adicione esta linha
using System.Windows.Forms;

namespace PageSort
{
    public partial class Frm_livro : Form
    {
        private Livro _livroAtual;

        public Frm_livro(Livro livroselecionado)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            _livroAtual = livroselecionado;

            // IMPORTANTE: Conecta manualmente o evento Load ao seu método
            this.Load += new System.EventHandler(this.Frm_livro_Load);
        }

        // 1. CORRIGI O NOME DO MÉTODO PARA BATER COM O FORMULÁRIO
        private void Frm_livro_Load(object sender, EventArgs e)
        {
            if (_livroAtual != null)
            {
                this.Text = _livroAtual.Nome; // Muda o título da janela

                // 2. CORRIGI OS NOMES DOS LABELS (baseado na sua imagem)
                lbl_nome.Text = _livroAtual.Nome;
                lbl_descricao.Text = _livroAtual.Descricao;
                lbl_pagina.Text = "Página: " + _livroAtual.Pagina.ToString();
                lbl_status.Text = "Status: " + _livroAtual.Status;
                // label5.Text = ... (use se precisar)

                // --- Carrega a Imagem ---
                // (Adicione um PictureBox ao seu form e mude o nome abaixo se não for 'pictureBox1')
                string caminhoRelativo = _livroAtual.Imagem;
                string caminhoAbsoluto = Path.Combine(Application.StartupPath, caminhoRelativo);

                if (!string.IsNullOrEmpty(caminhoRelativo) && File.Exists(caminhoAbsoluto))
                {
                    pictureBox1.Image = Image.FromFile(caminhoAbsoluto);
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

        private void button1_Click(object sender, EventArgs e)
        {
            // O que este botão deve fazer? Voltar?
            this.Close(); // Por enquanto, ele apenas fecha a tela de detalhes
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }
    }
}