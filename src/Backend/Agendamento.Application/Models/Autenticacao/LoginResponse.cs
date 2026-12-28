
namespace Agendamento.Application.Models.Autenticacao;

public sealed record LoginResponse
{
    public string AccessToken { get; init; } = string.Empty;

    public string TokenType { get; init; } = "Bearer";

    public int ExpiresIn { get; init; }

    public DateTime ExpiraEmUtc { get; init; }

    public Guid UsuarioId { get; init; }

    public string Nome { get; init; } = string.Empty;

    public string Email { get; init; } = string.Empty;

    public Guid EmpresaId { get; init; }

    public Guid UnidadeId { get; init; }
}
