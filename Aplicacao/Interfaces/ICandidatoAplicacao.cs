using Dominio.Entidades;

namespace Aplicacao.Interfaces;

public interface ICandidatoAplicacao
{
    Task<IEnumerable<Candidato>> ObterTodosAsync(int idUsuario);
    Task<Candidato?> ObterPorIdAsync(int id, int idUsuario);
    Task<Candidato> CriarAsync(int idUsuario, Candidato candidato);
    Task<bool> AtualizarAsync(int idUsuario, Candidato candidato);

    Task<bool> ExcluirAsync(int id, int idUsuario);
}
