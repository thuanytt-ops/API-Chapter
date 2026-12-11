using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Chapter.WebApi.Exceptions;
using Chapter.WebApi.Interfaces;
using Chapter.WebApi.Settings;
using Chapter.WebApi.ViewModels;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Chapter.WebApi.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly JwtSettings _jwt;

        public AuthService(IUsuarioRepository usuarioRepository, IOptions<JwtSettings> jwt)
        {
            _usuarioRepository = usuarioRepository;
            _jwt = jwt.Value;
        }

        public async Task<TokenViewModel> AutenticarAsync(LoginViewModel login)
        {
            var usuario = await _usuarioRepository.BuscarPorCredenciaisAsync(login.Email, login.Senha);

            if (usuario == null)
            {
                throw new CredenciaisInvalidasException();
            }

            var expiraEm = DateTime.UtcNow.AddMinutes(_jwt.ExpiracaoEmMinutos);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Email, usuario.Email),
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString())
            };

            var chave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Chave));
            var credenciais = new SigningCredentials(chave, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _jwt.Emissor,
                audience: _jwt.Audiencia,
                claims: claims,
                expires: expiraEm,
                signingCredentials: credenciais);

            return new TokenViewModel
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                ExpiraEm = expiraEm
            };
        }
    }
}
