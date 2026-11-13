namespace Dominio.Entidades;

public class SugestaoAvaliacao
{
    public int Id { get; set; }

    public int IdEntrevista { get; set; }
    public Entrevista? Entrevista { get; set; }

    public string? Parecer { get; set; }
    public string Modelo { get; set; } = string.Empty;
    public int TokensEntrada { get; set; }
    public int TokensSaida { get; set; }

    public DateTime CriadaEm { get; set; }

    public List<SugestaoCriterio> Criterios { get; set; } = new();
}
