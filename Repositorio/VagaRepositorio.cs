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

    public async Task<IEnumerable<Vaga>> ObterTodasAsync(int idUsuario)
    {
        return await _contexto.Vagas
            .AsNoTracking()
            .Include(v => v.Criterios)
            .Include(v => v.Entrevistas)
            .Where(v => v.IdUsuario == idUsuario)
            .OrderByDescending(v => v.CriadaEm)
            .AsSplitQuery()
            .ToListAsync();
    }

    public async Task<Vaga?> ObterPorIdAsync(int id, int idUsuario)
    {
        return await _contexto.Vagas
            .AsNoTracking()
            .Include(v => v.Criterios)
            .FirstOrDefaultAsync(v => v.Id == id && v.IdUsuario == idUsuario);
    }

    public async Task<bool> AtualizarAsync(Vaga vaga)
    {
        var vagaExistente = await _contexto.Vagas
            .FirstOrDefaultAsync(v => v.Id == vaga.Id && v.IdUsuario == vaga.IdUsuario);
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
