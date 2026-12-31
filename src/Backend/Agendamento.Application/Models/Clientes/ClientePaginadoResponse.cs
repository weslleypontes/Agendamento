
namespace Agendamento.Application.Models.Clientes;

public sealed class ClientePaginadoResponse
{
    public int Pagina { get; init; }

    public int TamanhoPagina { get; init; }

    public int TotalRegistros { get; init; }

    public int TotalPaginas { get; init; }

    public IReadOnlyCollection<ClienteListaItemResponse> Itens { get; init; }
        = [];
}
