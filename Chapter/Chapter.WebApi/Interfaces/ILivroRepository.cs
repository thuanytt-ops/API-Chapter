using System.Collections.Generic;
using System.Threading.Tasks;
using Chapter.WebApi.Models;

namespace Chapter.WebApi.Interfaces
{
    /// <summary>
    /// Camada de acesso a dados dos livros.
    /// </summary>
    public interface ILivroRepository
    {
        Task<List<Livro>> ListarAsync();
        Task<Livro> BuscarPorIdAsync(int id);
        Task<bool> ExisteTituloAsync(string titulo, int? ignorarId = null);
        Task CadastrarAsync(Livro livro);
        Task AtualizarAsync(Livro livro);
        Task ExcluirAsync(Livro livro);
    }
}
