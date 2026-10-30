using Aplicacao.Interfaces;

namespace Api.Servicos;

public class ArmazenamentoLocalServico : IArmazenamentoArquivos
{
    private readonly string _pasta;

    public ArmazenamentoLocalServico(IConfiguration configuracao, IHostEnvironment ambiente)
    {
        var configurada = configuracao["Armazenamento:Pasta"] ?? "armazenamento";
        _pasta = Path.IsPathRooted(configurada)
            ? configurada
            : Path.Combine(ambiente.ContentRootPath, configurada);

        Directory.CreateDirectory(_pasta);
    }

    public async Task<string> SalvarAsync(Stream conteudo, string extensao)
    {
        var nome = $"{Guid.NewGuid():N}{extensao}";
        var caminho = Path.Combine(_pasta, nome);

        await using var destino = new FileStream(caminho, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        await conteudo.CopyToAsync(destino);

        return nome;
    }

    public Stream Abrir(string nomeArquivo)
    {
        return new FileStream(
            CaminhoSeguro(nomeArquivo),
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read,
            bufferSize: 4096,
            FileOptions.Asynchronous);
    }

    public Task ExcluirAsync(string nomeArquivo)
    {
        var caminho = CaminhoSeguro(nomeArquivo);
        if (File.Exists(caminho))
        {
            File.Delete(caminho);
        }

        return Task.CompletedTask;
    }

    private string CaminhoSeguro(string nomeArquivo)
    {
        return Path.Combine(_pasta, Path.GetFileName(nomeArquivo));
    }
}
