
namespace Agendamento.Domain.Entities.Seguranca;

public class Permissao
{
    public Guid Id { get; set; }

    public string Codigo { get; set; } = string.Empty;

    public string Nome { get; set; } = string.Empty;

    public string Modulo { get; set; } = string.Empty;

    public string? Descricao { get; set; }

    public bool Ativo { get; set; } = true;

    public DateTime DataCadastro { get; set; }
}
