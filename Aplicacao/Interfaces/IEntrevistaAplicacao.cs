using Aplicacao.Modelos;
using Dominio.Entidades;

namespace Aplicacao.Interfaces;

public interface IEntrevistaAplicacao
{
    Task<IEnumerable<Entrevista>> ObterTodasAsync(int idUsuario, int? idVaga);
    Task<Entrevista?> ObterPorIdAsync(int id, int idUsuario);

    Task<Entrevista> EnviarAsync(int idUsuario, int idVaga, int idCandidato, ArquivoEntrada arquivo);

    Task<bool> ExcluirAsync(int id, int idUsuario);

    Task<ArquivoSaida?> ObterArquivoAsync(int id, int idUsuario);
}
