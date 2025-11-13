using System;
using System.Windows.Forms;

namespace PageSort
{
    public partial class Frm_Tutorial : Form
    {
        // 1. O construtor com a linha obrigatória
        public Frm_Tutorial()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        // 2. O evento do seu botão "Fechar" ou "Entendido"
        // (Assumindo que o nome do seu botão é 'btnFechar')
        private void btnFechar_Click(object sender, EventArgs e)
        {
            // Adiciona a ação para fechar esta tela
            this.Close();
        }
    }
}