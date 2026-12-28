
namespace Agendamento.Application.Interfaces.Seguranca;

public interface ISegurancaInicializacaoService
{
    Task InicializarAsync(
        CancellationToken cancellationToken = default);

    Task InicializarEmpresaAsync(
        Guid empresaId,
        CancellationToken cancellationToken = default);

    Task SincronizarEmpresaAsync(
        Guid empresaId,
        CancellationToken cancellationToken = default);
}
