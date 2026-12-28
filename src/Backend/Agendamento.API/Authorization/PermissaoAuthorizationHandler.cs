
using System.Security.Claims;
using Agendamento.Application.Interfaces.Autenticacao;
using Agendamento.Application.Interfaces.Seguranca;
using Agendamento.Application.Seguranca.Autenticacao;
using Microsoft.AspNetCore.Authorization;

namespace Agendamento.API.Authorization;

public sealed class PermissaoAuthorizationHandler
    : AuthorizationHandler<PermissaoRequeridaRequirement>
{
    private readonly IPermissaoService _permissaoService;

    public PermissaoAuthorizationHandler(
        IPermissaoService permissaoService)
    {
        _permissaoService = permissaoService;
    }

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PermissaoRequeridaRequirement requirement)
    {
        var usuarioIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier)
            ?? context.User.FindFirst("sub");

        var empresaIdClaim = context.User.FindFirst(
            ClaimsPersonalizadas.EmpresaId);

        var unidadeIdClaim = context.User.FindFirst(
            ClaimsPersonalizadas.UnidadeId);

        if (usuarioIdClaim is null ||
            empresaIdClaim is null ||
            unidadeIdClaim is null)
        {
            return;
        }

        if (!Guid.TryParse(usuarioIdClaim.Value, out var usuarioId) ||
            !Guid.TryParse(empresaIdClaim.Value, out var empresaId) ||
            !Guid.TryParse(unidadeIdClaim.Value, out var unidadeId))
        {
            return;
        }

        var possuiPermissao =
            await _permissaoService.UsuarioPossuiPermissaoAsync(
                usuarioId,
                empresaId,
                unidadeId,
                requirement.CodigoPermissao);

        if (possuiPermissao)
        {
            context.Succeed(requirement);
        }
    }
}
