// (Seus 'usings' continuam os mesmos)
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;
using System.Linq;

namespace PageSort
{
    public partial class Form1 : Form
    {
        // (Propriedades privadas - sem alteração)
        private Frm_Menu menu;
        private Livro _livroParaEditar;
        private string _caminhoNovaImagemSelecionada = null;

        // (Construtores - sem alteração)
        public Form1(Frm_Menu menuPrincipal)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.menu = menuPrincipal;
            _livroParaEditar = null;
        }

        public Form1(Frm_Menu menuPrincipal, Livro livro)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.menu = menuPrincipal;
            _livroParaEditar = livro;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (_livroParaEditar != null)
            {
                // Modo Edição
                this.Text = "Editar Livro";
                bnt_enviar.Text = "Salvar";

                // Preenche os campos
                txt_nome.Text = _livroParaEditar.Nome;
                txt_desc.Text = _livroParaEditar.Descricao;
                cbox_status.SelectedItem = _livroParaEditar.Status;
                numPagina.Value = _livroParaEditar.Pagina;
                txt_nota.Text = _livroParaEditar.Nota.ToString(); // <-- MODIFICAÇÃO

                if (_livroParaEditar.Pagina > 0)
                {
                    checkBox1.Checked = false;
                    // (O evento 'CheckedChanged' vai habilitar os campos)
                }
                else
                {
                    checkBox1.Checked = true;
                    // (O evento 'CheckedChanged' vai desabilitar os campos)
                }

                // Carrega a imagem de preview
                if (!string.IsNullOrEmpty(_livroParaEditar.Imagem))
                {
                    string caminhoCompleto = Path.Combine(Application.StartupPath, _livroParaEditar.Imagem);
                    pictureBox1.Image = CarregarImagemSemTravar(caminhoCompleto);
                }
            }
            else
            {
                // Modo Novo
                this.Text = "Adicionar Novo Livro";
                bnt_enviar.Text = "Cadastrar";
                // Chama o evento para definir o estado inicial dos campos
                checkBox1_CheckedChanged(null, null);
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                // Se "Não comecei" estiver marcado
                numPagina.Enabled = false;
                numPagina.Value = 0;

                txt_nota.Enabled = false; // <-- MODIFICAÇÃO
                txt_nota.Text = "0";      // <-- MODIFICAÇÃO
            }
            else
            {
                // Se "Não comecei" NÃO estiver marcado
                numPagina.Enabled = true;
                txt_nota.Enabled = true; // <-- MODIFICAÇÃO

                // (Opcional: Limpar a nota se desmarcar)
                // if (txt_nota.Text == "0") txt_nota.Text = ""; 
            }
        }

        // (button1_Click - Sem alteração)
        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Imagens|*.jpg;*.jpeg;*.png;*.bmp";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                _caminhoNovaImagemSelecionada = openFileDialog.FileName;
                pictureBox1.Image = CarregarImagemSemTravar(_caminhoNovaImagemSelecionada);
            }
        }

        private void bnt_enviar_Click(object sender, EventArgs e)
        {
            // --- 1. Validações ---
            if (string.IsNullOrWhiteSpace(txt_nome.Text))
            {
                MessageBox.Show("Digite o nome do livro.");
                return;
            }
            if (cbox_status.SelectedItem == null)
            {
                MessageBox.Show("Selecione um status.");
                return;
            }

            // --- 2. Preparar o objeto Livro ---
            Livro livroParaSalvar;
            if (_livroParaEditar == null)
            {
                livroParaSalvar = new Livro(); // Modo Novo
            }
            else
            {
                livroParaSalvar = _livroParaEditar; // Modo Edição
            }

            // --- 3. Processar a Imagem ---
            if (_caminhoNovaImagemSelecionada != null)
            {
                // CASO A: Usuário selecionou UMA NOVA IMAGEM
                try
                {
                    const int LARGURA_CAPA = 300;
                    const int ALTURA_CAPA = 450;
                    string pastaDestino = Path.Combine(Application.StartupPath, "img", "livros");
                    Directory.CreateDirectory(pastaDestino);
                    string nomeArquivo = Guid.NewGuid().ToString() + ".png";
                    string caminhoDestinoCompleto = Path.Combine(pastaDestino, nomeArquivo);

                    SalvarImagemRedimensionada(_caminhoNovaImagemSelecionada, caminhoDestinoCompleto, LARGURA_CAPA, ALTURA_CAPA);

                    livroParaSalvar.Imagem = Path.Combine("img", "livros", nomeArquivo);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao processar a nova imagem: " + ex.Message);
                    return;
                }
            }
            else if (_livroParaEditar == null)
            {
                // CASO B: MODO NOVO, mas NÃO selecionou imagem
                MessageBox.Show("Selecione uma imagem válida.");
                return;
            }
            // CASO C: MODO EDIÇÃO, sem nova imagem. (Não faz nada)

            // --- 4. Atualizar o resto dos dados ---
            livroParaSalvar.Nome = txt_nome.Text;
            livroParaSalvar.Descricao = txt_desc.Text;
            livroParaSalvar.Status = cbox_status.SelectedItem.ToString();

            if (checkBox1.Checked)
            {
                livroParaSalvar.Pagina = 0;
                livroParaSalvar.Nota = 0; // <-- MODIFICAÇÃO
            }
            else
            {
                livroParaSalvar.Pagina = (int)numPagina.Value;

                // Converte a nota. Se estiver vazio ou inválido, salva 0.
                int.TryParse(txt_nota.Text, out int nota);
                livroParaSalvar.Nota = nota; // <-- MODIFICAÇÃO
            }

            // --- 5. Salvar no Banco ---
            LivroDAO dao = new LivroDAO();
            try
            {
                if (_livroParaEditar == null)
                {
                    dao.Inserir(livroParaSalvar);
                    MessageBox.Show("Livro salvo com sucesso!");
                }
                else
                {
                    dao.Atualizar(livroParaSalvar);
                    MessageBox.Show("Livro atualizado com sucesso!");
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar no banco: " + ex.Message);
            }
        }

        // (button2_Click_1 - Sem alteração)
        private void button2_Click_1(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        // ==========================================================
        // <-- EVENTO NOVO PARA O TXT_NOTA -->
        // ==========================================================


        // (Métodos Auxiliares - Sem alteração)
        private void SalvarImagemRedimensionada(string caminhoOrigem, string caminhoDestino, int largura, int altura)
        {
            using (Image imagemOriginal = CarregarImagemSemTravar(caminhoOrigem))
            {
                if (imagemOriginal == null)
                {
                    throw new FileNotFoundException("Arquivo de origem da imagem não encontrado.", caminhoOrigem);
                }

                using (Bitmap imagemRedimensionada = new Bitmap(largura, altura))
                {
                    using (Graphics g = Graphics.FromImage(imagemRedimensionada))
                    {
                        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        g.SmoothingMode = SmoothingMode.HighQuality;
                        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                        g.CompositingQuality = CompositingQuality.HighQuality;
                        g.DrawImage(imagemOriginal, 0, 0, largura, altura);
                    }
                    imagemRedimensionada.Save(caminhoDestino, ImageFormat.Png);
                }
            }
        }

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

        private void txt_nota_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Ignora a tecla
            }
        }
    }

    // ==========================================================
    // <-- CLASSES MODIFICADAS -->
    // ==========================================================
    public class Livro
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public int Pagina { get; set; }
        public string Descricao { get; set; }
        public string Imagem { get; set; }
        public string Status { get; set; }
        public int Nota { get; set; } // <-- MODIFICAÇÃO
    }

    public class LivroDAO
    {
        private string _conexao = "server=localhost;uid=root;database=PageSort";

        public void Inserir(Livro livro)
        {
            using (MySqlConnection con = new MySqlConnection(_conexao))
            {
                con.Open();
                // <-- MODIFICAÇÃO (Adicionado 'Nota')
                string sql = "INSERT INTO livros (Nome, Pagina, Descricao, Imagem, Status, Nota) VALUES (@Nome, @Pagina, @Descricao, @Imagem, @Status, @Nota)";
                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@Nome", livro.Nome);
                    cmd.Parameters.AddWithValue("@Pagina", livro.Pagina);
                    cmd.Parameters.AddWithValue("@Descricao", livro.Descricao);
                    cmd.Parameters.AddWithValue("@Imagem", livro.Imagem);
                    cmd.Parameters.AddWithValue("@Status", livro.Status);
                    cmd.Parameters.AddWithValue("@Nota", livro.Nota); // <-- MODIFICAÇÃO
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
                            Descricao = reader.IsDBNull(reader.GetOrdinal("Descricao")) ? "" : reader.GetString("Descricao"),
                            Imagem = reader.IsDBNull(reader.GetOrdinal("Imagem")) ? "" : reader.GetString("Imagem"),
                            Status = reader.GetString("Status"),
                            // <-- MODIFICAÇÃO (Verifica se a nota é NULA)
                            Nota = reader.IsDBNull(reader.GetOrdinal("Nota")) ? 0 : reader.GetInt32("Nota")
                        };
                        lista.Add(l);
                    }
                }
            }
            return lista;
        }

        public void Excluir(int id)
        {
            // (Sem alteração)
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
                // <-- MODIFICAÇÃO (Adicionado 'Nota = @Nota')
                string sql = "UPDATE livros SET Nome = @Nome, Pagina = @Pagina, " +
                             "Descricao = @Descricao, Imagem = @Imagem, Status = @Status, " +
                             "Nota = @Nota " +
                             "WHERE Id = @Id";

                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@Nome", livro.Nome);
                    cmd.Parameters.AddWithValue("@Pagina", livro.Pagina);
                    cmd.Parameters.AddWithValue("@Descricao", livro.Descricao);
                    cmd.Parameters.AddWithValue("@Imagem", livro.Imagem);
                    cmd.Parameters.AddWithValue("@Status", livro.Status);
                    cmd.Parameters.AddWithValue("@Nota", livro.Nota); // <-- MODIFICAÇÃO
                    cmd.Parameters.AddWithValue("@Id", livro.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}