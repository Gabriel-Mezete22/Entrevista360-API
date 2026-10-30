using System.Security.Claims;
using System.Text;
using Dominio.Entidades;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Api.Servicos;

public class TokenServico : ITokenServico
{
    private readonly IConfiguration _configuracao;

    public TokenServico(IConfiguration configuracao)
    {
        _configuracao = configuracao;
    }

    public string GerarToken(Usuario usuario)
    {
        var chave = _configuracao["Jwt:Chave"]!;
        var emissor = _configuracao["Jwt:Emissor"];
        var audiencia = _configuracao["Jwt:Audiencia"];
        var horas = int.Parse(_configuracao["Jwt:ExpiracaoEmHoras"]!);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, usuario.Email),
            new("nome", usuario.Nome),
        };

        var chaveSeguranca = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(chave));
        var credenciais = new SigningCredentials(chaveSeguranca, SecurityAlgorithms.HmacSha256);

        var descritor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Issuer = emissor,
            Audience = audiencia,
            Expires = DateTime.UtcNow.AddHours(horas),
            SigningCredentials = credenciais,
        };

        return new JsonWebTokenHandler().CreateToken(descritor);
    }
}
