namespace Chapter.WebApi.Models
{
    /// <summary>
    /// Usuário com permissão para acessar os recursos protegidos da API.
    /// </summary>
    public class Usuario
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string Senha { get; set; }
    }
}
