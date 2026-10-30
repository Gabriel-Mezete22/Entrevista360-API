using Api.Controllers.Dtos;
using Api.Servicos;
using Aplicacao.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/autenticacao")]
public class AutenticacaoController : ControllerBase
{
    private readonly IUsuarioAplicacao _usuarioAplicacao;
    private readonly ITokenServico _tokenServico;

    public AutenticacaoController(IUsuarioAplicacao usuarioAplicacao, ITokenServico tokenServico)
    {
        _usuarioAplicacao = usuarioAplicacao;
        _tokenServico = tokenServico;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest request)
    {
        var usuario = await _usuarioAplicacao.AutenticarAsync(request.Email, request.Senha);

        if (usuario is null)
        {
            return Unauthorized(new { mensagem = "E-mail ou senha inválidos." });
        }

        var token = _tokenServico.GerarToken(usuario);
        return Ok(new LoginResponse(token, usuario.Nome, usuario.Email));
    }

    [HttpPost("registrar")]
    [AllowAnonymous]
    public async Task<ActionResult<LoginResponse>> Registrar(RegistrarRequest request)
    {
        var usuario = await _usuarioAplicacao.RegistrarAsync(request.Nome, request.Email, request.Senha);

        var token = _tokenServico.GerarToken(usuario);
        return StatusCode(StatusCodes.Status201Created, new LoginResponse(token, usuario.Nome, usuario.Email));
    }
}
