
namespace Agendamento.Application.Models.Usuarios;

public sealed class CriarUsuarioRequest
{
    public string Nome { get; init; } = string.Empty;

    public string Email { get; init; } = string.Empty;

    public string Senha { get; init; } = string.Empty;

    public string ConfirmacaoSenha { get; init; } = string.Empty;

    public List<Guid> UnidadesIds { get; init; } = [];

    public List<Guid> PerfisIds { get; init; } = [];

    public Guid? ProfissionalId { get; init; }
}
