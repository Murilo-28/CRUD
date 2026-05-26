using System.Windows;
using UI.Model;

namespace UI
{
    public partial class Cadastro : Window
    {
        public System.Windows.Controls.TextBox boxHorario { get; set; }

        public Cadastro()
        {
            InitializeComponent();
        }

        private async void btnCadastro(object sender, RoutedEventArgs e)
        {
            IsEnabled = false;

            try
            {
                UsuarioModel uModel = new UsuarioModel();

                if (boxPass.Password != boxReptPass.Password ||
                    string.IsNullOrWhiteSpace(boxEmail.Text) ||
                    string.IsNullOrWhiteSpace(boxNome.Text) ||
                    string.IsNullOrWhiteSpace(boxPass.Password))
                {
                    MessageBox.Show("Campos inválidos",
                        "Erro", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                bool emailValido = await uModel.CriarUsuario(
                    boxNome.Text,
                    boxEmail.Text,
                    boxPass.Password
                );

                if (emailValido)
                {
                    MessageBox.Show("Cadastrado com sucesso!",
                        "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);

                    this.Close();
                }
                else
                {
                    MessageBox.Show("Email já cadastrado!",
                        "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            finally
            {
                IsEnabled = true;
            }
        }
    }
}
