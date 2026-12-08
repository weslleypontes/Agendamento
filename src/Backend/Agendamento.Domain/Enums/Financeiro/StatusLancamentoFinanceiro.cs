namespace Agendamento.Domain.Enums.Financeiro;

public enum StatusLancamentoFinanceiro : byte
{
    Pendente = 1,
    Pago = 2,
    Recebido = 3,
    Cancelado = 4,
    Atrasado = 5
}