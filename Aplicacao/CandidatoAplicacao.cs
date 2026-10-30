using Aplicacao.Interfaces;
using Dominio.Entidades;
using Dominio.Excecoes;
using Repositorio.Interfaces;

namespace Aplicacao;

public class CandidatoAplicacao : ICandidatoAplicacao
{
    private readonly ICandidatoRepositorio _candidatoRepositorio;

    public CandidatoAplicacao(ICandidatoRepositorio candidatoRepositorio)
    {
        _candidatoRepositorio = candidatoRepositorio;
    }

    public async Task<IEnumerable<Candidato>> ObterTodosAsync(int idUsuario)
    {
        return await _candidatoRepositorio.ObterTodosAsync(idUsuario);
    }

    public async Task<Candidato?> ObterPorIdAsync(int id, int idUsuario)
    {
        return await _candidatoRepositorio.ObterPorIdAsync(id, idUsuario);
    }

    public async Task<Candidato> CriarAsync(int idUsuario, Candidato candidato)
    {
        candidato.Id = 0;
        candidato.IdUsuario = idUsuario;
        candidato.CriadoEm = DateTime.UtcNow;
        Normalizar(candidato);

        return await _candidatoRepositorio.CriarAsync(candidato);
    }

    public async Task<bool> AtualizarAsync(int idUsuario, Candidato candidato)
    {
        candidato.IdUsuario = idUsuario;
        Normalizar(candidato);

        return await _candidatoRepositorio.AtualizarAsync(candidato);
    }

    public async Task<bool> ExcluirAsync(int id, int idUsuario)
    {
        var candidato = await _candidatoRepositorio.ObterPorIdAsync(id, idUsuario);
        if (candidato is null)
        {
            return false;
        }

        if (await _candidatoRepositorio.PossuiEntrevistasAsync(id))
        {
            throw new ConflitoException("Este candidato já tem entrevistas e não pode ser excluído.");
        }

        return await _candidatoRepositorio.ExcluirAsync(id);
    }

    private static void Normalizar(Candidato candidato)
    {
        candidato.Nome = candidato.Nome.Trim();
        candidato.Email = string.IsNullOrWhiteSpace(candidato.Email) ? null : candidato.Email.Trim().ToLowerInvariant();
    }
}
