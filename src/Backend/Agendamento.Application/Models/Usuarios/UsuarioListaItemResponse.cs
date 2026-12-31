namespace Agendamento.Application.Models.Usuarios;

public sealed class UsuarioListaItemResponse
{
    public Guid Id { get; init; }
    public string Nome { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public bool Ativo { get; init; }
    public DateTime DataCadastro { get; init; }
}