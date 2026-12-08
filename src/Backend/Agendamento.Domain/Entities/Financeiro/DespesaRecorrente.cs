
using Agendamento.Domain.Entities.Empresas;
using Agendamento.Domain.Enums.Financeiro;

namespace Agendamento.Domain.Entities.Financeiro;

public class DespesaRecorrente
{
    public Guid Id { get; set; }

    public Guid EmpresaId { get; set; }

    public Guid UnidadeId { get; set; }

    public Guid CategoriaFinanceiraId { get; set; }

    public string Descricao { get; set; } = string.Empty;

    public decimal Valor { get; set; }

    public PeriodicidadeDespesa Periodicidade { get; set; }

    public DateTime DataInicio { get; set; }

    public DateTime? DataFim { get; set; }

    public DateTime ProximaDataGeracao { get; set; }

    public bool Ativo { get; set; } = true;

    public string? Observacoes { get; set; }

    public DateTime DataCadastro { get; set; }

    public DateTime? DataAtualizacao { get; set; }

    public Unidade Unidade { get; set; } = null!;

    public CategoriaFinanceira CategoriaFinanceira { get; set; }
        = null!;
}
