# Chapter API

API REST em ASP.NET Core 3.1 (compatível com o Visual Studio 2019) para cadastro e gerenciamento de livros, com SQL Server, autenticação JWT e documentação Swagger.

## Como executar

1. **Banco de dados:** abra `Database/db.sql` no SSMS ou Azure Data Studio e execute o script inteiro. Ele cria o banco `Chapter`, as tabelas `Livros` e `Usuarios` e um usuário de teste.
2. **Connection string:** ajuste `ConnectionStrings:ChapterConnection` em `Chapter.WebApi/appsettings.json` para a sua instância. O padrão é `Server=localhost\SQLEXPRESS;Database=Chapter;Trusted_Connection=True;`. Com login e senha do SQL Server, use `Server=localhost;Database=Chapter;User Id=sa;Password=SUA_SENHA;`.
3. **Rodar:** abra `Chapter.sln` no Visual Studio 2019 e pressione F5. O Swagger abre na raiz (`https://localhost:5001/`).

Requisito: SDK do .NET Core 3.1 (instalado junto com o Visual Studio 2019).

## Usuário de teste

Criado pelo `db.sql`: `email@sp.br` / `1234`.

## Endpoints

| Método | Rota | Acesso | Sucesso | Erros |
|---|---|---|---|---|
| POST | `/api/login` | Público | 200 (token JWT) | 400, 401 |
| GET | `/api/livros` | Público | 200 | |
| GET | `/api/livros/{id}` | Público | 200 | 404 |
| POST | `/api/livros` | **Autenticado** | 201 | 400, 401, 409 |
| PUT | `/api/livros/{id}` | **Autenticado** | 200 | 400, 401, 404, 409 |
| DELETE | `/api/livros/{id}` | **Autenticado** | 204 | 401, 404 |

Erros esperados seguem o formato `{ "status": 404, "mensagem": "Livro com id 99 não foi encontrado." }`. Erros inesperados devolvem 500 com mensagem genérica (o detalhe fica só no log).

## Testando

1. `POST /api/login` com `{ "email": "email@sp.br", "senha": "1234" }` e copie o `token`.
2. No Swagger, clique em **Authorize** e cole o token. No Insomnia/Postman, use o cabeçalho `Authorization: Bearer <token>`.
3. Chame `DELETE /api/livros/1` sem token (retorna 401) e depois com token (retorna 204).

Exemplo de corpo para POST/PUT:

```json
{ "titulo": "Titulo C", "quantidadePaginas": 300, "disponivel": true }
```

## Arquitetura em camadas

```
Controllers   -> recebem HTTP e devolvem status codes
Services      -> regras de negócio e lançamento de exceções (404, 409, 401)
Interfaces    -> contratos entre as camadas (injeção de dependência)
Repositories  -> acesso a dados (Entity Framework Core)
Contexts      -> ChapterContext (mapeamento das tabelas)
Models        -> entidades (Livro, Usuario)
ViewModels    -> objetos de entrada/saída (LivroViewModel, LoginViewModel, TokenViewModel, ErroViewModel)
Exceptions    -> exceções de domínio com código HTTP
Middlewares   -> ExceptionHandlingMiddleware: captura exceções e padroniza a resposta
Settings      -> JwtSettings
```

## Observações de segurança

- A chave do JWT em `appsettings.json` é só para desenvolvimento. Em produção, use variáveis de ambiente ou user-secrets.
- O `db.sql` fornecido guarda a senha em texto puro. Em um projeto real, armazene um hash (por exemplo, BCrypt).
- A autorização atual é: apenas usuários autenticados podem cadastrar, alterar e excluir. Como a tabela `Usuarios` não tem perfil/papel, não há distinção entre tipos de usuário.
