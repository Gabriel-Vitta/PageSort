using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace PageSort
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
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

            // Cria a pasta de destino dentro do projeto
            string pastaDestino = Path.Combine(Application.StartupPath, "img", "livros");
            Directory.CreateDirectory(pastaDestino);

            // Pega o nome do arquivo e cria o novo caminho relativo
            string nomeArquivo = Path.GetFileName(txt_image.Text);
            string caminhoDestino = Path.Combine(pastaDestino, nomeArquivo);

            // Copia a imagem para a pasta do projeto
            try
            {
                if (!File.Exists(caminhoDestino))
                    File.Copy(txt_image.Text, caminhoDestino, false);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao copiar imagem: " + ex.Message);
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
            Frm_Menu menu = new Frm_Menu();
            menu.Show();
            this.Hide();
        }
    }

    // ===== Classe Livro =====
    public class Livro
    {
        public string Nome { get; set; }
        public int Pagina { get; set; }
        public string Descricao { get; set; }
        public string Imagem { get; set; }
        public string Status { get; set; }
    }

    // ===== Classe LivroDAO =====
    public class LivroDAO
    {
        private string _conexao = "server=localhost;uid=root;database=PageSort"; // adicione ;pwd=suaSenha se necessário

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
    }
}
