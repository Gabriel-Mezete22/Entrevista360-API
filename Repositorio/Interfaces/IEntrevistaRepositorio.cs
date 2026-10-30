using Dominio.Entidades;

namespace Repositorio.Interfaces;

public interface IEntrevistaRepositorio
{
    Task<IEnumerable<Entrevista>> ObterTodasAsync(int idUsuario, int? idVaga);

    Task<Entrevista?> ObterPorIdAsync(int id, int idUsuario);

    Task<Entrevista> CriarAsync(Entrevista entrevista);
    Task<bool> ExcluirAsync(int id);
}
