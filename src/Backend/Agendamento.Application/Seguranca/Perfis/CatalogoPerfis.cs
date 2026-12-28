
namespace Agendamento.Application.Seguranca.Perfis;

public sealed record PerfilDefinicao(
    string Codigo,
    string Nome,
    string Descricao,
    bool PerfilPadrao);

public static class CatalogoPerfis
{
    public static IReadOnlyCollection<PerfilDefinicao> Todos { get; } =
    [
        new(
            PerfilCodigos.Administrador,
            "Administrador",
            "Possui acesso a todas as funcionalidades e permissões disponíveis no sistema.",
            true),

        new(
            PerfilCodigos.Gerente,
            "Gerente",
            "Gerencia a operação da empresa, unidades, usuários, agendamentos e atividades financeiras.",
            false),

        new(
            PerfilCodigos.Atendente,
            "Atendente",
            "Realiza operações de atendimento, cadastro de clientes e gerenciamento de agendamentos.",
            false),

        new(
            PerfilCodigos.Profissional,
            "Profissional",
            "Acompanha sua própria agenda e executa as atividades relacionadas aos seus atendimentos.",
            false)
    ];
}
