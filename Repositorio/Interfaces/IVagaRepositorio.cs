using Dominio.Entidades;

namespace Repositorio.Interfaces;

public interface IVagaRepositorio
{
    Task<IEnumerable<Vaga>> ObterTodasAsync(int idUsuario);

    Task<Vaga?> ObterPorIdAsync(int id, int idUsuario);

    Task<Vaga> CriarAsync(Vaga vaga);
    Task<bool> AtualizarAsync(Vaga vaga);
    Task<bool> ExcluirAsync(int id);
    Task<bool> PossuiEntrevistasAsync(int id);
}
