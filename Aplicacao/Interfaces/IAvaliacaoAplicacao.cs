using Aplicacao.Modelos;

namespace Aplicacao.Interfaces;

public interface IAvaliacaoAplicacao
{
    Task<RelatorioAvaliacao?> ObterRelatorioAsync(int idEntrevista, int idUsuario);

    Task<RelatorioAvaliacao?> SalvarAsync(int idUsuario, int idEntrevista, string? parecer, IEnumerable<NotaCriterioEntrada> notas);

    Task<ComparativoVaga?> ObterComparativoAsync(int idVaga, int idUsuario);
}
