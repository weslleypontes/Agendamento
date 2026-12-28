
using Microsoft.AspNetCore.Authorization;

namespace Agendamento.API.Authorization;

public sealed class PermissaoRequeridaRequirement : IAuthorizationRequirement
{
    public string CodigoPermissao { get; }

    public PermissaoRequeridaRequirement(string codigoPermissao)
    {
        CodigoPermissao = codigoPermissao;
    }
}
