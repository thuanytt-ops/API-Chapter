using System.Collections.Generic;
using System.Threading.Tasks;
using Chapter.WebApi.Exceptions;
using Chapter.WebApi.Interfaces;
using Chapter.WebApi.Models;
using Chapter.WebApi.ViewModels;

namespace Chapter.WebApi.Services
{
    public class LivroService : ILivroService
    {
        private readonly ILivroRepository _repository;

        public LivroService(ILivroRepository repository)
        {
            _repository = repository;
        }

        public Task<List<Livro>> ListarAsync()
        {
            return _repository.ListarAsync();
        }

        public async Task<Livro> BuscarPorIdAsync(int id)
        {
            var livro = await _repository.BuscarPorIdAsync(id);

            if (livro == null)
            {
                throw new NotFoundException($"Livro com id {id} não foi encontrado.");
            }

            return livro;
        }

        public async Task<Livro> CadastrarAsync(LivroViewModel dados)
        {
            var titulo = dados.Titulo.Trim();

            if (await _repository.ExisteTituloAsync(titulo))
            {
                throw new ConflictException($"Já existe um livro cadastrado com o título '{titulo}'.");
            }

            var livro = new Livro
            {
                Titulo = titulo,
                QuantidadePaginas = dados.QuantidadePaginas,
                Disponivel = dados.Disponivel
            };

            await _repository.CadastrarAsync(livro);

            return livro;
        }

        public async Task<Livro> AtualizarAsync(int id, LivroViewModel dados)
        {
            var livro = await BuscarPorIdAsync(id);
            var titulo = dados.Titulo.Trim();

            if (await _repository.ExisteTituloAsync(titulo, id))
            {
                throw new ConflictException($"Já existe outro livro cadastrado com o título '{titulo}'.");
            }

            livro.Titulo = titulo;
            livro.QuantidadePaginas = dados.QuantidadePaginas;
            livro.Disponivel = dados.Disponivel;

            await _repository.AtualizarAsync(livro);

            return livro;
        }

        public async Task ExcluirAsync(int id)
        {
            var livro = await BuscarPorIdAsync(id);
            await _repository.ExcluirAsync(livro);
        }
    }
}
