
using Agendamento.Domain.Entities.Empresas;

namespace Agendamento.Domain.Entities.Seguranca;

public class Perfil
{
    public Guid Id { get; set; }

    public Guid EmpresaId { get; set; }

    public string Nome { get; set; } = string.Empty;

    public string Codigo { get; set; } = string.Empty;

    public string? Descricao { get; set; }

    public bool Ativo { get; set; } = true;

    public bool PerfilPadrao { get; set; }

    public DateTime DataCadastro { get; set; }

    public DateTime? DataAtualizacao { get; set; }

    public Empresa Empresa { get; set; } = null!;

}
