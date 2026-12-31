using System.IdentityModel.Tokens.Jwt;
using Agendamento.API.Authorization;
using Agendamento.Application.Interfaces.Clientes;
using Agendamento.Application.Models.Clientes;
using Agendamento.Application.Seguranca.Autenticacao;
using Agendamento.Application.Seguranca.Permissoes;
using Microsoft.AspNetCore.Mvc;

namespace Agendamento.API.Controllers.Clientes;

[ApiController]
[Route("api/clientes")]
public sealed class ClientesController : ControllerBase
{
    private readonly IClienteService _clienteService;

    public ClientesController(IClienteService clienteService)
    {
        _clienteService = clienteService;
    }

    [HttpPost]
    [PermissaoRequerida(PermissaoCodigos.Cliente.Criar)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public Task<IActionResult> Criar(
        [FromBody] CriarClienteRequest request,
        CancellationToken cancellationToken) =>
        ExecutarAsync(async (empresaId, _) =>
        {
            var id = await _clienteService.CriarAsync(
                empresaId, request, cancellationToken);

            return StatusCode(
                StatusCodes.Status201Created,
                new { id, mensagem = "Cliente cadastrado com sucesso." });
        });

    [HttpGet]
    [PermissaoRequerida(PermissaoCodigos.Cliente.Consultar)]
    [ProducesResponseType(typeof(ClientePaginadoResponse), StatusCodes.Status200OK)]
    public Task<IActionResult> Consultar(
        [FromQuery] string? busca,
        [FromQuery] bool? ativo = null,
        [FromQuery] int pagina = 1,
        [FromQuery] int tamanhoPagina = 20,
        CancellationToken cancellationToken = default) =>
        ExecutarAsync(async (empresaId, usuarioId) =>
            Ok(await _clienteService.ConsultarAsync(
                empresaId, usuarioId, busca, ativo,
                pagina, tamanhoPagina, cancellationToken)));

    [HttpGet("{id:guid}")]
    [PermissaoRequerida(PermissaoCodigos.Cliente.Consultar)]
    [ProducesResponseType(typeof(ClienteDetalheResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> ConsultarPorId(
        Guid id,
        CancellationToken cancellationToken) =>
        ExecutarAsync(async (empresaId, usuarioId) =>
        {
            var cliente = await _clienteService.ConsultarPorIdAsync(
                empresaId, usuarioId, id, cancellationToken);

            return cliente is null
                ? NotFound(new { mensagem = "Cliente não encontrado." })
                : Ok(cliente);
        });

    [HttpPut("{id:guid}")]
    [PermissaoRequerida(PermissaoCodigos.Cliente.Editar)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public Task<IActionResult> Atualizar(
        Guid id,
        [FromBody] AtualizarClienteRequest request,
        CancellationToken cancellationToken) =>
        ExecutarAsync(async (empresaId, _) =>
        {
            await _clienteService.AtualizarAsync(
                empresaId, id, request, cancellationToken);

            return NoContent();
        });

    [HttpPatch("{id:guid}/inativar")]
    [PermissaoRequerida(PermissaoCodigos.Cliente.Inativar)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public Task<IActionResult> Inativar(
        Guid id,
        CancellationToken cancellationToken) =>
        ExecutarAsync(async (empresaId, _) =>
        {
            await _clienteService.InativarAsync(empresaId, id, cancellationToken);
            return NoContent();
        });

    [HttpPatch("{id:guid}/reativar")]
    [PermissaoRequerida(PermissaoCodigos.Cliente.Inativar)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public Task<IActionResult> Reativar(
        Guid id,
        CancellationToken cancellationToken) =>
        ExecutarAsync(async (empresaId, _) =>
        {
            await _clienteService.ReativarAsync(empresaId, id, cancellationToken);
            return NoContent();
        });

    // Lê empresa e usuário do token e converte as exceções em respostas HTTP.
    private async Task<IActionResult> ExecutarAsync(
        Func<Guid, Guid, Task<IActionResult>> acao)
    {
        var usuarioClaim = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
        var empresaClaim = User.FindFirst(ClaimsPersonalizadas.EmpresaId)?.Value;

        if (!Guid.TryParse(usuarioClaim, out var usuarioId) ||
            !Guid.TryParse(empresaClaim, out var empresaId))
        {
            return Unauthorized(new
            {
                mensagem = "Não foi possível identificar o usuário ou a empresa."
            });
        }

        try
        {
            return await acao(empresaId, usuarioId);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensagem = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensagem = ex.Message });
        }
    }
}
