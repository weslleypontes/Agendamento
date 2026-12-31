
using System.IdentityModel.Tokens.Jwt;
using Agendamento.API.Authorization;
using Agendamento.Application.Interfaces.Usuarios;
using Agendamento.Application.Models.Usuarios;
using Agendamento.Application.Seguranca.Autenticacao;
using Agendamento.Application.Seguranca.Permissoes;
using Microsoft.AspNetCore.Mvc;

namespace Agendamento.API.Controllers.Usuarios;

[ApiController]
[Route("api/usuarios")]
public sealed class UsuariosController : ControllerBase
{
    private readonly IUsuarioService _usuarioService;

    public UsuariosController(IUsuarioService usuarioService)
    {
        _usuarioService = usuarioService;
    }

    [HttpPost]
    [PermissaoRequerida(PermissaoCodigos.Usuario.Criar)]
    [PermissaoRequerida(PermissaoCodigos.Usuario.GerenciarPerfis)]
    [PermissaoRequerida(PermissaoCodigos.Usuario.GerenciarUnidades)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Criar(
        [FromBody] CriarUsuarioRequest request,
        CancellationToken cancellationToken)
    {
        // Obtém o usuário autenticado pelo claim sub.
        var usuarioIdClaim = User.FindFirst(
            JwtRegisteredClaimNames.Sub)?.Value;

        // Obtém a empresa do token.
        var empresaIdClaim = User.FindFirst(
            ClaimsPersonalizadas.EmpresaId)?.Value;

        if (!Guid.TryParse(usuarioIdClaim, out var usuarioId) ||
            !Guid.TryParse(empresaIdClaim, out var empresaId))
        {
            return Unauthorized(new
            {
                mensagem = "Não foi possível identificar o usuário ou a empresa."
            });
        }

        try
        {
            var usuarioIdCriado = await _usuarioService.CriarAsync(
                empresaId,
                usuarioId,
                request,
                cancellationToken);

            return StatusCode(
                StatusCodes.Status201Created,
                new
                {
                    id = usuarioIdCriado,
                    mensagem = "Usuário cadastrado com sucesso."
                });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                mensagem = ex.Message
            });
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(
                StatusCodes.Status403Forbidden,
                new
                {
                    mensagem = ex.Message
                });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new
            {
                mensagem = ex.Message
            });
        }
    }


    [HttpGet]
    [PermissaoRequerida(PermissaoCodigos.Usuario.Consultar)]
    public async Task<IActionResult> Consultar(
        [FromQuery] string? busca,
        [FromQuery] int pagina = 1,
        [FromQuery] int tamanhoPagina = 20,
        [FromQuery] bool? ativo = null,
        CancellationToken cancellationToken = default)
    {
        var empresaIdClaim = User.FindFirst(
            ClaimsPersonalizadas.EmpresaId)?.Value;

        if (!Guid.TryParse(empresaIdClaim, out var empresaId))
        {
            return Unauthorized(new
            {
                mensagem = "Não foi possível identificar a empresa."
            });
        }

        try
        {
            var resultado = await _usuarioService.ConsultarAsync(
                empresaId,
                busca,
                pagina,
                tamanhoPagina,
                cancellationToken,
                ativo);

            return Ok(resultado);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                mensagem = ex.Message
            });
        }
    }


    [HttpGet("{id:guid}")]
    [PermissaoRequerida(PermissaoCodigos.Usuario.Consultar)]
    public async Task<IActionResult> ConsultarPorId(
    Guid id,
    CancellationToken cancellationToken)
    {
        var empresaIdClaim = User.FindFirst(
            ClaimsPersonalizadas.EmpresaId)?.Value;

        if (!Guid.TryParse(empresaIdClaim, out var empresaId))
        {
            return Unauthorized(new
            {
                mensagem = "Não foi possível identificar a empresa."
            });
        }

        try
        {
            var resultado = await _usuarioService.ConsultarPorIdAsync(
                empresaId,
                id,
                cancellationToken);

            if (resultado is null)
            {
                return NotFound(new
                {
                    mensagem = "Usuário não encontrado."
                });
            }

            return Ok(resultado);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                mensagem = ex.Message
            });
        }
    }

    [HttpPut("{id:guid}")]
    [PermissaoRequerida(PermissaoCodigos.Usuario.Editar)]
    [PermissaoRequerida(PermissaoCodigos.Usuario.GerenciarPerfis)]
    [PermissaoRequerida(PermissaoCodigos.Usuario.GerenciarUnidades)]
    public async Task<IActionResult> Atualizar(
    Guid id,
    [FromBody] AtualizarUsuarioRequest request,
    CancellationToken cancellationToken)
    {
        var usuarioIdClaim = User.FindFirst(
            JwtRegisteredClaimNames.Sub)?.Value;

        var empresaIdClaim = User.FindFirst(
            ClaimsPersonalizadas.EmpresaId)?.Value;

        if (!Guid.TryParse(usuarioIdClaim, out var usuarioSolicitanteId) ||
            !Guid.TryParse(empresaIdClaim, out var empresaId))
        {
            return Unauthorized(new
            {
                mensagem = "Não foi possível identificar o usuário ou a empresa."
            });
        }

        try
        {
            await _usuarioService.AtualizarAsync(
                empresaId,
                usuarioSolicitanteId,
                id,
                request,
                cancellationToken);

            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                mensagem = ex.Message
            });
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new
            {
                mensagem = ex.Message
            });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new
            {
                mensagem = ex.Message
            });
        }
    }

    [HttpPatch("{id:guid}/inativar")]
    [PermissaoRequerida(PermissaoCodigos.Usuario.Editar)]
    public async Task<IActionResult> Inativar(
    Guid id,
    CancellationToken cancellationToken)
    {
        var usuarioIdClaim = User.FindFirst(
            JwtRegisteredClaimNames.Sub)?.Value;

        var empresaIdClaim = User.FindFirst(
            ClaimsPersonalizadas.EmpresaId)?.Value;

        if (!Guid.TryParse(usuarioIdClaim, out var usuarioSolicitanteId) ||
            !Guid.TryParse(empresaIdClaim, out var empresaId))
        {
            return Unauthorized(new
            {
                mensagem = "Não foi possível identificar o usuário ou a empresa."
            });
        }

        try
        {
            await _usuarioService.InativarAsync(
                empresaId,
                usuarioSolicitanteId,
                id,
                cancellationToken);

            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                mensagem = ex.Message
            });
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new
            {
                mensagem = ex.Message
            });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new
            {
                mensagem = ex.Message
            });
        }
    }

    [HttpPatch("{id:guid}/reativar")]
    [PermissaoRequerida(PermissaoCodigos.Usuario.Editar)]
    [PermissaoRequerida(PermissaoCodigos.Usuario.GerenciarPerfis)]
    [PermissaoRequerida(PermissaoCodigos.Usuario.GerenciarUnidades)]
    public async Task<IActionResult> Reativar(
    Guid id,
    CancellationToken cancellationToken)
    {
        var usuarioIdClaim = User.FindFirst(
            JwtRegisteredClaimNames.Sub)?.Value;

        var empresaIdClaim = User.FindFirst(
            ClaimsPersonalizadas.EmpresaId)?.Value;

        if (!Guid.TryParse(usuarioIdClaim, out var usuarioSolicitanteId) ||
            !Guid.TryParse(empresaIdClaim, out var empresaId))
        {
            return Unauthorized(new
            {
                mensagem = "Não foi possível identificar o usuário ou a empresa."
            });
        }

        try
        {
            await _usuarioService.ReativarAsync(
                empresaId,
                usuarioSolicitanteId,
                id,
                cancellationToken);

            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                mensagem = ex.Message
            });
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new
            {
                mensagem = ex.Message
            });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new
            {
                mensagem = ex.Message
            });
        }
    }
}
