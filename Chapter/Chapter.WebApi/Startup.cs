using System;
using System.IO;
using System.Reflection;
using System.Text;
using Chapter.WebApi.Contexts;
using Chapter.WebApi.Interfaces;
using Chapter.WebApi.Middlewares;
using Chapter.WebApi.Repositories;
using Chapter.WebApi.Services;
using Chapter.WebApi.Settings;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

namespace Chapter.WebApi
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        public void ConfigureServices(IServiceCollection services)
        {
            // Banco de dados
            services.AddDbContext<ChapterContext>(options =>
                options.UseSqlServer(Configuration.GetConnectionString("ChapterConnection")));

            services.AddControllers();

            // Configuração do JWT
            var jwtSection = Configuration.GetSection("Jwt");
            var jwt = jwtSection.Get<JwtSettings>();

            if (jwt == null || string.IsNullOrWhiteSpace(jwt.Chave) || jwt.Chave.Length < 32)
            {
                throw new InvalidOperationException(
                    "Configure a seção 'Jwt' no appsettings.json com uma 'Chave' de pelo menos 32 caracteres.");
            }

            services.Configure<JwtSettings>(jwtSection);

            // Autenticação (quem é o usuário) via token JWT
            services
                .AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                })
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = jwt.Emissor,
                        ValidAudience = jwt.Audiencia,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Chave)),
                        ClockSkew = TimeSpan.Zero
                    };

                    // Respostas de erro de autenticação/autorização em JSON padronizado
                    options.Events = new JwtBearerEvents
                    {
                        OnChallenge = context =>
                        {
                            context.HandleResponse();
                            return RespostaErro.EscreverAsync(
                                context.Response,
                                401,
                                "Não autenticado. Informe um token JWT válido no cabeçalho Authorization.");
                        },
                        OnForbidden = context =>
                            RespostaErro.EscreverAsync(
                                context.Response,
                                403,
                                "Você não tem permissão para acessar este recurso.")
                    };
                });

            // Injeção de dependência das camadas
            services.AddScoped<ILivroRepository, LivroRepository>();
            services.AddScoped<IUsuarioRepository, UsuarioRepository>();
            services.AddScoped<ILivroService, LivroService>();
            services.AddScoped<IAuthService, AuthService>();

            // Swagger
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Chapter API",
                    Version = "v1",
                    Description = "API do aplicativo Chapter para cadastro e gerenciamento de livros."
                });

                var arquivoXml = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                c.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, arquivoXml));

                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Description = "Informe apenas o token JWT obtido em POST /api/login.",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT"
                });

                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        new string[] { }
                    }
                });
            });
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            // Primeiro da fila: captura qualquer exceção lançada nas camadas abaixo
            app.UseMiddleware<ExceptionHandlingMiddleware>();

            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "Chapter API v1");
                c.RoutePrefix = string.Empty; // Swagger na raiz: https://localhost:5001/
            });

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
