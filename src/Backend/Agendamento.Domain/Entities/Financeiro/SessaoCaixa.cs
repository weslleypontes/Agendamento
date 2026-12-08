
using Agendamento.Domain.Entities.Empresas;
using Agendamento.Domain.Enums.Financeiro;

namespace Agendamento.Domain.Entities.Financeiro;

public class SessaoCaixa
{
    public Guid Id { get; set; }

    public Guid EmpresaId { get; set; }

    public Guid UnidadeId { get; set; }

    public Guid ContaFinanceiraId { get; set; }

    public StatusSessaoCaixa Status { get; set; }
        = StatusSessaoCaixa.Aberto;

    public decimal ValorAbertura { get; set; }

    public decimal? ValorFechamento { get; set; }

    public decimal? ValorEsperado { get; set; }

    public DateTime DataAbertura { get; set; }

    public DateTime? DataFechamento { get; set; }

    public string? ObservacoesAbertura { get; set; }

    public string? ObservacoesFechamento { get; set; }

    public DateTime DataCadastro { get; set; }

    public ContaFinanceira ContaFinanceira { get; set; }
        = null!;

    public Unidade Unidade { get; set; } = null!;
}
