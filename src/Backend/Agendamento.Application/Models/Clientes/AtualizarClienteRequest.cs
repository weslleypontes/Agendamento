
namespace Agendamento.Application.Models.Clientes;

public sealed class AtualizarClienteRequest
{
    public string TipoPessoa { get; init; } = string.Empty;

    public string Nome { get; init; } = string.Empty;

    public string? Telefone { get; init; }

    public string? Email { get; init; }

    public string? Documento { get; init; }

    public DateOnly? DataNascimento { get; init; }

    public string? Observacoes { get; init; }
}
