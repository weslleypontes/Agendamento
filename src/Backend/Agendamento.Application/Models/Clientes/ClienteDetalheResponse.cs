
namespace Agendamento.Application.Models.Clientes;

public sealed class ClienteDetalheResponse
{
    public Guid Id { get; init; }

    public string TipoPessoa { get; init; } = string.Empty;

    public string Nome { get; init; } = string.Empty;

    public string? Telefone { get; init; }

    public string? Email { get; init; }

    public string? Documento { get; init; }

    public DateOnly? DataNascimento { get; init; }

    public string? Observacoes { get; init; }

    public bool Ativo { get; init; }

    public DateTime DataCadastro { get; init; }

    public DateTime? DataAtualizacao { get; init; }
}
