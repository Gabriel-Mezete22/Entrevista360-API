using Api.Controllers.Dtos;
using Api.Extensoes;
using Aplicacao;
using Aplicacao.Interfaces;
using Aplicacao.Modelos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Authorize]
[ApiController]
[Route("api/entrevistas")]
public class EntrevistasController : ControllerBase
{
    private readonly IEntrevistaAplicacao _entrevistaAplicacao;
    private readonly IAvaliacaoAplicacao _avaliacaoAplicacao;

    public EntrevistasController(IEntrevistaAplicacao entrevistaAplicacao, IAvaliacaoAplicacao avaliacaoAplicacao)
    {
        _entrevistaAplicacao = entrevistaAplicacao;
        _avaliacaoAplicacao = avaliacaoAplicacao;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<EntrevistaResponse>>> ObterTodas([FromQuery] int? idVaga)
    {
        var entrevistas = await _entrevistaAplicacao.ObterTodasAsync(User.ObterIdUsuario(), idVaga);
        return Ok(entrevistas.Select(e => e.ParaResponse()));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<EntrevistaResponse>> ObterPorId(int id)
    {
        var entrevista = await _entrevistaAplicacao.ObterPorIdAsync(id, User.ObterIdUsuario());
        if (entrevista is null)
        {
            return NotFound();
        }

        return Ok(entrevista.ParaResponse());
    }

    [HttpPost]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(EntrevistaAplicacao.TamanhoMaximoBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = EntrevistaAplicacao.TamanhoMaximoBytes)]
    public async Task<ActionResult<EntrevistaResponse>> Enviar([FromForm] EnviarEntrevistaRequest request)
    {
        await using var conteudo = request.Arquivo!.OpenReadStream();

        var arquivo = new ArquivoEntrada(request.Arquivo.FileName, request.Arquivo.Length, conteudo);

        var entrevista = await _entrevistaAplicacao.EnviarAsync(
            User.ObterIdUsuario(), request.IdVaga, request.IdCandidato, arquivo);

        return CreatedAtAction(nameof(ObterPorId), new { id = entrevista.Id }, entrevista.ParaResponse());
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id)
    {
        var excluida = await _entrevistaAplicacao.ExcluirAsync(id, User.ObterIdUsuario());
        if (!excluida)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpGet("{id:int}/arquivo")]
    public async Task<IActionResult> BaixarArquivo(int id)
    {
        var arquivo = await _entrevistaAplicacao.ObterArquivoAsync(id, User.ObterIdUsuario());
        if (arquivo is null)
        {
            return NotFound();
        }

        return File(arquivo.Conteudo, arquivo.TipoConteudo, arquivo.NomeOriginal, enableRangeProcessing: true);
    }

    [HttpGet("{id:int}/avaliacao")]
    public async Task<ActionResult<AvaliacaoResponse>> ObterAvaliacao(int id)
    {
        var relatorio = await _avaliacaoAplicacao.ObterRelatorioAsync(id, User.ObterIdUsuario());
        if (relatorio is null)
        {
            return NotFound();
        }

        return Ok(relatorio.ParaResponse());
    }

    [HttpPut("{id:int}/avaliacao")]
    public async Task<ActionResult<AvaliacaoResponse>> SalvarAvaliacao(int id, SalvarAvaliacaoRequest request)
    {
        var notas = request.Notas
            .Select(n => new NotaCriterioEntrada(n.IdCriterio, n.Nota, n.Justificativa))
            .ToList();

        var relatorio = await _avaliacaoAplicacao.SalvarAsync(User.ObterIdUsuario(), id, request.Parecer, notas);
        if (relatorio is null)
        {
            return NotFound();
        }

        return Ok(relatorio.ParaResponse());
    }
}
