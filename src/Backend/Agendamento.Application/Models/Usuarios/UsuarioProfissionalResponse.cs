namespace Agendamento.Application.Models.Usuarios;

public sealed class UsuarioProfissionalResponse
{
    public Guid ProfissionalId { get; init; }
    public string Nome { get; init; } = string.Empty;
    public bool Ativo { get; init; }
}