using System.Threading.Tasks;
using Chapter.WebApi.ViewModels;

namespace Chapter.WebApi.Interfaces
{
    public interface IAuthService
    {
        Task<TokenViewModel> AutenticarAsync(LoginViewModel login);
    }
}
