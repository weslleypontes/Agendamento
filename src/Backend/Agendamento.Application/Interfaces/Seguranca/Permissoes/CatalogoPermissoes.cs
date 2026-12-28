
namespace Agendamento.Application.Seguranca.Permissoes;

public sealed record PermissaoDefinicao(
    string Codigo,
    string Nome,
    string Modulo,
    string Descricao);

public static class CatalogoPermissoes
{
    public static IReadOnlyCollection<PermissaoDefinicao> Todas { get; } =
    [
        // EMPRESA
        new(PermissaoCodigos.Empresa.Consultar, "Consultar empresa", "Empresa",
            "Permite consultar os dados da empresa."),

        new(PermissaoCodigos.Empresa.Editar, "Editar empresa", "Empresa",
            "Permite alterar os dados cadastrais da empresa."),

        // UNIDADE
        new(PermissaoCodigos.Unidade.Consultar, "Consultar unidades", "Unidade",
            "Permite consultar as unidades da empresa."),

        new(PermissaoCodigos.Unidade.Criar, "Cadastrar unidades", "Unidade",
            "Permite cadastrar novas unidades."),

        new(PermissaoCodigos.Unidade.Editar, "Editar unidades", "Unidade",
            "Permite alterar os dados das unidades."),

        new(PermissaoCodigos.Unidade.Inativar, "Inativar unidades", "Unidade",
            "Permite inativar unidades."),

        new(PermissaoCodigos.Unidade.Configurar, "Configurar funcionamento", "Unidade",
            "Permite configurar horários e funcionamento das unidades."),

        // USUARIO
        new(PermissaoCodigos.Usuario.Consultar, "Consultar usuários", "Usuário",
            "Permite consultar os usuários vinculados à empresa."),

        new(PermissaoCodigos.Usuario.Criar, "Cadastrar usuários", "Usuário",
            "Permite cadastrar usuários."),

        new(PermissaoCodigos.Usuario.Editar, "Editar usuários", "Usuário",
            "Permite editar os dados dos usuários."),

        new(PermissaoCodigos.Usuario.Inativar, "Inativar usuários", "Usuário",
            "Permite inativar usuários."),

        new(PermissaoCodigos.Usuario.GerenciarPerfis, "Gerenciar perfis de usuários", "Usuário",
            "Permite associar e remover os perfis fixos dos usuários."),

        new(PermissaoCodigos.Usuario.GerenciarUnidades, "Gerenciar unidades dos usuários", "Usuário",
            "Permite configurar as unidades às quais os usuários possuem acesso."),

        // CLIENTE
        new(PermissaoCodigos.Cliente.Consultar, "Consultar clientes", "Cliente",
            "Permite consultar os clientes cadastrados."),

        new(PermissaoCodigos.Cliente.Criar, "Cadastrar clientes", "Cliente",
            "Permite cadastrar clientes."),

        new(PermissaoCodigos.Cliente.Editar, "Editar clientes", "Cliente",
            "Permite alterar os dados dos clientes."),

        new(PermissaoCodigos.Cliente.Inativar, "Inativar clientes", "Cliente",
            "Permite inativar clientes."),

        // PROFISSIONAL
        new(PermissaoCodigos.Profissional.Consultar, "Consultar profissionais", "Profissional",
            "Permite consultar os profissionais cadastrados."),

        new(PermissaoCodigos.Profissional.Criar, "Cadastrar profissionais", "Profissional",
            "Permite cadastrar profissionais."),

        new(PermissaoCodigos.Profissional.Editar, "Editar profissionais", "Profissional",
            "Permite alterar os dados dos profissionais."),

        new(PermissaoCodigos.Profissional.Inativar, "Inativar profissionais", "Profissional",
            "Permite inativar profissionais."),

        new(PermissaoCodigos.Profissional.GerenciarUnidades, "Gerenciar unidades dos profissionais", "Profissional",
            "Permite vincular profissionais às unidades."),

        new(PermissaoCodigos.Profissional.GerenciarServicos, "Gerenciar serviços dos profissionais", "Profissional",
            "Permite configurar os serviços executados pelos profissionais."),

        new(PermissaoCodigos.Profissional.GerenciarHorarios, "Gerenciar horários dos profissionais", "Profissional",
            "Permite configurar a disponibilidade dos profissionais."),

        new(PermissaoCodigos.Profissional.GerenciarBloqueios, "Gerenciar bloqueios dos profissionais", "Profissional",
            "Permite cadastrar e gerenciar bloqueios de agenda."),

        // SERVICO
        new(PermissaoCodigos.Servico.Consultar, "Consultar serviços", "Serviço",
            "Permite consultar os serviços cadastrados."),

        new(PermissaoCodigos.Servico.Criar, "Cadastrar serviços", "Serviço",
            "Permite cadastrar serviços."),

        new(PermissaoCodigos.Servico.Editar, "Editar serviços", "Serviço",
            "Permite alterar os serviços cadastrados."),

        new(PermissaoCodigos.Servico.Inativar, "Inativar serviços", "Serviço",
            "Permite inativar serviços."),

        // AGENDAMENTO
        new(PermissaoCodigos.Agendamento.Consultar, "Consultar agendamentos", "Agendamento",
            "Permite consultar os agendamentos."),

        new(PermissaoCodigos.Agendamento.Criar, "Criar agendamentos", "Agendamento",
            "Permite criar novos agendamentos."),

        new(PermissaoCodigos.Agendamento.Editar, "Editar agendamentos", "Agendamento",
            "Permite alterar agendamentos."),

        new(PermissaoCodigos.Agendamento.Confirmar, "Confirmar agendamentos", "Agendamento",
            "Permite confirmar agendamentos."),

        new(PermissaoCodigos.Agendamento.Cancelar, "Cancelar agendamentos", "Agendamento",
            "Permite cancelar agendamentos."),

        new(PermissaoCodigos.Agendamento.Iniciar, "Iniciar atendimentos", "Agendamento",
            "Permite iniciar atendimentos."),

        new(PermissaoCodigos.Agendamento.Concluir, "Concluir atendimentos", "Agendamento",
            "Permite concluir atendimentos."),

        new(PermissaoCodigos.Agendamento.NaoCompareceu, "Registrar não comparecimento", "Agendamento",
            "Permite registrar quando o cliente não comparece."),

        // FINANCEIRO
        new(PermissaoCodigos.Financeiro.Consultar, "Consultar financeiro", "Financeiro",
            "Permite consultar informações financeiras."),

        new(PermissaoCodigos.Financeiro.Lancar, "Criar lançamentos", "Financeiro",
            "Permite criar lançamentos financeiros."),

        new(PermissaoCodigos.Financeiro.Editar, "Editar lançamentos", "Financeiro",
            "Permite editar lançamentos financeiros."),

        new(PermissaoCodigos.Financeiro.Cancelar, "Cancelar lançamentos", "Financeiro",
            "Permite cancelar lançamentos financeiros."),

        new(PermissaoCodigos.Financeiro.RegistrarPagamento, "Registrar pagamentos", "Financeiro",
            "Permite registrar pagamentos."),

        new(PermissaoCodigos.Financeiro.RegistrarRecebimento, "Registrar recebimentos", "Financeiro",
            "Permite registrar recebimentos."),

        new(PermissaoCodigos.Financeiro.GerenciarContas, "Gerenciar contas financeiras", "Financeiro",
            "Permite gerenciar contas financeiras."),

        new(PermissaoCodigos.Financeiro.GerenciarCategorias, "Gerenciar categorias financeiras", "Financeiro",
            "Permite gerenciar categorias de receitas e despesas."),

        new(PermissaoCodigos.Financeiro.GerenciarDespesasRecorrentes, "Gerenciar despesas recorrentes", "Financeiro",
            "Permite gerenciar despesas recorrentes."),

        new(PermissaoCodigos.Financeiro.GerenciarCaixa, "Gerenciar caixa", "Financeiro",
            "Permite abrir, movimentar e fechar o caixa."),

        // RELATORIO
        new(PermissaoCodigos.Relatorio.Agendamentos, "Relatórios de agendamentos", "Relatório",
            "Permite consultar relatórios de agendamentos."),

        new(PermissaoCodigos.Relatorio.Financeiro, "Relatórios financeiros", "Relatório",
            "Permite consultar relatórios financeiros."),

        new(PermissaoCodigos.Relatorio.Profissionais, "Relatórios de profissionais", "Relatório",
            "Permite consultar relatórios de profissionais.")
    ];
}
