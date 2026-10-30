using Dominio.Entidades;

namespace Api.Servicos;

public interface ITokenServico
{
    string GerarToken(Usuario usuario);
}
