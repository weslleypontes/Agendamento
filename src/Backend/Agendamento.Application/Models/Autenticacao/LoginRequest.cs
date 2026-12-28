
namespace Agendamento.Application.Models.Autenticacao;

public sealed record LoginRequest
{
    public string Email { get; init; } = string.Empty;

    public string Senha { get; init; } = string.Empty;

    public Guid EmpresaId { get; init; }

    public Guid UnidadeId { get; init; }
}
