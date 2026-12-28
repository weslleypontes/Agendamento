
using Agendamento.Application.Models.Autenticacao;

namespace Agendamento.Application.Interfaces.Autenticacao;

public interface IAutenticacaoService
{
    Task<LoginResponse> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default);
}
