using Dominio;
using Repositorio;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace UI.Model
{
    public class UsuarioModel
    {
        private readonly UsuarioRepositorio _usuarioRepositorio = new UsuarioRepositorio();

        public async Task<List<Usuario>> ListarUsuarios()
        {
            Usuario[] usuarios = await _usuarioRepositorio.GetAllAsync();
            return new List<Usuario>(usuarios);
        }

        public async Task<bool> CriarUsuario(string nome, string email, string senha)
        {
            string senhaCriptografada = Codificar(senha);

            Usuario novoUsuario = new Usuario
            {
                Nome = nome,
                Email = email,
                Senha = senhaCriptografada,
            };

            return await _usuarioRepositorio.AddIfEmailNotExist(novoUsuario);
        }

        public async Task<string> Entrar(string email, string senha)
        {
            string senhaCriptografada = Codificar(senha);

            Usuario usuario = await _usuarioRepositorio
                .GetByEmailSenhaAsync(new Usuario { Email = email, Senha = senhaCriptografada });

            if (usuario != null)
                return usuario.Nome;

            return string.Empty;
        }

        public static string Codificar(string texto)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(texto);
                byte[] hash = md5.ComputeHash(bytes);

                StringBuilder sb = new StringBuilder();
                foreach (byte b in hash)
                {
                    sb.Append(b.ToString("X2"));
                }

                return sb.ToString();
            }
        }
    }
}
