using Agendamento.Application.Models.Clientes;

namespace Agendamento.Application.Interfaces.Clientes;

public interface IClienteService
{
    Task<Guid> CriarAsync(
        Guid empresaId,
        CriarClienteRequest request,
        CancellationToken cancellationToken = default);

    Task<ClientePaginadoResponse> ConsultarAsync(
        Guid empresaId,
        Guid usuarioSolicitanteId,
        string? busca,
        bool? ativo,
        int pagina,
        int tamanhoPagina,
        CancellationToken cancellationToken = default);

    Task<ClienteDetalheResponse?> ConsultarPorIdAsync(
        Guid empresaId,
        Guid usuarioSolicitanteId,
        Guid clienteId,
        CancellationToken cancellationToken = default);

    Task AtualizarAsync(
        Guid empresaId,
        Guid clienteId,
        AtualizarClienteRequest request,
        CancellationToken cancellationToken = default);

    Task InativarAsync(
        Guid empresaId,
        Guid clienteId,
        CancellationToken cancellationToken = default);

    Task ReativarAsync(
        Guid empresaId,
        Guid clienteId,
        CancellationToken cancellationToken = default);
}
