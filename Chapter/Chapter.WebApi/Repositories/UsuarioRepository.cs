using System.Threading.Tasks;
using Chapter.WebApi.Contexts;
using Chapter.WebApi.Interfaces;
using Chapter.WebApi.Models;
using Microsoft.EntityFrameworkCore;

namespace Chapter.WebApi.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly ChapterContext _context;

        public UsuarioRepository(ChapterContext context)
        {
            _context = context;
        }

        public Task<Usuario> BuscarPorCredenciaisAsync(string email, string senha)
        {
            // Consulta parametrizada pelo EF Core (sem concatenar texto em SQL).
            return _context.Usuarios
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Email == email && u.Senha == senha);
        }
    }
}
