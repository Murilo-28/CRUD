using Dominio;
using Repositorio;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;
using UI.Model;

namespace UI
{
    public partial class Principal : Window
    {
        public ObservableCollection<Usuario> Usuarios { get; set; }

        public Principal(string usuarioAtual)
        {
            InitializeComponent();

            BoxUsuarioAtual.Text = usuarioAtual;
            Usuarios = new ObservableCollection<Usuario>();
            this.DataContext = this;
        }

        private void BtnCadastroProduto(object sender, RoutedEventArgs e)
        {
            NovoProduto novoProduto = new NovoProduto();

            novoProduto.ShowDialog();
        }

        private void btnEditarProduto(object sender, RoutedEventArgs e)
        {
            Produto produto = (Produto)gridProdutos.SelectedItem;

            if (produto != null)
            {
                NovoProduto novoProduto = new NovoProduto(produto);

                novoProduto.ShowDialog();
            }
            else
            {
                MessageBox.Show("Selecione um item");
            }
        }

        private async void BtnConsultarProduto(object sender, RoutedEventArgs e)
        {
            ProdutoModel _pModel = new ProdutoModel();
            gridProdutos.ItemsSource = await _pModel.ListarProdutos();
        }

        private readonly UsuarioModel _usuarioModel = new UsuarioModel();

        private async Task CarregarUsuarios()
        {
            gridVendas.ItemsSource = await _usuarioModel.ListarUsuarios();
        }

        private void BtnFecharSistema(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private async void BtnConsultarUsuario(object sender, RoutedEventArgs e)
        {
            await CarregarUsuarios();
        }

        private async void BtnNovoUsuarioDialog(object sender, RoutedEventArgs e)
        {
            NovoUsuario tela = new NovoUsuario();
            bool? resultado = tela.ShowDialog();

            if (resultado == true)
            {
                UsuarioModel model = new UsuarioModel();
                gridUsuarios.ItemsSource = await model.ListarUsuarios();
            }
        }

        private void BtnConsultarVenda(object sender, RoutedEventArgs e)
        {
          
        }

        private void BtnNovaVendaDialog(object sender, RoutedEventArgs e)
        {
           
            MessageBox.Show("Abrir diálogo de Nova Venda");
        }

        private void gridUsuario_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {

        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            UsuarioModel uModel = new UsuarioModel();
            gridUsuarios.ItemsSource = await uModel.ListarUsuarios();
        }
    }
}