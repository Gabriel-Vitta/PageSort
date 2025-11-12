using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging; 
using System.IO;

namespace PageSort
{
    public partial class Form1 : Form
    {
        private Frm_Menu menu;
        public Form1(Frm_Menu menu_abriu)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.menu = menu_abriu;
        }



        private void Form1_Load(object sender, EventArgs e)
        {
        }

        Livro livro = new Livro();

        private void bnt_enviar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_nome.Text))
            {
                MessageBox.Show("Digite o nome do livro.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txt_image.Text) || !File.Exists(txt_image.Text))
            {
                MessageBox.Show("Selecione uma imagem válida.");
                return;
            }

            // [SEU CÓDIGO NOVO]

            // 1. Defina o tamanho padrão para as capas
            const int LARGURA_CAPA = 300;
            const int ALTURA_CAPA = 450; // Uma proporção 2:3 é boa para capas

            // 2. Define o caminho da imagem original
            string caminhoOrigem = txt_image.Text;

            // 3. Define a pasta de destino
            string pastaDestino = Path.Combine(Application.StartupPath, "img", "livros");
            Directory.CreateDirectory(pastaDestino);

            // 4. Crie um NOME DE ARQUIVO ÚNICO (para evitar sobrepor arquivos)
            //    Vamos salvar tudo como .png, que é o formato do nosso novo método
            string nomeArquivo = Guid.NewGuid().ToString() + ".png";
            string caminhoDestinoCompleto = Path.Combine(pastaDestino, nomeArquivo);

            // 5. Tenta redimensionar e salvar a imagem
            try
            {
                SalvarImagemRedimensionada(caminhoOrigem, caminhoDestinoCompleto, LARGURA_CAPA, ALTURA_CAPA);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao processar a imagem: " + ex.Message);
                return;
            }

            // Cria o livro com o caminho RELATIVO
            Livro livro = new Livro();
            livro.Nome = txt_nome.Text;
            livro.Descricao = txt_desc.Text;
            livro.Imagem = Path.Combine("img", "livros", nomeArquivo); // salva só o relativo!

            if (checkBox1.Checked)
            {
                livro.Pagina = 0;
            }
            else
            {
                if (!int.TryParse(txt_pagina.Text, out int pagina) || pagina < 0)
                {
                    MessageBox.Show("Insira um número de página válido e positivo.");
                    return;
                }
                livro.Pagina = pagina;
            }

            if (cbox_status.SelectedItem == null)
            {
                MessageBox.Show("Selecione um status antes de continuar.");
                return;
            }

            livro.Status = cbox_status.SelectedItem.ToString();

            try
            {
                LivroDAO dao = new LivroDAO();
                dao.Inserir(livro);
                MessageBox.Show("Livro salvo com sucesso!");
                this.DialogResult = DialogResult.OK;

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar no banco: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                txt_image.Text = openFileDialog.FileName;
                pictureBox1.Image = Image.FromFile(openFileDialog.FileName);
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            menu.Show();
            this.Hide();
        }
    

                /// <summary>
        /// Carrega uma imagem, redimensiona para um tamanho específico e salva como PNG.
        /// </summary>
        /// <param name="caminhoOrigem">Onde a imagem original está (ex: C:\temp\foto.jpg)</param>
        /// <param name="caminhoDestino">Onde a nova imagem deve ser salva (ex: ...\img\livros\novo.png)</param>
        /// <param name="largura">Largura final desejada em pixels.</param>
        /// <param name="altura">Altura final desejada em pixels.</param>
        private void SalvarImagemRedimensionada(string caminhoOrigem, string caminhoDestino, int largura, int altura)
        {
                    // Carrega a imagem original do disco
                    using (Image imagemOriginal = Image.FromFile(caminhoOrigem))
                    {
                        // Cria um novo Bitmap (a "tela em branco") com as dimensões padronizadas
                        using (Bitmap imagemRedimensionada = new Bitmap(largura, altura))
                        {
                            // Cria uma ferramenta de "desenho" para o novo Bitmap
                            using (Graphics g = Graphics.FromImage(imagemRedimensionada))
                            {
                                // Configura a ferramenta para desenhar com alta qualidade
                                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                                g.SmoothingMode = SmoothingMode.HighQuality;
                                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                                g.CompositingQuality = CompositingQuality.HighQuality;

                                // Desenha a imagem original na "tela em branco"
                                // (Isso faz o redimensionamento)
                                g.DrawImage(imagemOriginal, 0, 0, largura, altura);
                            }

                            // Salva a nova imagem (que está na memória) no disco
                            // Usamos PNG por ser um formato sem perda de qualidade e com transparência
                            imagemRedimensionada.Save(caminhoDestino, ImageFormat.Png);
                        }
                    }
                }
            }
        }

// ===== Classe Livro =====
public class Livro
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public int Pagina { get; set; }
        public string Descricao { get; set; }
        public string Imagem { get; set; }
        public string Status { get; set; }
    }

    // ===== Classe LivroDAO =====
    public class LivroDAO
    {
        private string _conexao = "server=localhost;uid=root;database=PageSort"; 

        public void Inserir(Livro livro)
        {
            using (MySqlConnection con = new MySqlConnection(_conexao))
            {
                con.Open();
                string sql = "INSERT INTO livros (Nome, Pagina, Descricao, Imagem, Status) VALUES (@Nome, @Pagina, @Descricao, @Imagem, @Status)";
                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@Nome", livro.Nome);
                    cmd.Parameters.AddWithValue("@Pagina", livro.Pagina);
                    cmd.Parameters.AddWithValue("@Descricao", livro.Descricao);
                    cmd.Parameters.AddWithValue("@Imagem", livro.Imagem);
                    cmd.Parameters.AddWithValue("@Status", livro.Status);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<Livro> ListarTodos()
        {
            List<Livro> lista = new List<Livro>();
            using (MySqlConnection con = new MySqlConnection(_conexao))
            {
                con.Open();
                string sql = "SELECT * FROM livros";
                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Livro l = new Livro()
                        {
                            Id = reader.GetInt32("Id"),
                            Nome = reader.GetString("Nome"),
                            Pagina = reader.GetInt32("Pagina"),
                            Descricao = reader.GetString("Descricao"),
                            Imagem = reader.GetString("Imagem"),
                            Status = reader.GetString("Status")
                        };
                        lista.Add(l);
                    }
                }
            }
            return lista;
        }

    public void Excluir(int id)
    {
        using (MySqlConnection con = new MySqlConnection(_conexao))
        {
            con.Open();
            string sql = "DELETE FROM livros WHERE Id = @Id";
            using (MySqlCommand cmd = new MySqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
            }
        }
    }

    public void Atualizar(Livro livro)
    {
        using (MySqlConnection con = new MySqlConnection(_conexao))
        {
            con.Open();
            string sql = "UPDATE livros SET Nome = @Nome, Pagina = @Pagina, " +
                         "Descricao = @Descricao, Imagem = @Imagem, Status = @Status " +
                         "WHERE Id = @Id";

            using (MySqlCommand cmd = new MySqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@Nome", livro.Nome);
                cmd.Parameters.AddWithValue("@Pagina", livro.Pagina);
                cmd.Parameters.AddWithValue("@Descricao", livro.Descricao);
                cmd.Parameters.AddWithValue("@Imagem", livro.Imagem);
                cmd.Parameters.AddWithValue("@Status", livro.Status);
                cmd.Parameters.AddWithValue("@Id", livro.Id);
                cmd.ExecuteNonQuery();
            }
        }
    }
}


