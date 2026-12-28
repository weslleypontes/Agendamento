
namespace Agendamento.Application.Seguranca.Permissoes;

public static class PermissaoCodigos
{
    public static class Empresa
    {
        public const string Consultar = "EMPRESA.CONSULTAR";
        public const string Editar = "EMPRESA.EDITAR";
    }

    public static class Unidade
    {
        public const string Consultar = "UNIDADE.CONSULTAR";
        public const string Criar = "UNIDADE.CRIAR";
        public const string Editar = "UNIDADE.EDITAR";
        public const string Inativar = "UNIDADE.INATIVAR";
        public const string Configurar = "UNIDADE.CONFIGURAR";
    }

    public static class Usuario
    {
        public const string Consultar = "USUARIO.CONSULTAR";
        public const string Criar = "USUARIO.CRIAR";
        public const string Editar = "USUARIO.EDITAR";
        public const string Inativar = "USUARIO.INATIVAR";
        public const string GerenciarPerfis = "USUARIO.GERENCIAR_PERFIS";
        public const string GerenciarUnidades = "USUARIO.GERENCIAR_UNIDADES";
    }

    public static class Cliente
    {
        public const string Consultar = "CLIENTE.CONSULTAR";
        public const string Criar = "CLIENTE.CRIAR";
        public const string Editar = "CLIENTE.EDITAR";
        public const string Inativar = "CLIENTE.INATIVAR";
    }

    public static class Profissional
    {
        public const string Consultar = "PROFISSIONAL.CONSULTAR";
        public const string Criar = "PROFISSIONAL.CRIAR";
        public const string Editar = "PROFISSIONAL.EDITAR";
        public const string Inativar = "PROFISSIONAL.INATIVAR";
        public const string GerenciarUnidades = "PROFISSIONAL.GERENCIAR_UNIDADES";
        public const string GerenciarServicos = "PROFISSIONAL.GERENCIAR_SERVICOS";
        public const string GerenciarHorarios = "PROFISSIONAL.GERENCIAR_HORARIOS";
        public const string GerenciarBloqueios = "PROFISSIONAL.GERENCIAR_BLOQUEIOS";
    }

    public static class Servico
    {
        public const string Consultar = "SERVICO.CONSULTAR";
        public const string Criar = "SERVICO.CRIAR";
        public const string Editar = "SERVICO.EDITAR";
        public const string Inativar = "SERVICO.INATIVAR";
    }

    public static class Agendamento
    {
        public const string Consultar = "AGENDAMENTO.CONSULTAR";
        public const string Criar = "AGENDAMENTO.CRIAR";
        public const string Editar = "AGENDAMENTO.EDITAR";
        public const string Confirmar = "AGENDAMENTO.CONFIRMAR";
        public const string Cancelar = "AGENDAMENTO.CANCELAR";
        public const string Iniciar = "AGENDAMENTO.INICIAR";
        public const string Concluir = "AGENDAMENTO.CONCLUIR";
        public const string NaoCompareceu = "AGENDAMENTO.NAO_COMPARECEU";
    }

    public static class Financeiro
    {
        public const string Consultar = "FINANCEIRO.CONSULTAR";
        public const string Lancar = "FINANCEIRO.LANCAR";
        public const string Editar = "FINANCEIRO.EDITAR";
        public const string Cancelar = "FINANCEIRO.CANCELAR";
        public const string RegistrarPagamento = "FINANCEIRO.REGISTRAR_PAGAMENTO";
        public const string RegistrarRecebimento = "FINANCEIRO.REGISTRAR_RECEBIMENTO";
        public const string GerenciarContas = "FINANCEIRO.GERENCIAR_CONTAS";
        public const string GerenciarCategorias = "FINANCEIRO.GERENCIAR_CATEGORIAS";
        public const string GerenciarDespesasRecorrentes = "FINANCEIRO.GERENCIAR_DESPESAS_RECORRENTES";
        public const string GerenciarCaixa = "FINANCEIRO.GERENCIAR_CAIXA";
    }

    public static class Relatorio
    {
        public const string Agendamentos = "RELATORIO.AGENDAMENTOS";
        public const string Financeiro = "RELATORIO.FINANCEIRO";
        public const string Profissionais = "RELATORIO.PROFISSIONAIS";
    }
}
