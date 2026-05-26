using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using UI.Model;

namespace UI
{
    /// <summary>
    /// Interação lógica para NovoUsuario.xam
    /// </summary>
   public partial class NovoUsuario : Window
    {
        public NovoUsuario()
        {
            InitializeComponent();
        }

        private void boxCodBarras_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
        }

        private async void btnConfirmarUsuario(object sender, RoutedEventArgs e)
        {
            try
            {
                string nome = txtNome.Text;
                string email = txtEmail.Text;
                string senha = txtSenha.Text;

                if (string.IsNullOrWhiteSpace(nome) ||
                    string.IsNullOrWhiteSpace(email) ||
                    string.IsNullOrWhiteSpace(senha))
                {
                    MessageBox.Show("Preencha todos os campos!");
                    return;
                }

                UsuarioModel usuarioModel = new UsuarioModel();

                bool sucesso = await usuarioModel.CriarUsuario(nome, email, senha);

                if (sucesso)
                {
                    MessageBox.Show("Usuário cadastrado com sucesso!");

                    this.DialogResult = true;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Email já cadastrado!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
