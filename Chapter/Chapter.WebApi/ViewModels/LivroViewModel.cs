using System.ComponentModel.DataAnnotations;

namespace Chapter.WebApi.ViewModels
{
    /// <summary>
    /// Dados enviados para cadastrar ou atualizar um livro.
    /// </summary>
    public class LivroViewModel
    {
        /// <summary>Título do livro.</summary>
        [Required(ErrorMessage = "O título é obrigatório.")]
        [StringLength(150, ErrorMessage = "O título deve ter no máximo 150 caracteres.")]
        public string Titulo { get; set; }

        /// <summary>Quantidade de páginas (maior que zero).</summary>
        [Range(1, int.MaxValue, ErrorMessage = "A quantidade de páginas deve ser maior que zero.")]
        public int? QuantidadePaginas { get; set; }

        /// <summary>Indica se o livro está disponível.</summary>
        public bool? Disponivel { get; set; }
    }
}
