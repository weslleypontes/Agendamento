namespace Agendamento.Application.Models.Usuarios;

public sealed class UsuarioUnidadeResponse
{
    public Guid UnidadeId { get; init; }
    public string Nome { get; init; } = string.Empty;
    public bool Ativa { get; init; }
    public bool VinculoAtivo { get; init; }
}