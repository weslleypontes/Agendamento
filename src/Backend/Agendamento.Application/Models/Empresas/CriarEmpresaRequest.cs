
namespace Agendamento.Application.Models.Empresas;

public sealed record CriarEmpresaRequest
{
    public string RazaoSocial { get; init; } = string.Empty;

    public string NomeFantasia { get; init; } = string.Empty;

    public string Cnpj { get; init; } = string.Empty;

    public string? Email { get; init; }

    public string? Telefone { get; init; }

    public CriarUnidadeRequest PrimeiraUnidade { get; init; } = new();

    // Dados do administrador inicial
    public string NomeAdministrador { get; init; } = string.Empty;

    public string EmailAdministrador { get; init; } = string.Empty;

    public string SenhaAdministrador { get; init; } = string.Empty;

    public string ConfirmacaoSenhaAdministrador { get; init; } = string.Empty;
}
