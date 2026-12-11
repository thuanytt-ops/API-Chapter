namespace Chapter.WebApi.Settings
{
    /// <summary>
    /// Configurações do token JWT (seção "Jwt" do appsettings.json).
    /// </summary>
    public class JwtSettings
    {
        public string Chave { get; set; }
        public string Emissor { get; set; }
        public string Audiencia { get; set; }
        public int ExpiracaoEmMinutos { get; set; } = 60;
    }
}
