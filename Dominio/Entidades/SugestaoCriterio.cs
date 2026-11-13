namespace Dominio.Entidades;

public class SugestaoCriterio
{
    public int Id { get; set; }

    public int IdSugestaoAvaliacao { get; set; }
    public SugestaoAvaliacao? SugestaoAvaliacao { get; set; }

    public int IdCriterio { get; set; }
    public Criterio? Criterio { get; set; }

    public decimal Nota { get; set; }

    public string? Justificativa { get; set; }

    public string? Evidencia { get; set; }
}
