
using Agendamento.Domain.Entities.Empresas;

namespace Agendamento.Domain.Entities.Financeiro;

public class ContaFinanceira
{
    public Guid Id { get; set; }

    public Guid EmpresaId { get; set; }

    public Guid UnidadeId { get; set; }

    public string Nome { get; set; } = string.Empty;

    public string? Descricao { get; set; }

    public bool Ativo { get; set; } = true;

    public DateTime DataCadastro { get; set; }

    public DateTime? DataAtualizacao { get; set; }

    public Unidade Unidade { get; set; } = null!;
}
