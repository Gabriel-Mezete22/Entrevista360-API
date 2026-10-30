namespace Aplicacao.Modelos;

public record ArquivoEntrada(string NomeOriginal, long Tamanho, Stream Conteudo);

public record ArquivoSaida(Stream Conteudo, string TipoConteudo, string NomeOriginal);
