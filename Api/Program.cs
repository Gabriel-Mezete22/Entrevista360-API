using System.Text;
using System.Text.Json.Serialization;
using Api.Servicos;
using Aplicacao;
using Aplicacao.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Repositorio;
using Repositorio.Contexto;
using Repositorio.Interfaces;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers()
    .AddJsonOptions(opcoes => opcoes.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<EntrevistaDbContext>(opcoes =>
    opcoes.UseSqlServer(builder.Configuration.GetConnectionString("Padrao")));

builder.Services.AddScoped<IUsuarioRepositorio, UsuarioRepositorio>();
builder.Services.AddScoped<IVagaRepositorio, VagaRepositorio>();
builder.Services.AddScoped<ICriterioRepositorio, CriterioRepositorio>();
builder.Services.AddScoped<ICandidatoRepositorio, CandidatoRepositorio>();
builder.Services.AddScoped<IEntrevistaRepositorio, EntrevistaRepositorio>();
builder.Services.AddScoped<IAvaliacaoRepositorio, AvaliacaoRepositorio>();

builder.Services.AddScoped<IUsuarioAplicacao, UsuarioAplicacao>();
builder.Services.AddScoped<IVagaAplicacao, VagaAplicacao>();
builder.Services.AddScoped<ICandidatoAplicacao, CandidatoAplicacao>();
builder.Services.AddScoped<IEntrevistaAplicacao, EntrevistaAplicacao>();
builder.Services.AddScoped<IAvaliacaoAplicacao, AvaliacaoAplicacao>();

builder.Services.AddSingleton<IArmazenamentoArquivos, ArmazenamentoLocalServico>();

builder.Services.AddScoped<ITokenServico, TokenServico>();

builder.Services.AddExceptionHandler<TratadorDeExcecoes>();
builder.Services.AddProblemDetails();

var origensPermitidas = builder.Configuration.GetSection("Cors:Origens").Get<string[]>()
                        ?? Array.Empty<string>();

builder.Services.AddCors(opcoes =>
{
    opcoes.AddDefaultPolicy(politica =>
    {
        politica.WithOrigins(origensPermitidas)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var chaveJwt = builder.Configuration["Jwt:Chave"];
if (string.IsNullOrWhiteSpace(chaveJwt) || chaveJwt.Length < 32)
{
    throw new InvalidOperationException("Configure 'Jwt:Chave' com pelo menos 32 caracteres.");
}

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opcoes =>
    {
        opcoes.MapInboundClaims = false;

        opcoes.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Emissor"],
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audiencia"],
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(chaveJwt)),
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
