using System.Collections.Generic;
using System.Threading.Tasks;
using Chapter.WebApi.Models;
using Chapter.WebApi.ViewModels;

namespace Chapter.WebApi.Interfaces
{
    /// <summary>
    /// Camada de regras de negócio dos livros.
    /// </summary>
    public interface ILivroService
    {
        Task<List<Livro>> ListarAsync();
        Task<Livro> BuscarPorIdAsync(int id);
        Task<Livro> CadastrarAsync(LivroViewModel dados);
        Task<Livro> AtualizarAsync(int id, LivroViewModel dados);
        Task ExcluirAsync(int id);
    }
}
