using System;

namespace Chapter.WebApi.Exceptions
{
    /// <summary>
    /// Exceção base das situações de erro esperadas da API.
    /// Carrega o código HTTP que deve ser devolvido ao cliente.
    /// </summary>
    public abstract class ApiException : Exception
    {
        public int StatusCode { get; }

        protected ApiException(int statusCode, string mensagem) : base(mensagem)
        {
            StatusCode = statusCode;
        }
    }

    /// <summary>Recurso não encontrado (404).</summary>
    public class NotFoundException : ApiException
    {
        public NotFoundException(string mensagem) : base(404, mensagem)
        {
        }
    }

    /// <summary>Conflito com dados já existentes (409).</summary>
    public class ConflictException : ApiException
    {
        public ConflictException(string mensagem) : base(409, mensagem)
        {
        }
    }

    /// <summary>Login com e-mail ou senha incorretos (401).</summary>
    public class CredenciaisInvalidasException : ApiException
    {
        public CredenciaisInvalidasException() : base(401, "E-mail ou senha inválidos.")
        {
        }
    }
}
