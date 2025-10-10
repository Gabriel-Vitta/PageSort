using MySql.Data.MySqlClient;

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

        private void bnt_enviar_Click(object sender, EventArgs e)
        {
            var strConexao = "server=localhost;uid=root;database=PageSort";
            try
            {
                using (MySqlConnection con = new MySqlConnection(strConexao))
                {
                    con.Open();

                    string sql = "INSERT INTO livros (Nome, Pagina, Descricao, Imagem, Status) VALUES (@Nome, @Pagina, @Descricao, @Imagem, @Status)";
                    using (MySqlCommand cmd = new MySqlCommand(sql, con))
                    {


                        cmd.Parameters.AddWithValue("@Nome", txt_nome.Text);

                        if (!int.TryParse(txt_pagina.Text, out int pagina))
                        {
                            MessageBox.Show("Número de página inválido.");
                            return;
                        }

                        cmd.Parameters.Add("@Pagina", MySqlDbType.Int32).Value = pagina;
                        cmd.Parameters.AddWithValue("@Descricao", txt_desc.Text);
                        cmd.Parameters.AddWithValue("@Status", cbox_status.SelectedItem.ToString());

                        byte[] imgBytes = null;
                        if (pictureBox1.Image != null)
                        {
                            using (var ms = new MemoryStream())
                            {
                                pictureBox1.Image.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                                imgBytes = ms.ToArray();
                            }
                        }

                        cmd.Parameters.Add("@Imagem", MySqlDbType.Blob).Value = imgBytes != null ? imgBytes : DBNull.Value;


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
    }
}
