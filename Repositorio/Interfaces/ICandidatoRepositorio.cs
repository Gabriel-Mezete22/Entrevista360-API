using Dominio.Entidades;

namespace Repositorio.Interfaces;

public interface ICandidatoRepositorio
{
    Task<IEnumerable<Candidato>> ObterTodosAsync(int idUsuario);
    Task<Candidato?> ObterPorIdAsync(int id, int idUsuario);
    Task<Candidato> CriarAsync(Candidato candidato);
    Task<bool> AtualizarAsync(Candidato candidato);
    Task<bool> ExcluirAsync(int id);
    Task<bool> PossuiEntrevistasAsync(int id);
}
