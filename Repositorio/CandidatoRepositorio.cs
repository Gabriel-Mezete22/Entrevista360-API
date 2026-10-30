using Microsoft.EntityFrameworkCore;
using Dominio.Entidades;
using Repositorio.Contexto;
using Repositorio.Interfaces;

namespace Repositorio;

public class CandidatoRepositorio : BaseRepositorio<Candidato>, ICandidatoRepositorio
{
    public CandidatoRepositorio(EntrevistaDbContext contexto) : base(contexto)
    {
    }

    public async Task<IEnumerable<Candidato>> ObterTodosAsync(int idUsuario)
    {
        return await _contexto.Candidatos
            .AsNoTracking()
            .Where(c => c.IdUsuario == idUsuario)
            .OrderBy(c => c.Nome)
            .ToListAsync();
    }

    public async Task<Candidato?> ObterPorIdAsync(int id, int idUsuario)
    {
        return await _contexto.Candidatos
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id && c.IdUsuario == idUsuario);
    }

    public async Task<bool> AtualizarAsync(Candidato candidato)
    {
        var candidatoExistente = await _contexto.Candidatos
            .FirstOrDefaultAsync(c => c.Id == candidato.Id && c.IdUsuario == candidato.IdUsuario);
        if (candidatoExistente is null)
        {
            return false;
        }

        candidatoExistente.Nome = candidato.Nome;
        candidatoExistente.Email = candidato.Email;

        await _contexto.SaveChangesAsync();
        return true;
    }

    public async Task<bool> PossuiEntrevistasAsync(int id)
    {
        return await _contexto.Entrevistas.AnyAsync(e => e.IdCandidato == id);
    }
}
