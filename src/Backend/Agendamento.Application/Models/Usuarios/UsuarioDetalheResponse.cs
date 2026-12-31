namespace Agendamento.Application.Models.Usuarios;

public sealed class UsuarioDetalheResponse
{
    public Guid Id { get; init; }
    public string Nome { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public bool Ativo { get; init; }
    public DateTime DataCadastro { get; init; }
    public DateTime? UltimoAcesso { get; init; }

    public bool VinculoEmpresaAtivo { get; init; }
    public bool AcessoTodasUnidades { get; init; }

    public IReadOnlyCollection<UsuarioPerfilResponse> Perfis { get; init; }
        = [];

    public IReadOnlyCollection<UsuarioUnidadeResponse> Unidades { get; init; }
        = [];

    public UsuarioProfissionalResponse? Profissional { get; init; }
}