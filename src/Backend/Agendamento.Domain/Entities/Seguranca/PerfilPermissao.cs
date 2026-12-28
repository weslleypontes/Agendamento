namespace Agendamento.Domain.Entities.Seguranca;

public class PerfilPermissao
{
    public Guid Id { get; set; }

    public Guid EmpresaId { get; set; }

    public Guid PerfilId { get; set; }

    public Guid PermissaoId { get; set; }

    public bool Ativo { get; set; } = true;

    public DateTime DataVinculo { get; set; }

    public Perfil Perfil { get; set; } = null!;

    public Permissao Permissao { get; set; } = null!;
}