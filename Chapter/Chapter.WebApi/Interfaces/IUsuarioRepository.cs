using System.Threading.Tasks;
using Chapter.WebApi.Models;

namespace Chapter.WebApi.Interfaces
{
    public interface IUsuarioRepository
    {
        Task<Usuario> BuscarPorCredenciaisAsync(string email, string senha);
    }
}
