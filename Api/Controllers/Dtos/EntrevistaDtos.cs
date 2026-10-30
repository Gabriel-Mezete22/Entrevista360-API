using System.ComponentModel.DataAnnotations;
using Dominio.Enums;

namespace Api.Controllers.Dtos;

public class EnviarEntrevistaRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Selecione a vaga.")]
    public int IdVaga { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Selecione o candidato.")]
    public int IdCandidato { get; set; }

    [Required(ErrorMessage = "Anexe o arquivo da entrevista.")]
    public IFormFile? Arquivo { get; set; }
}

public record EntrevistaResponse(
    int Id,
    int IdVaga,
    string TituloVaga,
    int IdCandidato,
    string NomeCandidato,
    StatusEntrevista Status,
    string NomeArquivo,
    long TamanhoBytes,
    DateTime DataEnvio,
    decimal? NotaGeral);
