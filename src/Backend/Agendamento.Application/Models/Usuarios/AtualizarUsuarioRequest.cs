namespace Agendamento.Application.Models.Usuarios;

public sealed class AtualizarUsuarioRequest
{
    public string Nome { get; init; } = string.Empty;

    public List<Guid> UnidadesIds { get; init; } = [];

    public List<Guid> PerfisIds { get; init; } = [];

    public Guid? ProfissionalId { get; init; }
}