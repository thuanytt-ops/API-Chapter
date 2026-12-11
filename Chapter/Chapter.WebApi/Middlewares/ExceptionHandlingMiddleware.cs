using System;
using System.Threading.Tasks;
using Chapter.WebApi.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Chapter.WebApi.Middlewares
{
    /// <summary>
    /// Captura as exceções lançadas pela aplicação e as converte em respostas HTTP adequadas.
    /// </summary>
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (ApiException ex)
            {
                // Erro esperado (404, 409, 401...): mensagem clara para o cliente.
                _logger.LogWarning(ex, "Erro tratado: {Mensagem}", ex.Message);
                await ResponderAsync(context, ex.StatusCode, ex.Message);
            }
            catch (Exception ex)
            {
                // Erro inesperado: registra o detalhe no log e devolve mensagem genérica.
                _logger.LogError(ex, "Erro não tratado ao processar a requisição.");
                await ResponderAsync(context, 500, "Ocorreu um erro interno. Tente novamente mais tarde.");
            }
        }

        private static Task ResponderAsync(HttpContext context, int status, string mensagem)
        {
            if (context.Response.HasStarted)
            {
                // Não é possível alterar uma resposta que já começou a ser enviada.
                return Task.CompletedTask;
            }

            context.Response.Clear();
            return RespostaErro.EscreverAsync(context.Response, status, mensagem);
        }
    }
}
