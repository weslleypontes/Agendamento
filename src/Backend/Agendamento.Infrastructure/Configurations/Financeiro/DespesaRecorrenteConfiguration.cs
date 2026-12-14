
using Agendamento.Domain.Entities.Financeiro;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Agendamento.Infrastructure.Configurations.Financeiro;

public class DespesaRecorrenteConfiguration
    : IEntityTypeConfiguration<DespesaRecorrente>
{
    public void Configure(EntityTypeBuilder<DespesaRecorrente> builder)
    {
        builder.ToTable("DespesaRecorrente", table =>
        {
            table.HasCheckConstraint(
                "CK_DespesaRecorrente_Valor",
                "[Valor] > 0");

            table.HasCheckConstraint(
                "CK_DespesaRecorrente_Periodicidade",
                "[Periodicidade] BETWEEN 1 AND 7");

            table.HasCheckConstraint(
                "CK_DespesaRecorrente_Datas",
                "[DataFim] IS NULL OR [DataFim] >= [DataInicio]");

            table.HasCheckConstraint(
                "CK_DespesaRecorrente_Descricao",
                "LEN(LTRIM(RTRIM([Descricao]))) > 0");
        });

        builder.HasKey(d => d.Id);

        builder.Property(d => d.Id)
            .ValueGeneratedOnAdd();

        builder.HasAlternateKey(d => new { d.EmpresaId, d.Id })
            .HasName("AK_DespesaRecorrente_EmpresaId_Id");

        builder.HasAlternateKey(d => new
        {
            d.EmpresaId,
            d.UnidadeId,
            d.Id
        })
            .HasName("AK_DespesaRecorrente_Empresa_Unidade_Id");

        builder.Property(d => d.EmpresaId)
            .IsRequired();

        builder.Property(d => d.UnidadeId)
            .IsRequired();

        builder.HasOne(d => d.Unidade)
            .WithMany()
            .HasForeignKey(d => new { d.EmpresaId, d.UnidadeId })
            .HasPrincipalKey(u => new { u.EmpresaId, u.Id })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(d => d.CategoriaFinanceira)
            .WithMany()
            .HasForeignKey(d => new
            {
                d.EmpresaId,
                d.CategoriaFinanceiraId
            })
            .HasPrincipalKey(c => new { c.EmpresaId, c.Id })
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(d => d.Descricao)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(d => d.Valor)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(d => d.Periodicidade)
            .HasConversion<byte>()
            .IsRequired();

        builder.Property(d => d.DataInicio)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(d => d.DataFim)
            .HasColumnType("date");

        builder.Property(d => d.ProximaDataGeracao)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(d => d.Ativo)
            .HasDefaultValue(true)
            .IsRequired();

        builder.Property(d => d.Observacoes)
            .HasMaxLength(1000);

        builder.Property(d => d.DataCadastro)
            .HasColumnType("datetime2(0)")
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .IsRequired();

        builder.Property(d => d.DataAtualizacao)
            .HasColumnType("datetime2(0)");

        builder.HasIndex(d => new
        {
            d.EmpresaId,
            d.UnidadeId,
            d.Ativo,
            d.ProximaDataGeracao
        })
        .HasDatabaseName("IX_DespesaRecorrente_Unidade_ProximaGeracao");

        builder.HasIndex(d => new
        {
            d.EmpresaId,
            d.CategoriaFinanceiraId
        })
        .HasDatabaseName("IX_DespesaRecorrente_Categoria");
    }
}
