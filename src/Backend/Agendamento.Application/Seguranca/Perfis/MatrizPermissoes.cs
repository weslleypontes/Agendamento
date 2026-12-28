
namespace Agendamento.Application.Seguranca.Perfis;

public sealed record PerfilPermissoesDefinicao(
    string PerfilCodigo,
    IReadOnlyCollection<string> Permissoes);

public static class MatrizPermissoes
{
    public static IReadOnlyCollection<PerfilPermissoesDefinicao> Todas { get; } =
    [
        // Administrador: todas as permissões cadastradas no sistema.
        new(
            PerfilCodigos.Administrador,
            Array.Empty<string>()),

        // Gerente: gerenciamento da operação e da empresa.
        new(
            PerfilCodigos.Gerente,
            [
                "EMPRESA.CONSULTAR",

                "UNIDADE.CONSULTAR",
                "UNIDADE.CRIAR",
                "UNIDADE.EDITAR",
                "UNIDADE.INATIVAR",
                "UNIDADE.CONFIGURAR",

                "USUARIO.CONSULTAR",
                "USUARIO.CRIAR",
                "USUARIO.EDITAR",
                "USUARIO.INATIVAR",
                "USUARIO.GERENCIAR_PERFIS",
                "USUARIO.GERENCIAR_UNIDADES",

                "CLIENTE.CONSULTAR",
                "CLIENTE.CRIAR",
                "CLIENTE.EDITAR",
                "CLIENTE.INATIVAR",

                "PROFISSIONAL.CONSULTAR",
                "PROFISSIONAL.CRIAR",
                "PROFISSIONAL.EDITAR",
                "PROFISSIONAL.INATIVAR",
                "PROFISSIONAL.GERENCIAR_UNIDADES",
                "PROFISSIONAL.GERENCIAR_SERVICOS",
                "PROFISSIONAL.GERENCIAR_HORARIOS",
                "PROFISSIONAL.GERENCIAR_BLOQUEIOS",

                "SERVICO.CONSULTAR",
                "SERVICO.CRIAR",
                "SERVICO.EDITAR",
                "SERVICO.INATIVAR",

                "AGENDAMENTO.CONSULTAR",
                "AGENDAMENTO.CRIAR",
                "AGENDAMENTO.EDITAR",
                "AGENDAMENTO.CONFIRMAR",
                "AGENDAMENTO.CANCELAR",
                "AGENDAMENTO.INICIAR",
                "AGENDAMENTO.CONCLUIR",
                "AGENDAMENTO.NAO_COMPARECEU",

                "FINANCEIRO.CONSULTAR",
                "FINANCEIRO.LANCAR",
                "FINANCEIRO.EDITAR",
                "FINANCEIRO.CANCELAR",
                "FINANCEIRO.REGISTRAR_PAGAMENTO",
                "FINANCEIRO.REGISTRAR_RECEBIMENTO",
                "FINANCEIRO.GERENCIAR_CONTAS",
                "FINANCEIRO.GERENCIAR_CATEGORIAS",
                "FINANCEIRO.GERENCIAR_DESPESAS_RECORRENTES",
                "FINANCEIRO.GERENCIAR_CAIXA",

                "RELATORIO.AGENDAMENTOS",
                "RELATORIO.FINANCEIRO",
                "RELATORIO.PROFISSIONAIS"
            ]),

        // Atendente: atendimento, clientes e agendamentos.
        new(
            PerfilCodigos.Atendente,
            [
                "UNIDADE.CONSULTAR",

                "CLIENTE.CONSULTAR",
                "CLIENTE.CRIAR",
                "CLIENTE.EDITAR",
                "CLIENTE.INATIVAR",

                "PROFISSIONAL.CONSULTAR",

                "SERVICO.CONSULTAR",

                "AGENDAMENTO.CONSULTAR",
                "AGENDAMENTO.CRIAR",
                "AGENDAMENTO.EDITAR",
                "AGENDAMENTO.CONFIRMAR",
                "AGENDAMENTO.CANCELAR",
                "AGENDAMENTO.INICIAR",
                "AGENDAMENTO.CONCLUIR",
                "AGENDAMENTO.NAO_COMPARECEU"
            ]),

        // Profissional: agenda e execução dos próprios atendimentos.
        new(
            PerfilCodigos.Profissional,
            [
                "UNIDADE.CONSULTAR",

                "CLIENTE.CONSULTAR",

                "PROFISSIONAL.CONSULTAR",
                "PROFISSIONAL.GERENCIAR_HORARIOS",
                "PROFISSIONAL.GERENCIAR_BLOQUEIOS",

                "SERVICO.CONSULTAR",

                "AGENDAMENTO.CONSULTAR",
                "AGENDAMENTO.INICIAR",
                "AGENDAMENTO.CONCLUIR",
                "AGENDAMENTO.NAO_COMPARECEU"
            ])
    ];
}
