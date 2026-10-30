namespace Aplicacao.Interfaces;

public interface IArmazenamentoArquivos
{
    Task<string> SalvarAsync(Stream conteudo, string extensao);

    Stream Abrir(string nomeArquivo);

    Task ExcluirAsync(string nomeArquivo);
}
