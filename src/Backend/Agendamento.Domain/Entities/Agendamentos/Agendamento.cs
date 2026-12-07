using Agendamento.Domain.Entities.Clientes;
using Agendamento.Domain.Entities.Empresas;
using Agendamento.Domain.Entities.Profissionais;
using Agendamento.Domain.Enums;

namespace Agendamento.Domain.Entities.Agendamentos;

public class Agendamento
{
    public Guid Id { get; set; }

    public Guid EmpresaId { get; set; }

    public Guid UnidadeId { get; set; }

    public Guid ClienteId { get; set; }

    public Guid ProfissionalUnidadeId { get; set; }

    public DateTime DataHoraInicioUtc { get; set; }

    public DateTime DataHoraFimUtc { get; set; }

    public string FusoHorario { get; set; } = string.Empty;

    public StatusAgendamento Status { get; set; }
        = StatusAgendamento.Pendente;

    public string? Observacoes { get; set; }

    public DateTime DataCadastro { get; set; }

    public DateTime? DataAtualizacao { get; set; }

    // Relacionamentos
    public Unidade Unidade { get; set; } = null!;

    public Cliente Cliente { get; set; } = null!;

    public ProfissionalUnidade ProfissionalUnidade { get; set; }
        = null!;

    public ICollection<ItemAgendamento> Itens { get; set; }
        = new List<ItemAgendamento>();
}