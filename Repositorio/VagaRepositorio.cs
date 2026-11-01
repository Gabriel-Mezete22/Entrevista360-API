using Microsoft.EntityFrameworkCore;
using Dominio.Entidades;
using Repositorio.Contexto;
using Repositorio.Interfaces;

namespace Repositorio;

public class VagaRepositorio : BaseRepositorio<Vaga>, IVagaRepositorio
{
    public VagaRepositorio(EntrevistaDbContext contexto) : base(contexto)
    {
    }

    public async Task<IEnumerable<Vaga>> ObterTodasAsync()
    {
        return await _contexto.Vagas
            .AsNoTracking()
            .Include(v => v.Criterios)
            .Include(v => v.Entrevistas)
            .OrderByDescending(v => v.CriadaEm)
            .AsSplitQuery()
            .ToListAsync();
    }

    public async Task<Vaga?> ObterPorIdAsync(int id)
    {
        return await _contexto.Vagas
            .AsNoTracking()
            .Include(v => v.Criterios)
            .FirstOrDefaultAsync(v => v.Id == id);
    }

    public async Task<bool> AtualizarAsync(Vaga vaga)
    {
        var vagaExistente = await _contexto.Vagas
            .FirstOrDefaultAsync(v => v.Id == vaga.Id);
        if (vagaExistente is null)
        {
            return false;
        }

        vagaExistente.Titulo = vaga.Titulo;
        vagaExistente.Descricao = vaga.Descricao;
        vagaExistente.Status = vaga.Status;

        await _contexto.SaveChangesAsync();
        return true;
    }

    public async Task<bool> PossuiEntrevistasAsync(int id)
    {
        return await _contexto.Entrevistas.AnyAsync(e => e.IdVaga == id);
    }
}
