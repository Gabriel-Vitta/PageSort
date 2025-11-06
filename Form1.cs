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
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        Livro livro = new Livro();

        private void bnt_enviar_Click(object sender, EventArgs e)
        {
            // Validação básica
            if (string.IsNullOrWhiteSpace(txt_nome.Text) || string.IsNullOrWhiteSpace(txt_image.Text))
            {
                MessageBox.Show("Preencha o nome e selecione uma imagem.");
                return;
            }

            // Cria pasta se não existir
            string pastaDestino = Path.Combine(Application.StartupPath, "img", "livros");
            Directory.CreateDirectory(pastaDestino);

            // Copia a imagem para a pasta do projeto
            string nomeArquivo = Path.GetFileName(txt_image.Text);
            string caminhoDestino = Path.Combine(pastaDestino, nomeArquivo);

            // Evita sobrescrever imagens existentes
            if (!File.Exists(caminhoDestino))
                File.Copy(txt_image.Text, caminhoDestino, false);

            // Cria o objeto do livro
            Livro livro = new Livro();
            livro.Nome = txt_nome.Text;
            livro.Descricao = txt_desc.Text;
            livro.Imagem = Path.Combine("img", "livros", nomeArquivo); // salva caminho relativo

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
                MessageBox.Show("Dados inseridos com sucesso!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro: {ex.Message}");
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
