
using Agendamento.Domain.Entities.Empresas;
using Agendamento.Domain.Enums.Financeiro;

namespace Agendamento.Domain.Entities.Financeiro;

public class LancamentoFinanceiro
{
    public Guid Id { get; set; }

    public Guid EmpresaId { get; set; }

    public Guid UnidadeId { get; set; }

    public Guid CategoriaFinanceiraId { get; set; }

    public Guid? AgendamentoId { get; set; }

    public Guid? DespesaRecorrenteId { get; set; }

    public TipoLancamentoFinanceiro Tipo { get; set; }

    public StatusLancamentoFinanceiro Status { get; set; }
        = StatusLancamentoFinanceiro.Pendente;

    public string Descricao { get; set; } = string.Empty;

    public decimal Valor { get; set; }

    public DateTime DataCompetencia { get; set; }

    public DateTime DataVencimento { get; set; }

    public string? Observacoes { get; set; }

    public DateTime DataCadastro { get; set; }

    public DateTime? DataAtualizacao { get; set; }

    public Unidade Unidade { get; set; } = null!;

    public CategoriaFinanceira CategoriaFinanceira { get; set; }
        = null!;

    public Agendamento.Domain.Entities.Agendamentos.Agendamento? Agendamento { get; set; }
}
