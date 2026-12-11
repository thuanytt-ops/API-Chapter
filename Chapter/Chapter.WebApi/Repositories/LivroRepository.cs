using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Chapter.WebApi.Contexts;
using Chapter.WebApi.Interfaces;
using Chapter.WebApi.Models;
using Microsoft.EntityFrameworkCore;

namespace Chapter.WebApi.Repositories
{
    public class LivroRepository : ILivroRepository
    {
        private readonly ChapterContext _context;

        public LivroRepository(ChapterContext context)
        {
            _context = context;
        }

        public Task<List<Livro>> ListarAsync()
        {
            return _context.Livros
                .AsNoTracking()
                .OrderBy(l => l.Id)
                .ToListAsync();
        }

        public Task<Livro> BuscarPorIdAsync(int id)
        {
            return _context.Livros.FirstOrDefaultAsync(l => l.Id == id);
        }

        public Task<bool> ExisteTituloAsync(string titulo, int? ignorarId = null)
        {
            var consulta = _context.Livros.Where(l => l.Titulo == titulo);

            if (ignorarId.HasValue)
            {
                var id = ignorarId.Value;
                consulta = consulta.Where(l => l.Id != id);
            }

            return consulta.AnyAsync();
        }

        public async Task CadastrarAsync(Livro livro)
        {
            _context.Livros.Add(livro);
            await _context.SaveChangesAsync();
        }

        public async Task AtualizarAsync(Livro livro)
        {
            _context.Livros.Update(livro);
            await _context.SaveChangesAsync();
        }

        public async Task ExcluirAsync(Livro livro)
        {
            _context.Livros.Remove(livro);
            await _context.SaveChangesAsync();
        }
    }
}
