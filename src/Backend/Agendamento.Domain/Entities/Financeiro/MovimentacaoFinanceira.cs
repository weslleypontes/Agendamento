
using Agendamento.Domain.Entities.Empresas;
using Agendamento.Domain.Enums.Financeiro;

namespace Agendamento.Domain.Entities.Financeiro;

public class MovimentacaoFinanceira
{
    public Guid Id { get; set; }

    public Guid EmpresaId { get; set; }

    public Guid UnidadeId { get; set; }

    public Guid LancamentoFinanceiroId { get; set; }

    public Guid ContaFinanceiraId { get; set; }

    public Guid? SessaoCaixaId { get; set; }

    public FormaPagamento FormaPagamento { get; set; }

    public decimal Valor { get; set; }

    public DateTime DataMovimentacao { get; set; }

    public string? Observacoes { get; set; }

    public DateTime DataCadastro { get; set; }

    public LancamentoFinanceiro LancamentoFinanceiro { get; set; }
        = null!;

    public ContaFinanceira ContaFinanceira { get; set; }
        = null!;

    public Unidade Unidade { get; set; } = null!;

    public SessaoCaixa? SessaoCaixa { get; set; }
}
