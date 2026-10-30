using Dominio.Entidades;

namespace Aplicacao.Interfaces;

public interface IVagaAplicacao
{
    Task<IEnumerable<Vaga>> ObterTodasAsync(int idUsuario);
    Task<Vaga?> ObterPorIdAsync(int id, int idUsuario);

    Task<Vaga> CriarAsync(int idUsuario, Vaga vaga);

    Task<bool> AtualizarAsync(int idUsuario, Vaga vaga);

    Task<bool> ExcluirAsync(int id, int idUsuario);

    Task<Criterio?> AdicionarCriterioAsync(int idUsuario, int idVaga, Criterio criterio);
    Task<bool> AtualizarCriterioAsync(int idUsuario, int idVaga, Criterio criterio);
    Task<bool> ExcluirCriterioAsync(int idUsuario, int idVaga, int idCriterio);
}
