using Microsoft.EntityFrameworkCore;
using Dominio.Entidades;
using Repositorio.Contexto;
using Repositorio.Interfaces;

namespace Repositorio;

public class SugestaoAvaliacaoRepositorio : BaseRepositorio<SugestaoAvaliacao>, ISugestaoAvaliacaoRepositorio
{
    public SugestaoAvaliacaoRepositorio(EntrevistaDbContext contexto) : base(contexto)
    {
    }

    public async Task<SugestaoAvaliacao?> ObterMaisRecenteAsync(int idEntrevista)
    {
        return await _contexto.SugestoesAvaliacao
            .AsNoTracking()
            .Include(s => s.Criterios)
                .ThenInclude(sc => sc.Criterio)
            .Where(s => s.IdEntrevista == idEntrevista)
            .OrderByDescending(s => s.CriadaEm)
            .FirstOrDefaultAsync();
    }
}
