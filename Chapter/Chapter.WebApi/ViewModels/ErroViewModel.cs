namespace Chapter.WebApi.ViewModels
{
    /// <summary>
    /// Formato padrão das respostas de erro da API.
    /// </summary>
    public class ErroViewModel
    {
        /// <summary>Código de status HTTP.</summary>
        public int Status { get; set; }

        /// <summary>Mensagem descrevendo o erro.</summary>
        public string Mensagem { get; set; }
    }
}
