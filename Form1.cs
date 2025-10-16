using MySql.Data.MySqlClient;
using Org.BouncyCastle.Tls;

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
    class Livro()
        {
            public string Nome { get; set; }
            public int Pagina { get; set; }
            public string Descricao { get; set; }
            public string Imagem { get; set; }
            public string Status { get; set; }
        }

        Livro livro = new Livro();


        private void bnt_enviar_Click(object sender, EventArgs e)
        {
            livro.Nome = txt_nome.Text;
            livro.Descricao = txt_desc.Text;
            livro.Imagem = txt_image.Text;

            if (checkBox1.Checked)
            {
                livro.Pagina = 0;
            }
            else
            {           
                try
                {
                    livro.Pagina = int.Parse(txt_pagina.Text);
                }
                catch
                {
                    MessageBox.Show("Insira um número válido");
                    return;
                }
                if (livro.Pagina < 0)
                {
                    MessageBox.Show("Insira um número positivo");
                    return;
                }
            }

            if (cbox_status.SelectedItem != null)
            {
                livro.Status = cbox_status.SelectedItem.ToString();
            }
            else
            {
                MessageBox.Show("Selecione um status antes de continuar.");
                return;
            }

            var strConexao = "server=localhost;uid=root;database=PageSort";

            try
            {
                using (MySqlConnection con = new MySqlConnection(strConexao))
                {
                    con.Open();

                    string sql = "INSERT INTO livros (Nome, Pagina, Descricao, Imagem, Status)" +
                                 " VALUES (@Nome, @Pagina, @Descricao, @Imagem, @Status)";
                    using (MySqlCommand cmd = new MySqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@Nome", livro.Nome);                                                                                           
                        cmd.Parameters.Add("@Pagina", MySqlDbType.Int32).Value = livro.Pagina;
                        cmd.Parameters.AddWithValue("@Descricao",livro.Descricao);
                        cmd.Parameters.AddWithValue("@Status", cbox_status.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@Imagem", livro.Imagem);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Dados inseridos com sucesso!");
                        }
                        else
                        {
                            MessageBox.Show("Falha ao inserir dados.");
                        }

                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            // Mostra a janela e verifica se o usuário escolheu um arquivo
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                txt_image.Text = openFileDialog.FileName;
                pictureBox1.Image = Image.FromFile(openFileDialog.FileName);
            }
        }
    }
}
