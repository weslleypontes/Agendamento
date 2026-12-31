
namespace Agendamento.Application.Models.Clientes;

public sealed class ClienteListaItemResponse
{
    public Guid Id { get; init; }

    public string TipoPessoa { get; init; } = string.Empty;

    public string Nome { get; init; } = string.Empty;

    public string? Telefone { get; init; }

    public string? Email { get; init; }

    public string? Documento { get; init; }

    public bool Ativo { get; init; }

    public DateTime DataCadastro { get; init; }
}
