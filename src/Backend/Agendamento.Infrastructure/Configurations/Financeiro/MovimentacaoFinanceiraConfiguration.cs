
using Agendamento.Domain.Entities.Financeiro;
using Agendamento.Domain.Entities.Empresas;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Agendamento.Infrastructure.Configurations.Financeiro;

public class MovimentacaoFinanceiraConfiguration
    : IEntityTypeConfiguration<MovimentacaoFinanceira>
{
    public void Configure(EntityTypeBuilder<MovimentacaoFinanceira> builder)
    {
        builder.ToTable("MovimentacaoFinanceira", table =>
        {
            table.HasCheckConstraint(
                "CK_MovimentacaoFinanceira_FormaPagamento",
                "[FormaPagamento] BETWEEN 1 AND 7");

            table.HasCheckConstraint(
                "CK_MovimentacaoFinanceira_Valor",
                "[Valor] > 0");
        });

        builder.HasKey(m => m.Id);

        builder.Property(m => m.Id)
            .ValueGeneratedOnAdd();

        builder.HasAlternateKey(m => new { m.EmpresaId, m.Id })
            .HasName("AK_MovimentacaoFinanceira_EmpresaId_Id");

        builder.Property(m => m.EmpresaId)
            .IsRequired();

        builder.Property(m => m.UnidadeId)
            .IsRequired();

        builder.HasOne<Empresa>()
            .WithMany()
            .HasForeignKey(m => m.EmpresaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(m => m.Unidade)
            .WithMany()
            .HasForeignKey(m => new { m.EmpresaId, m.UnidadeId })
            .HasPrincipalKey(u => new { u.EmpresaId, u.Id })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(m => m.LancamentoFinanceiro)
            .WithMany()
            .HasForeignKey(m => new
            {
                m.EmpresaId,
                m.UnidadeId,
                m.LancamentoFinanceiroId
            })
            .HasPrincipalKey(l => new
            {
                l.EmpresaId,
                l.UnidadeId,
                l.Id
            })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(m => m.ContaFinanceira)
            .WithMany()
            .HasForeignKey(m => new
            {
                m.EmpresaId,
                m.UnidadeId,
                m.ContaFinanceiraId
            })
            .HasPrincipalKey(c => new
            {
                c.EmpresaId,
                c.UnidadeId,
                c.Id
            })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(m => m.SessaoCaixa)
            .WithMany()
            .HasForeignKey(m => new
            {
                m.EmpresaId,
                m.UnidadeId,
                m.ContaFinanceiraId,
                m.SessaoCaixaId
            })
            .HasPrincipalKey(s => new
            {
                s.EmpresaId,
                s.UnidadeId,
                s.ContaFinanceiraId,
                s.Id
            })
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(m => m.FormaPagamento)
            .HasConversion<byte>()
            .IsRequired();

        builder.Property(m => m.Valor)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(m => m.DataMovimentacao)
            .HasColumnType("datetime2(0)")
            .IsRequired();

        builder.Property(m => m.Observacoes)
            .HasMaxLength(1000);

        builder.Property(m => m.DataCadastro)
            .HasColumnType("datetime2(0)")
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .IsRequired();

        builder.HasIndex(m => new
        {
            m.EmpresaId,
            m.UnidadeId,
            m.LancamentoFinanceiroId
        })
        .HasDatabaseName("IX_MovimentacaoFinanceira_Empresa_Unidade_Lancamento");

        builder.HasIndex(m => new
        {
            m.EmpresaId,
            m.UnidadeId,
            m.DataMovimentacao
        })
        .HasDatabaseName("IX_MovimentacaoFinanceira_Unidade_Data");

        builder.HasIndex(m => new
        {
            m.EmpresaId,
            m.ContaFinanceiraId,
            m.DataMovimentacao
        })
        .HasDatabaseName("IX_MovimentacaoFinanceira_Conta_Data");
    }
}
