using System.ComponentModel.DataAnnotations;

namespace Chapter.WebApi.ViewModels
{
    /// <summary>
    /// Credenciais para autenticação.
    /// </summary>
    public class LoginViewModel
    {
        /// <summary>E-mail do usuário.</summary>
        [Required(ErrorMessage = "O e-mail é obrigatório.")]
        [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
        public string Email { get; set; }

        /// <summary>Senha do usuário.</summary>
        [Required(ErrorMessage = "A senha é obrigatória.")]
        public string Senha { get; set; }
    }
}
