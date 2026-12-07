namespace Agendamento.Domain.Enums;

public enum StatusAgendamento : byte
{
    Pendente = 1,
    Confirmado = 2,
    EmAndamento = 3,
    Concluido = 4,
    Cancelado = 5,
    NaoCompareceu = 6
}