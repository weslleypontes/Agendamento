
using Agendamento.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Agendamento.Domain.Entities.Empresas;
using Agendamento.Domain.Entities.Clientes;
using Agendamento.Domain.Entities.Profissionais;
using Agendamento.Domain.Entities.Agendamentos;
using Agendamento.Domain.Entities.Financeiro;
using Agendamento.Domain.Entities.Seguranca;

namespace Agendamento.Infrastructure.Data;

public class AppDbContext : IdentityUserContext<UsuarioIdentity, Guid>
{
    public AppDbContext(
        DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    // Empresa e Unidades
    public DbSet<Empresa> Empresas => Set<Empresa>();

    public DbSet<Unidade> Unidades => Set<Unidade>();

    public DbSet<HorarioFuncionamento> HorariosFuncionamento
        => Set<HorarioFuncionamento>();

    public DbSet<ExcecaoFuncionamento> ExcecoesFuncionamento
        => Set<ExcecaoFuncionamento>();

    public DbSet<PeriodoFuncionamentoExcepcional>
        PeriodosFuncionamentoExcepcional
        => Set<PeriodoFuncionamentoExcepcional>();

    public DbSet<ConfiguracaoAgendamento> ConfiguracoesAgendamento
        => Set<ConfiguracaoAgendamento>();

    public DbSet<AuditoriaEmpresa> AuditoriasEmpresa
        => Set<AuditoriaEmpresa>();
    //Clientes
    public DbSet<Cliente> Clientes => Set<Cliente>();

    // Profissionais e Serviços
    public DbSet<Profissional> Profissionais => Set<Profissional>();

    public DbSet<ProfissionalUnidade> ProfissionaisUnidades
        => Set<ProfissionalUnidade>();

    public DbSet<Servico> Servicos => Set<Servico>();

    public DbSet<ProfissionalServico> ProfissionaisServicos
        => Set<ProfissionalServico>();

    public DbSet<DisponibilidadeProfissional> DisponibilidadesProfissionais
        => Set<DisponibilidadeProfissional>();

    public DbSet<BloqueioProfissional> BloqueiosProfissionais
        => Set<BloqueioProfissional>();

    public DbSet<ProfissionalUsuario> ProfissionaisUsuarios
        => Set<ProfissionalUsuario>();

    //Agendamentos
    public DbSet<Agendamento.Domain.Entities.Agendamentos.Agendamento> Agendamentos
    => Set<Agendamento.Domain.Entities.Agendamentos.Agendamento>();

    public DbSet<ItemAgendamento> ItensAgendamento
        => Set<ItemAgendamento>();

    //Financeiro
    public DbSet<ContaFinanceira> ContasFinanceiras
    => Set<ContaFinanceira>();

    public DbSet<CategoriaFinanceira> CategoriasFinanceiras
        => Set<CategoriaFinanceira>();

    public DbSet<LancamentoFinanceiro> LancamentosFinanceiros
        => Set<LancamentoFinanceiro>();

    public DbSet<MovimentacaoFinanceira> MovimentacoesFinanceiras
        => Set<MovimentacaoFinanceira>();

    public DbSet<SessaoCaixa> SessoesCaixa
        => Set<SessaoCaixa>();

    public DbSet<DespesaRecorrente> DespesasRecorrentes
        => Set<DespesaRecorrente>();

    //Segurança
    public DbSet<UsuarioEmpresa> UsuariosEmpresas => Set<UsuarioEmpresa>();

    public DbSet<UsuarioUnidade> UsuariosUnidades => Set<UsuarioUnidade>();

    public DbSet<Perfil> Perfis => Set<Perfil>();

    public DbSet<UsuarioPerfil> UsuariosPerfis => Set<UsuarioPerfil>();

    public DbSet<Permissao> Permissoes => Set<Permissao>();

    public DbSet<PerfilPermissao> PerfisPermissoes => Set<PerfilPermissao>();


    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(
            typeof(AppDbContext).Assembly);

        builder.Entity<UsuarioIdentity>(entity =>
        {
            entity.ToTable("Usuario");

            entity.Property(u => u.Nome)
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(u => u.Ativo)
                .HasDefaultValue(true);

            entity.Property(u => u.DataCadastro)
                .HasColumnType("datetime2(0)")
                .HasDefaultValueSql("SYSUTCDATETIME()");

            entity.Property(u => u.UltimoAcesso)
                .HasColumnType("datetime2(0)");

            entity.HasIndex(u => u.NormalizedEmail)
                .IsUnique()
                .HasDatabaseName("UX_Usuario_NormalizedEmail")
                .HasFilter("[NormalizedEmail] IS NOT NULL");
        });
    }
}
