namespace Agendamento.Application.Models.Usuarios;

public sealed class UsuarioPaginadoResponse
{
    public int Pagina { get; init; }
    public int TamanhoPagina { get; init; }
    public int TotalRegistros { get; init; }
    public int TotalPaginas { get; init; }

    public IReadOnlyCollection<UsuarioListaItemResponse> Itens { get; init; }
        = [];
}