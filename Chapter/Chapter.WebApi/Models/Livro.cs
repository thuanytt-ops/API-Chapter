namespace Chapter.WebApi.Models
{
    /// <summary>
    /// Livro cadastrado no Chapter.
    /// </summary>
    public class Livro
    {
        /// <summary>Identificador do livro (gerado pelo banco).</summary>
        public int Id { get; set; }

        /// <summary>Título do livro (máximo de 150 caracteres).</summary>
        public string Titulo { get; set; }

        /// <summary>Quantidade de páginas.</summary>
        public int? QuantidadePaginas { get; set; }

        /// <summary>Indica se o livro está disponível.</summary>
        public bool? Disponivel { get; set; }
    }
}
