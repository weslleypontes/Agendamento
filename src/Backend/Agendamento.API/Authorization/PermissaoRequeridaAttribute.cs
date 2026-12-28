
using Microsoft.AspNetCore.Authorization;

namespace Agendamento.API.Authorization;

[AttributeUsage(
    AttributeTargets.Class | AttributeTargets.Method,
    AllowMultiple = true,
    Inherited = true)]
public sealed class PermissaoRequeridaAttribute : AuthorizeAttribute
{
    public const string PrefixoPolitica = "Permissao:";

    public string CodigoPermissao { get; }

    public PermissaoRequeridaAttribute(string codigoPermissao)
    {
        if (string.IsNullOrWhiteSpace(codigoPermissao))
        {
            throw new ArgumentException(
                "O código da permissão deve ser informado.",
                nameof(codigoPermissao));
        }

        CodigoPermissao = codigoPermissao;
        Policy = $"{PrefixoPolitica}{codigoPermissao}";
    }
}
