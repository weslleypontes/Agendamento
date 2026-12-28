
using Agendamento.Domain.Entities.Empresas;
using Agendamento.Application.Models.Empresas;

namespace Agendamento.Application.Interfaces.Empresas;

public interface IEmpresaService
{
    Task<Empresa> CriarAsync(
        CriarEmpresaRequest request,
        CancellationToken cancellationToken = default);
}
