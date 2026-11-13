using Dominio.Entidades;

namespace Repositorio.Interfaces;

public interface ISugestaoAvaliacaoRepositorio
{
    Task<SugestaoAvaliacao?> ObterMaisRecenteAsync(int idEntrevista);

    Task<SugestaoAvaliacao> CriarAsync(SugestaoAvaliacao sugestao);
}
