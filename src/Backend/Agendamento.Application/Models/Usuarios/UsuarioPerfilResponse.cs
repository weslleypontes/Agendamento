namespace Agendamento.Application.Models.Usuarios;

public sealed class UsuarioPerfilResponse
{
    public Guid PerfilId { get; init; }
    public string Nome { get; init; } = string.Empty;
    public string Codigo { get; init; } = string.Empty;
    public bool Ativo { get; init; }
}