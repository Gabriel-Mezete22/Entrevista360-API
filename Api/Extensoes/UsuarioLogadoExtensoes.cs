using System.Security.Claims;

namespace Api.Extensoes;

public static class UsuarioLogadoExtensoes
{
    public static int ObterIdUsuario(this ClaimsPrincipal usuario)
    {
        var valor = usuario.FindFirst("sub")?.Value
                    ?? usuario.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(valor, out var id))
        {
            throw new UnauthorizedAccessException("O token não identifica o usuário.");
        }

        return id;
    }
}
