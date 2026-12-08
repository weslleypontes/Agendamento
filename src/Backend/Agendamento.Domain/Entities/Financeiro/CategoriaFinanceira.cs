
using Agendamento.Domain.Entities.Empresas;
using Agendamento.Domain.Enums.Financeiro;

namespace Agendamento.Domain.Entities.Financeiro;

public class CategoriaFinanceira
{
    public Guid Id { get; set; }

    public Guid EmpresaId { get; set; }

    public string Nome { get; set; } = string.Empty;

    public TipoLancamentoFinanceiro Tipo { get; set; }

    public string? Descricao { get; set; }

    public bool Ativo { get; set; } = true;

    public DateTime DataCadastro { get; set; }

    public DateTime? DataAtualizacao { get; set; }

    public Empresa Empresa { get; set; } = null!;
}
