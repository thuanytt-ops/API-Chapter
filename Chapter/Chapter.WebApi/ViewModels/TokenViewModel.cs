using System;

namespace Chapter.WebApi.ViewModels
{
    /// <summary>
    /// Token JWT devolvido após o login.
    /// </summary>
    public class TokenViewModel
    {
        /// <summary>Token JWT para o cabeçalho Authorization: Bearer.</summary>
        public string Token { get; set; }

        /// <summary>Data/hora (UTC) em que o token expira.</summary>
        public DateTime ExpiraEm { get; set; }
    }
}
