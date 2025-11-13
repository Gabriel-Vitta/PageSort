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
        // (Propriedades privadas)
        private Frm_Menu menu;
        private Livro _livroParaEditar;
        private string _caminhoNovaImagemSelecionada = null;

        private bool _isUpdatingNota = false; // <-- ADICIONEI ESTA LINHA

        // (Construtor "Novo")
        public Form1(Frm_Menu menuPrincipal)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.menu = menuPrincipal;
            _livroParaEditar = null;
            txt_nome.BackColor = ColorTranslator.FromHtml("#6F422F");
            txt_desc.BackColor = ColorTranslator.FromHtml("#6F422F");
            numPagina.BackColor = ColorTranslator.FromHtml("#6F422F");
            txt_nota.BackColor = ColorTranslator.FromHtml("#6F422F");
            cbox_status.BackColor = ColorTranslator.FromHtml("#6F422F");
            checkBox1.BackColor = ColorTranslator.FromHtml("#6F422F");
        }

        // (Construtor "Editar")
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
                txt_nota.Text = _livroParaEditar.Nota.ToString();

                if (_livroParaEditar.Pagina > 0)
                {
                    checkBox1.Checked = false;
                }
                else
                {
                    checkBox1.Checked = true;
                }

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
                checkBox1_CheckedChanged(null, null);
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                numPagina.Enabled = false;
                numPagina.Value = 0;
                txt_nota.Enabled = false;
                txt_nota.Text = "0";
            }
            else
            {
                numPagina.Enabled = true;
                txt_nota.Enabled = true;
            }
        }

        private void button1_Click(object sender, EventArgs e) // Botão "Procurar Imagem"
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
                // (Lógica de salvar imagem - sem alteração)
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
                MessageBox.Show("Selecione uma imagem válida.");
                return;
            }

            // --- 4. Atualizar o resto dos dados ---
            livroParaSalvar.Nome = txt_nome.Text;
            livroParaSalvar.Descricao = txt_desc.Text;
            livroParaSalvar.Status = cbox_status.SelectedItem.ToString();

            if (checkBox1.Checked)
            {
                livroParaSalvar.Pagina = 0;
                livroParaSalvar.Nota = 0;
            }
            else
            {
                livroParaSalvar.Pagina = (int)numPagina.Value;

                // <-- LÓGICA DE LIMITE DE NOTA (VALIDAÇÃO FINAL) ADICIONADA AQUI -->
                int.TryParse(txt_nota.Text, out int nota);

                if (nota > 10)
                {
                    MessageBox.Show("A nota foi corrigida para 10, que é o valor máximo.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    nota = 10;
                }
                else if (nota < 0)
                {
                    nota = 0;
                }
                livroParaSalvar.Nota = nota;
                // <-- FIM DA MODIFICAÇÃO -->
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

        private void button2_Click_1(object sender, EventArgs e) // (Seu botão "Voltar")
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        // --- Eventos do txt_nota ---

        private void txt_nota_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            // (Bloqueia letras - sem alteração)
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // <-- NOVO EVENTO ADICIONADO AQUI -->
        private void txt_nota_TextChanged(object sender, EventArgs e)
        {
            // (Impede o valor de ser digitado acima de 10)
            if (_isUpdatingNota) return;

            if (int.TryParse(txt_nota.Text, out int nota))
            {
                if (nota > 10)
                {
                    _isUpdatingNota = true;
                    txt_nota.Text = "10";
                    txt_nota.SelectionStart = txt_nota.Text.Length;
                    _isUpdatingNota = false;
                }
            }
        }

        // --- Métodos Auxiliares (sem alteração) ---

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
    }


    // ==========================================================
    // (CLASSES Livro e LivroDAO - Sem alteração)
    // ==========================================================
    public class Livro
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public int Pagina { get; set; }
        public string Descricao { get; set; }
        public string Imagem { get; set; }
        public string Status { get; set; }
        public int Nota { get; set; }
        public bool isAtivo { get; set; }
    }

    public class LivroDAO
    {
        private string _conexao = "server=localhost;uid=root;database=PageSort";

        public void Inserir(Livro livro)
        {
            // (Sem alteração)
            // O banco de dados vai definir 'isAtivo' como 1 (DEFAULT)
            using (MySqlConnection con = new MySqlConnection(_conexao))
            {
                con.Open();
                string sql = "INSERT INTO livros (Nome, Pagina, Descricao, Imagem, Status, Nota) VALUES (@Nome, @Pagina, @Descricao, @Imagem, @Status, @Nota)";
                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@Nome", livro.Nome);
                    cmd.Parameters.AddWithValue("@Pagina", livro.Pagina);
                    cmd.Parameters.AddWithValue("@Descricao", livro.Descricao);
                    cmd.Parameters.AddWithValue("@Imagem", livro.Imagem);
                    cmd.Parameters.AddWithValue("@Status", livro.Status);
                    cmd.Parameters.AddWithValue("@Nota", livro.Nota);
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

                // <-- MODIFICAÇÃO: Mostra apenas livros ativos -->
                string sql = "SELECT * FROM livros WHERE isAtivo = 1";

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
                            Nota = reader.IsDBNull(reader.GetOrdinal("Nota")) ? 0 : reader.GetInt32("Nota"),

                            // <-- MODIFICAÇÃO: Lê o status 'isAtivo' -->
                            // (Se o seu BD der erro aqui, pode ser reader.GetInt32("isAtivo") == 1)
                            isAtivo = reader.GetBoolean("isAtivo")
                        };
                        lista.Add(l);
                    }
                }
            }
            return lista;
        }

        // <-- MODIFICAÇÃO: 'Excluir' agora é 'MarcarComoExcluido' -->
        public void MarcarComoExcluido(int id)
        {
            using (MySqlConnection con = new MySqlConnection(_conexao))
            {
                con.Open();
                // <-- MODIFICAÇÃO: Não usamos DELETE, usamos UPDATE -->
                string sql = "UPDATE livros SET isAtivo = 0 WHERE Id = @Id";
                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // <-- NOVO MÉTODO: Para sua futura tela de Lixeira -->
        public void Restaurar(int id)
        {
            using (MySqlConnection con = new MySqlConnection(_conexao))
            {
                con.Open();
                string sql = "UPDATE livros SET isAtivo = 1 WHERE Id = @Id";
                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // <-- NOVO MÉTODO: Para sua futura tela de Lixeira -->
        public List<Livro> ListarExcluidos()
        {
            List<Livro> lista = new List<Livro>();
            using (MySqlConnection con = new MySqlConnection(_conexao))
            {
                con.Open();
                string sql = "SELECT * FROM livros WHERE isAtivo = 0";

                // (O resto do código é igual ao ListarTodos...)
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
                            Nota = reader.IsDBNull(reader.GetOrdinal("Nota")) ? 0 : reader.GetInt32("Nota"),
                            isAtivo = reader.GetBoolean("isAtivo")
                        };
                        lista.Add(l);
                    }
                }
            }
            return lista;
        }


        public void Atualizar(Livro livro)
        {
            // (Sem alteração)
            // A atualização de 'isAtivo' é feita por métodos separados
            using (MySqlConnection con = new MySqlConnection(_conexao))
            {
                con.Open();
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
                    cmd.Parameters.AddWithValue("@Nota", livro.Nota);
                    cmd.Parameters.AddWithValue("@Id", livro.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}