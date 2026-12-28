
using Agendamento.Domain.Entities.Empresas;

namespace Agendamento.Domain.Entities.Seguranca;

public class UsuarioUnidade
{
    public Guid Id { get; set; }

    public Guid EmpresaId { get; set; }

    public Guid UsuarioEmpresaId { get; set; }

    public Guid UnidadeId { get; set; }

    public bool Ativo { get; set; } = true;

    public Unidade Unidade { get; set; } = null!;

    public UsuarioEmpresa UsuarioEmpresa { get; set; } = null!;
}
