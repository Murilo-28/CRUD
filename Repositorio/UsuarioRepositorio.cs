using Dominio;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Repositorio
{
    public class UsuarioRepositorio : IRepositorio<Usuario>
    {
        private readonly Context _context = new Context();

        public void Add(Usuario usuario)
        {
            _context.Usuarios.Add(usuario);
        }

        public void Delete(Usuario usuario)
        {
            _context.Usuarios.Remove(usuario);
        }

        public void Update(Usuario usuario)
        {
            _context.Usuarios.Update(usuario);
        }

        public async Task<bool> SaveChangesAsync()
        {
            return (await _context.SaveChangesAsync()) > 0;
        }

        public async Task<Usuario[]> GetAllAsync()
        {
            List<Usuario> lista = new List<Usuario>();

            using (SqlConnection conn = new SqlConnection(@"Server=TQR220391\SQLEXPRESS;Database=BancoWpf;User Id=tds;Password=tds123;"))
            {
                await conn.OpenAsync();

                string sql = "SELECT Id, Nome, Email, Senha FROM Usuario";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        Usuario u = new Usuario();

                        u.Id = reader.GetInt32(0);
                        u.Nome = reader.IsDBNull(1) ? "" : reader.GetString(1);
                        u.Email = reader.IsDBNull(2) ? "" : reader.GetString(2);
                        u.Senha = reader.IsDBNull(3) ? "" : reader.GetString(3);

                        lista.Add(u);
                    }
                }
            }

            return lista.ToArray();
        }

        public async Task<Usuario> GetByIdAsync(int usuarioId)
        {
            return await _context.Usuarios.Where(U => U.Id == usuarioId).FirstOrDefaultAsync();
        }

        public async Task<bool> AddIfEmailNotExist(Usuario usuario)
        {
            var emailexist = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Email == usuario.Email);

            if (emailexist != null)
                return false;

            _context.Usuarios.Add(usuario);

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<Usuario> GetByEmailSenhaAsync(Usuario usuario)
        {
            Usuario user = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == usuario.Email && u.Senha == usuario.Senha);

            return user;
        }

    }
}
