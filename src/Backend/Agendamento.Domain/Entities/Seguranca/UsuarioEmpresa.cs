
using Agendamento.Domain.Entities.Empresas;

namespace Agendamento.Domain.Entities.Seguranca;

public class UsuarioEmpresa
{
    public Guid Id { get; set; }

    public Guid UsuarioId { get; set; }

    public Guid EmpresaId { get; set; }

    public bool Ativo { get; set; } = true;

    public bool AcessoTodasUnidades { get; set; }

    public DateTime DataVinculo { get; set; }

    public Empresa Empresa { get; set; } = null!;
}
