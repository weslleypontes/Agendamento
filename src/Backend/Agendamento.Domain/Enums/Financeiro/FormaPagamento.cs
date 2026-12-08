namespace Agendamento.Domain.Enums.Financeiro;

public enum FormaPagamento : byte
{
    Dinheiro = 1,
    Pix = 2,
    CartaoCredito = 3,
    CartaoDebito = 4,
    Transferencia = 5,
    Boleto = 6,
    Outro = 7
}