

namespace Agendamento.Domain.Entities.Seguranca;

public class UsuarioPerfil
{
    public Guid Id { get; set; }

    public Guid EmpresaId { get; set; }

    public Guid UsuarioEmpresaId { get; set; }

    public Guid PerfilId { get; set; }

    public bool Ativo { get; set; } = true;

    public DateTime DataVinculo { get; set; }

    public UsuarioEmpresa UsuarioEmpresa { get; set; } = null!;

    public Perfil Perfil { get; set; } = null!;
}
