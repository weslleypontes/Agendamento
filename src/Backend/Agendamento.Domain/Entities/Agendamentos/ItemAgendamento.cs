
namespace Agendamento.Domain.Entities.Agendamentos;

public class ItemAgendamento
{
    public Guid Id { get; set; }

    public Guid EmpresaId { get; set; }

    public Guid AgendamentoId { get; set; }

    public Guid ServicoId { get; set; }

    // Cópia dos dados do serviço no momento do agendamento
    public string NomeServico { get; set; } = string.Empty;

    public decimal PrecoAplicado { get; set; }

    public int DuracaoAplicadaMinutos { get; set; }

    // Relacionamentos
    public Agendamento Agendamento { get; set; } = null!;
}
