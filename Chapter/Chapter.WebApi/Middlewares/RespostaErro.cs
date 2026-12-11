using System.Text.Json;
using System.Threading.Tasks;
using Chapter.WebApi.ViewModels;
using Microsoft.AspNetCore.Http;

namespace Chapter.WebApi.Middlewares
{
    /// <summary>
    /// Escreve respostas de erro em JSON no formato padrão da API.
    /// </summary>
    public static class RespostaErro
    {
        private static readonly JsonSerializerOptions Opcoes = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        public static Task EscreverAsync(HttpResponse response, int status, string mensagem)
        {
            response.StatusCode = status;
            response.ContentType = "application/json; charset=utf-8";

            var corpo = JsonSerializer.Serialize(
                new ErroViewModel { Status = status, Mensagem = mensagem },
                Opcoes);

            return response.WriteAsync(corpo);
        }
    }
}
