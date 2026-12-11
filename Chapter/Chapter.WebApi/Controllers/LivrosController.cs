using System.Collections.Generic;
using System.Threading.Tasks;
using Chapter.WebApi.Interfaces;
using Chapter.WebApi.Models;
using Chapter.WebApi.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Chapter.WebApi.Controllers
{
    /// <summary>
    /// Consulta, cadastro, atualização e exclusão de livros.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class LivrosController : ControllerBase
    {
        private readonly ILivroService _service;

        public LivrosController(ILivroService service)
        {
            _service = service;
        }

        /// <summary>
        /// Lista todos os livros.
        /// </summary>
        /// <response code="200">Lista de livros (pode estar vazia).</response>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<Livro>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<Livro>>> Listar()
        {
            return Ok(await _service.ListarAsync());
        }

        /// <summary>
        /// Busca um livro pelo id.
        /// </summary>
        /// <param name="id">Id do livro.</param>
        /// <response code="200">Livro encontrado.</response>
        /// <response code="404">Livro não encontrado.</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(Livro), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErroViewModel), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Livro>> BuscarPorId(int id)
        {
            return Ok(await _service.BuscarPorIdAsync(id));
        }

        /// <summary>
        /// Cadastra um novo livro. Requer autenticação.
        /// </summary>
        /// <param name="dados">Dados do livro.</param>
        /// <response code="201">Livro cadastrado.</response>
        /// <response code="400">Dados inválidos.</response>
        /// <response code="401">Token ausente ou inválido.</response>
        /// <response code="409">Já existe um livro com o mesmo título.</response>
        [HttpPost]
        [Authorize]
        [ProducesResponseType(typeof(Livro), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErroViewModel), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErroViewModel), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<Livro>> Cadastrar(LivroViewModel dados)
        {
            var livro = await _service.CadastrarAsync(dados);
            return CreatedAtAction(nameof(BuscarPorId), new { id = livro.Id }, livro);
        }

        /// <summary>
        /// Atualiza um livro existente. Requer autenticação.
        /// </summary>
        /// <param name="id">Id do livro.</param>
        /// <param name="dados">Novos dados do livro.</param>
        /// <response code="200">Livro atualizado.</response>
        /// <response code="400">Dados inválidos.</response>
        /// <response code="401">Token ausente ou inválido.</response>
        /// <response code="404">Livro não encontrado.</response>
        /// <response code="409">Já existe outro livro com o mesmo título.</response>
        [HttpPut("{id}")]
        [Authorize]
        [ProducesResponseType(typeof(Livro), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErroViewModel), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErroViewModel), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErroViewModel), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<Livro>> Atualizar(int id, LivroViewModel dados)
        {
            return Ok(await _service.AtualizarAsync(id, dados));
        }

        /// <summary>
        /// Exclui um livro. Requer autenticação.
        /// </summary>
        /// <param name="id">Id do livro.</param>
        /// <response code="204">Livro excluído.</response>
        /// <response code="401">Token ausente ou inválido.</response>
        /// <response code="404">Livro não encontrado.</response>
        [HttpDelete("{id}")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ErroViewModel), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErroViewModel), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Excluir(int id)
        {
            await _service.ExcluirAsync(id);
            return NoContent();
        }
    }
}
