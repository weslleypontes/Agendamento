
using Agendamento.Domain.Entities.Financeiro;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Agendamento.Infrastructure.Configurations.Financeiro;

public class CategoriaFinanceiraConfiguration
    : IEntityTypeConfiguration<CategoriaFinanceira>
{
    public void Configure(EntityTypeBuilder<CategoriaFinanceira> builder)
    {
        builder.ToTable("CategoriaFinanceira", table =>
        {
            table.HasCheckConstraint(
                "CK_CategoriaFinanceira_Nome",
                "LEN(LTRIM(RTRIM([Nome]))) > 0");

            table.HasCheckConstraint(
                "CK_CategoriaFinanceira_Tipo",
                "[Tipo] IN (1, 2)");
        });

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .ValueGeneratedOnAdd();

        builder.HasAlternateKey(c => new { c.EmpresaId, c.Id })
            .HasName("AK_CategoriaFinanceira_EmpresaId_Id");

        builder.Property(c => c.EmpresaId)
            .IsRequired();

        builder.HasOne(c => c.Empresa)
            .WithMany()
            .HasForeignKey(c => c.EmpresaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(c => c.Nome)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(c => c.Tipo)
            .HasConversion<byte>()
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

        builder.HasIndex(c => new { c.EmpresaId, c.Tipo, c.Nome })
            .IsUnique()
            .HasDatabaseName("UX_CategoriaFinanceira_Empresa_Tipo_Nome");

        builder.HasIndex(c => new { c.EmpresaId, c.Ativo })
            .HasDatabaseName("IX_CategoriaFinanceira_Empresa_Ativo");
    }
}
