
namespace Agendamento.Application.Interfaces.Seguranca;

public interface IPermissaoService
{
    Task<bool> UsuarioPossuiPermissaoAsync(
        Guid usuarioId,
        Guid empresaId,
        Guid unidadeId,
        string codigoPermissao,
        CancellationToken cancellationToken = default);
}
