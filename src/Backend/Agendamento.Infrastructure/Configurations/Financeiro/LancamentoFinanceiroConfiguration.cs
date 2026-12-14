
using Agendamento.Domain.Entities.Financeiro;
using Agendamento.Domain.Entities.Empresas;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Agendamento.Infrastructure.Configurations.Financeiro;

public class LancamentoFinanceiroConfiguration
    : IEntityTypeConfiguration<LancamentoFinanceiro>
{
    public void Configure(EntityTypeBuilder<LancamentoFinanceiro> builder)
    {
        builder.ToTable("LancamentoFinanceiro", table =>
        {
            table.HasCheckConstraint(
                "CK_LancamentoFinanceiro_Tipo",
                "[Tipo] IN (1, 2)");

            table.HasCheckConstraint(
                "CK_LancamentoFinanceiro_Status",
                "[Status] BETWEEN 1 AND 5");

            table.HasCheckConstraint(
                "CK_LancamentoFinanceiro_Valor",
                "[Valor] > 0");

            table.HasCheckConstraint(
                "CK_LancamentoFinanceiro_Descricao",
                "LEN(LTRIM(RTRIM([Descricao]))) > 0");

            table.HasCheckConstraint(
                "CK_LancamentoFinanceiro_Status_Tipo",
                "([Tipo] = 1 AND [Status] IN (1, 3, 4, 5)) OR " +
                "([Tipo] = 2 AND [Status] IN (1, 2, 4, 5))");

            table.HasCheckConstraint(
                "CK_LancamentoFinanceiro_Origem",
                "([AgendamentoId] IS NULL OR " +
                "([Tipo] = 1 AND [DespesaRecorrenteId] IS NULL)) AND " +
                "([DespesaRecorrenteId] IS NULL OR " +
                "([Tipo] = 2 AND [AgendamentoId] IS NULL))");
        });

        builder.HasKey(l => l.Id);

        builder.Property(l => l.Id)
            .ValueGeneratedOnAdd();

        builder.HasAlternateKey(l => new { l.EmpresaId, l.Id })
            .HasName("AK_LancamentoFinanceiro_EmpresaId_Id");

        builder.HasAlternateKey(l => new
        {
            l.EmpresaId,
            l.UnidadeId,
            l.Id
        })
            .HasName("AK_LancamentoFinanceiro_Empresa_Unidade_Id");

        builder.Property(l => l.EmpresaId)
            .IsRequired();

        builder.Property(l => l.UnidadeId)
            .IsRequired();

        builder.HasOne<Empresa>()
            .WithMany()
            .HasForeignKey(l => l.EmpresaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(l => l.Unidade)
            .WithMany()
            .HasForeignKey(l => new { l.EmpresaId, l.UnidadeId })
            .HasPrincipalKey(u => new { u.EmpresaId, u.Id })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(l => l.CategoriaFinanceira)
            .WithMany()
            .HasForeignKey(l => new
            {
                l.EmpresaId,
                l.CategoriaFinanceiraId
            })
            .HasPrincipalKey(c => new { c.EmpresaId, c.Id })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(l => l.Agendamento)
            .WithMany()
            .HasForeignKey(l => new
            {
                l.EmpresaId,
                l.UnidadeId,
                l.AgendamentoId
            })
            .HasPrincipalKey(a => new
            {
                a.EmpresaId,
                a.UnidadeId,
                a.Id
            })
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Agendamento.Domain.Entities.Financeiro.DespesaRecorrente>()
            .WithMany()
            .HasForeignKey(l => new
            {
                l.EmpresaId,
                l.UnidadeId,
                l.DespesaRecorrenteId
            })
            .HasPrincipalKey(d => new
            {
                d.EmpresaId,
                d.UnidadeId,
                d.Id
            })
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(l => l.Tipo)
            .HasConversion<byte>()
            .IsRequired();

        builder.Property(l => l.Status)
            .HasConversion<byte>()
            .HasDefaultValue((byte)1)
            .IsRequired();

        builder.Property(l => l.Descricao)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(l => l.Valor)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(l => l.DataCompetencia)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(l => l.DataVencimento)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(l => l.Observacoes)
            .HasMaxLength(1000);

        builder.Property(l => l.DataCadastro)
            .HasColumnType("datetime2(0)")
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .IsRequired();

        builder.Property(l => l.DataAtualizacao)
            .HasColumnType("datetime2(0)");

        builder.HasIndex(l => new
        {
            l.EmpresaId,
            l.UnidadeId,
            l.Status,
            l.DataVencimento
        })
        .HasDatabaseName("IX_LancamentoFinanceiro_Unidade_Status_Vencimento");

        builder.HasIndex(l => new
        {
            l.EmpresaId,
            l.CategoriaFinanceiraId,
            l.DataCompetencia
        })
        .HasDatabaseName("IX_LancamentoFinanceiro_Categoria_Competencia");

        builder.HasIndex(l => new
        {
            l.EmpresaId,
            l.UnidadeId,
            l.AgendamentoId
        })
        .IsUnique()
        .HasFilter("[AgendamentoId] IS NOT NULL AND [Tipo] = 1")
        .HasDatabaseName("UX_LancamentoFinanceiro_Empresa_Unidade_Agendamento_Receita");

        builder.HasIndex(l => new
        {
            l.EmpresaId,
            l.UnidadeId,
            l.DespesaRecorrenteId,
            l.DataCompetencia
        })
        .IsUnique()
        .HasFilter("[DespesaRecorrenteId] IS NOT NULL AND [Tipo] = 2")
        .HasDatabaseName("UX_LancamentoFinanceiro_DespesaRecorrente_Competencia");
    }
}
