
using Agendamento.Domain.Entities.Financeiro;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Agendamento.Infrastructure.Configurations.Financeiro;

public class ContaFinanceiraConfiguration
    : IEntityTypeConfiguration<ContaFinanceira>
{
    public void Configure(EntityTypeBuilder<ContaFinanceira> builder)
    {
        builder.ToTable("ContaFinanceira", table =>
        {
            table.HasCheckConstraint(
                "CK_ContaFinanceira_Nome",
                "LEN(LTRIM(RTRIM([Nome]))) > 0");
        });

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .ValueGeneratedOnAdd();

        builder.HasAlternateKey(c => new { c.EmpresaId, c.Id })
            .HasName("AK_ContaFinanceira_EmpresaId_Id");

        builder.Property(c => c.EmpresaId)
            .IsRequired();

        builder.Property(c => c.UnidadeId)
            .IsRequired();

        builder.HasOne(c => c.Unidade)
            .WithMany()
            .HasForeignKey(c => new { c.EmpresaId, c.UnidadeId })
            .HasPrincipalKey(u => new { u.EmpresaId, u.Id })
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(c => c.Nome)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(c => c.Descricao)
            .HasMaxLength(500);

        builder.Property(c => c.Ativo)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(c => c.DataCadastro)
            .HasColumnType("datetime2(0)")
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .IsRequired();

        builder.Property(c => c.DataAtualizacao)
            .HasColumnType("datetime2(0)");

        builder.HasIndex(c => new { c.EmpresaId, c.UnidadeId, c.Nome })
            .IsUnique()
            .HasDatabaseName("UX_ContaFinanceira_Empresa_Unidade_Nome");

        builder.HasIndex(c => new { c.EmpresaId, c.UnidadeId, c.Ativo })
            .HasDatabaseName("IX_ContaFinanceira_Empresa_Unidade_Ativo");

        builder.HasAlternateKey(c => new
        {
            c.EmpresaId,
            c.UnidadeId,
            c.Id
        })
           .HasName("AK_ContaFinanceira_Empresa_Unidade_Id");
    }
}
