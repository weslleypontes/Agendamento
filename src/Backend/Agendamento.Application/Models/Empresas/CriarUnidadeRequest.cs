
namespace Agendamento.Application.Models.Empresas;

public sealed record CriarUnidadeRequest
{
    public string Nome { get; init; } = string.Empty;

    public string? Cnpj { get; init; }

    public string? Telefone { get; init; }

    public string? Email { get; init; }

    public string? Cep { get; init; }

    public string? Logradouro { get; init; }

    public string? Numero { get; init; }

    public string? Complemento { get; init; }

    public string? Bairro { get; init; }

    public string? Cidade { get; init; }

    public string? Estado { get; init; }

    public string FusoHorario { get; init; } = string.Empty;
}
