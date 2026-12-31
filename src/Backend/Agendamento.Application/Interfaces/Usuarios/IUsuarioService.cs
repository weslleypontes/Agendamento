
using Agendamento.Application.Models.Usuarios;

namespace Agendamento.Application.Interfaces.Usuarios;

public interface IUsuarioService
{
    Task<Guid> CriarAsync(
        Guid empresaId,
        Guid usuarioSolicitanteId,
        CriarUsuarioRequest request,
        CancellationToken cancellationToken = default);

    Task<UsuarioPaginadoResponse> ConsultarAsync(
        Guid empresaId,
        string? busca,
        int pagina = 1,
        int tamanhoPagina = 20,
        CancellationToken cancellationToken = default,
        bool? ativo = null);

    Task<UsuarioDetalheResponse?> ConsultarPorIdAsync(
    Guid empresaId,
    Guid usuarioId,
    CancellationToken cancellationToken = default);

    Task AtualizarAsync(
    Guid empresaId,
    Guid usuarioSolicitanteId,
    Guid usuarioId,
    AtualizarUsuarioRequest request,
    CancellationToken cancellationToken = default);

    Task InativarAsync(
    Guid empresaId,
    Guid usuarioSolicitanteId,
    Guid usuarioId,
    CancellationToken cancellationToken = default);

    Task ReativarAsync(
    Guid empresaId,
    Guid usuarioSolicitanteId,
    Guid usuarioId,
    CancellationToken cancellationToken = default);

}
