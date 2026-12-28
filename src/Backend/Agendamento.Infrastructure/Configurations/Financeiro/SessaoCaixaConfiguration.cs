
using Agendamento.Domain.Entities.Empresas;
using Agendamento.Domain.Entities.Financeiro;
using Agendamento.Domain.Enums.Financeiro;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Agendamento.Infrastructure.Configurations.Financeiro;

public class SessaoCaixaConfiguration
    : IEntityTypeConfiguration<SessaoCaixa>
{
    public void Configure(EntityTypeBuilder<SessaoCaixa> builder)
    {
        builder.ToTable("SessaoCaixa");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.Id)
            .ValueGeneratedOnAdd();

        builder.HasAlternateKey(s => new { s.EmpresaId, s.Id })
            .HasName("AK_SessaoCaixa_EmpresaId_Id");

        builder.HasAlternateKey(s => new
        {
            s.EmpresaId,
            s.UnidadeId,
            s.Id
        })
        .HasName("AK_SessaoCaixa_Empresa_Unidade_Id");

        builder.HasAlternateKey(s => new
        {
            s.EmpresaId,
            s.UnidadeId,
            s.ContaFinanceiraId,
            s.Id
        })
        .HasName("AK_SessaoCaixa_Empresa_Unidade_Conta_Id");

        builder.Property(s => s.EmpresaId)
            .IsRequired();

        builder.Property(s => s.UnidadeId)
            .IsRequired();

        builder.HasOne<Empresa>()
            .WithMany()
            .HasForeignKey(s => s.EmpresaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(s => s.Unidade)
            .WithMany()
            .HasForeignKey(s => new { s.EmpresaId, s.UnidadeId })
            .HasPrincipalKey(u => new { u.EmpresaId, u.Id })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(s => s.ContaFinanceira)
            .WithMany()
            .HasForeignKey(s => new
            {
                s.EmpresaId,
                s.UnidadeId,
                s.ContaFinanceiraId
            })
            .HasPrincipalKey(c => new
            {
                c.EmpresaId,
                c.UnidadeId,
                c.Id
            })
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(s => s.Status)
    .HasConversion<byte>()
    .HasDefaultValue(StatusSessaoCaixa.Aberto)
    .HasSentinel((StatusSessaoCaixa)0)
    .IsRequired();

        builder.Property(s => s.ValorAbertura)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(s => s.ValorFechamento)
            .HasColumnType("decimal(18,2)");

        builder.Property(s => s.ValorEsperado)
            .HasColumnType("decimal(18,2)");

        builder.Property(s => s.DataAbertura)
            .HasColumnType("datetime2(0)")
            .IsRequired();

        builder.Property(s => s.DataFechamento)
            .HasColumnType("datetime2(0)");

        builder.Property(s => s.ObservacoesAbertura)
            .HasMaxLength(1000);

        builder.Property(s => s.ObservacoesFechamento)
            .HasMaxLength(1000);

        builder.Property(s => s.DataCadastro)
            .HasColumnType("datetime2(0)")
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .IsRequired();

        builder.HasIndex(s => new
        {
            s.EmpresaId,
            s.UnidadeId,
            s.ContaFinanceiraId
        })
        .IsUnique()
        .HasFilter("[Status] = 1")
        .HasDatabaseName("UX_SessaoCaixa_Conta_SessaoAberta");

        builder.HasIndex(s => new
        {
            s.EmpresaId,
            s.UnidadeId,
            s.DataAbertura
        })
        .HasDatabaseName("IX_SessaoCaixa_Unidade_DataAbertura");
    }
}
