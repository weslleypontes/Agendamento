using Agendamento.Application.Models.Clientes;

namespace Agendamento.Application.Validators.Clientes;

public sealed class AtualizarClienteValidator
{
    public IReadOnlyCollection<string> Validar(AtualizarClienteRequest request)
    {
        if (request is null)
            return ["Os dados do cliente são obrigatórios."];

        return ClienteRegras.Validar(
            request.TipoPessoa,
            request.Nome,
            request.Telefone,
            request.Email,
            request.Documento,
            request.DataNascimento,
            request.Observacoes);
    }
}
