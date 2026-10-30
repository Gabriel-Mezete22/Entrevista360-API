using Microsoft.EntityFrameworkCore;
using Dominio.Entidades;
using Repositorio.Contexto;
using Repositorio.Interfaces;

namespace Repositorio;

public class CriterioRepositorio : BaseRepositorio<Criterio>, ICriterioRepositorio
{
    public CriterioRepositorio(EntrevistaDbContext contexto) : base(contexto)
    {
    }

    public async Task<bool> AtualizarAsync(Criterio criterio)
    {
        var criterioExistente = await _contexto.Criterios.FindAsync(criterio.Id);
        if (criterioExistente is null)
        {
            return false;
        }

        criterioExistente.Nome = criterio.Nome;
        criterioExistente.Descricao = criterio.Descricao;
        criterioExistente.Peso = criterio.Peso;

        await _contexto.SaveChangesAsync();
        return true;
    }

    public async Task<bool> EstaEmUsoAsync(int id)
    {
        return await _contexto.AvaliacoesCriterio.AnyAsync(a => a.IdCriterio == id);
    }
}
