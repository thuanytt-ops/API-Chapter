using System.Threading.Tasks;
using Chapter.WebApi.Interfaces;
using Chapter.WebApi.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Chapter.WebApi.Controllers
{
    /// <summary>
    /// Autenticação de usuários.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class LoginController : ControllerBase
    {
        private readonly IAuthService _authService;

        public LoginController(IAuthService authService)
        {
            _authService = authService;
        }

        /// <summary>
        /// Autentica o usuário e devolve um token JWT.
        /// </summary>
        /// <param name="login">E-mail e senha.</param>
        /// <response code="200">Token JWT gerado.</response>
        /// <response code="400">Dados inválidos.</response>
        /// <response code="401">E-mail ou senha incorretos.</response>
        [HttpPost]
        [ProducesResponseType(typeof(TokenViewModel), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErroViewModel), StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<TokenViewModel>> Login(LoginViewModel login)
        {
            return Ok(await _authService.AutenticarAsync(login));
        }
    }
}
