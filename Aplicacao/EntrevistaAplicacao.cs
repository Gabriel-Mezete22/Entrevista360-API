using Aplicacao.Interfaces;
using Aplicacao.Modelos;
using Dominio.Entidades;
using Dominio.Enums;
using Dominio.Excecoes;
using Repositorio.Interfaces;

namespace Aplicacao;

public class EntrevistaAplicacao : IEntrevistaAplicacao
{
    public const long TamanhoMaximoBytes = 500L * 1024 * 1024;

    private static readonly Dictionary<string, string> TiposPermitidos = new(StringComparer.OrdinalIgnoreCase)
    {
        { ".mp3", "audio/mpeg" },
        { ".wav", "audio/wav" },
        { ".m4a", "audio/mp4" },
        { ".ogg", "audio/ogg" },
        { ".mp4", "video/mp4" },
        { ".webm", "video/webm" },
        { ".mov", "video/quicktime" },
        { ".mkv", "video/x-matroska" },
    };

    private readonly IEntrevistaRepositorio _entrevistaRepositorio;
    private readonly IVagaRepositorio _vagaRepositorio;
    private readonly ICandidatoRepositorio _candidatoRepositorio;
    private readonly IArmazenamentoArquivos _armazenamento;

    public EntrevistaAplicacao(
        IEntrevistaRepositorio entrevistaRepositorio,
        IVagaRepositorio vagaRepositorio,
        ICandidatoRepositorio candidatoRepositorio,
        IArmazenamentoArquivos armazenamento)
    {
        _entrevistaRepositorio = entrevistaRepositorio;
        _vagaRepositorio = vagaRepositorio;
        _candidatoRepositorio = candidatoRepositorio;
        _armazenamento = armazenamento;
    }

    public async Task<IEnumerable<Entrevista>> ObterTodasAsync(int idUsuario, int? idVaga)
    {
        return await _entrevistaRepositorio.ObterTodasAsync(idUsuario, idVaga);
    }

    public async Task<Entrevista?> ObterPorIdAsync(int id, int idUsuario)
    {
        return await _entrevistaRepositorio.ObterPorIdAsync(id, idUsuario);
    }

    public async Task<Entrevista> EnviarAsync(int idUsuario, int idVaga, int idCandidato, ArquivoEntrada arquivo)
    {
        var vaga = await _vagaRepositorio.ObterPorIdAsync(idVaga, idUsuario);
        if (vaga is null)
        {
            throw new RegraDeNegocioException("Vaga não encontrada.");
        }

        var candidato = await _candidatoRepositorio.ObterPorIdAsync(idCandidato, idUsuario);
        if (candidato is null)
        {
            throw new RegraDeNegocioException("Candidato não encontrado.");
        }

        if (vaga.Status != StatusVaga.Aberta)
        {
            throw new RegraDeNegocioException("Esta vaga está encerrada e não recebe novas entrevistas.");
        }

        if (vaga.Criterios.Count == 0)
        {
            throw new RegraDeNegocioException("Cadastre ao menos um critério na vaga antes de enviar entrevistas.");
        }

        var extensao = Path.GetExtension(arquivo.NomeOriginal);
        if (!TiposPermitidos.TryGetValue(extensao, out var tipoConteudo))
        {
            throw new RegraDeNegocioException($"Formato não suportado. Envie um destes: {string.Join(", ", TiposPermitidos.Keys)}.");
        }

        if (arquivo.Tamanho <= 0)
        {
            throw new RegraDeNegocioException("O arquivo enviado está vazio.");
        }

        if (arquivo.Tamanho > TamanhoMaximoBytes)
        {
            throw new RegraDeNegocioException($"O arquivo excede o limite de {TamanhoMaximoBytes / (1024 * 1024)} MB.");
        }

        var nomeGuardado = await _armazenamento.SalvarAsync(arquivo.Conteudo, extensao.ToLowerInvariant());

        var entrevista = new Entrevista
        {
            IdVaga = idVaga,
            IdCandidato = idCandidato,
            NomeArquivoOriginal = Path.GetFileName(arquivo.NomeOriginal),
            CaminhoArquivo = nomeGuardado,
            TipoConteudo = tipoConteudo,
            TamanhoBytes = arquivo.Tamanho,
            Status = StatusEntrevista.Enviada,
            DataEnvio = DateTime.UtcNow,
        };

        try
        {
            entrevista = await _entrevistaRepositorio.CriarAsync(entrevista);
        }
        catch
        {
            await _armazenamento.ExcluirAsync(nomeGuardado);
            throw;
        }

        return (await _entrevistaRepositorio.ObterPorIdAsync(entrevista.Id, idUsuario))!;
    }

    public async Task<bool> ExcluirAsync(int id, int idUsuario)
    {
        var entrevista = await _entrevistaRepositorio.ObterPorIdAsync(id, idUsuario);
        if (entrevista is null)
        {
            return false;
        }

        var excluida = await _entrevistaRepositorio.ExcluirAsync(id);
        if (excluida)
        {
            await _armazenamento.ExcluirAsync(entrevista.CaminhoArquivo);
        }

        return excluida;
    }

    public async Task<ArquivoSaida?> ObterArquivoAsync(int id, int idUsuario)
    {
        var entrevista = await _entrevistaRepositorio.ObterPorIdAsync(id, idUsuario);
        if (entrevista is null)
        {
            return null;
        }

        try
        {
            var conteudo = _armazenamento.Abrir(entrevista.CaminhoArquivo);
            return new ArquivoSaida(conteudo, entrevista.TipoConteudo, entrevista.NomeArquivoOriginal);
        }
        catch (Exception ex) when (ex is FileNotFoundException or DirectoryNotFoundException)
        {
            return null;
        }
    }
}
