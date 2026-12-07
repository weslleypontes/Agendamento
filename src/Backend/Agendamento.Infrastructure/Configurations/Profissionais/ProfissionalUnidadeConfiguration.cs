
using Agendamento.Domain.Entities.Profissionais;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Agendamento.Infrastructure.Configurations.Profissionais;

public class ProfissionalUnidadeConfiguration
    : IEntityTypeConfiguration<ProfissionalUnidade>
{
    public void Configure(EntityTypeBuilder<ProfissionalUnidade> builder)
    {
        builder.ToTable("ProfissionalUnidade");

        // Chave primária
        builder.HasKey(pu => pu.Id);

        builder.Property(pu => pu.Id)
            .ValueGeneratedOnAdd();

        // Chave alternativa para relacionamentos futuros
        builder.HasAlternateKey(pu => new { pu.EmpresaId, pu.Id })
            .HasName("AK_ProfissionalUnidade_EmpresaId_Id");

        // Chave alternativa para identificar o vínculo
        // do profissional com uma unidade específica
        builder.HasAlternateKey(pu => new
        {
            pu.EmpresaId,
            pu.UnidadeId,
            pu.Id
        })
        .HasName("AK_ProfissionalUnidade_Empresa_Unidade_Id");

        // Empresa
        builder.Property(pu => pu.EmpresaId)
            .IsRequired();

        // Profissional
        builder.Property(pu => pu.ProfissionalId)
            .IsRequired();

        builder.HasOne(pu => pu.Profissional)
            .WithMany(p => p.Unidades)
            .HasForeignKey(pu => new { pu.EmpresaId, pu.ProfissionalId })
            .HasPrincipalKey(p => new { p.EmpresaId, p.Id })
            .OnDelete(DeleteBehavior.Restrict);

        // Unidade
        builder.Property(pu => pu.UnidadeId)
            .IsRequired();

        builder.HasOne(pu => pu.Unidade)
            .WithMany(u => u.Profissionais)
            .HasForeignKey(pu => new { pu.EmpresaId, pu.UnidadeId })
            .HasPrincipalKey(u => new { u.EmpresaId, u.Id })
            .OnDelete(DeleteBehavior.Restrict);

        // Controle
        builder.Property(pu => pu.Ativo)
            .HasDefaultValue(true)
            .IsRequired();

        builder.Property(pu => pu.DataCadastro)
            .HasColumnType("datetime2(0)")
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .IsRequired();

        builder.Property(pu => pu.DataAtualizacao)
            .HasColumnType("datetime2(0)");

        // Impede duplicidade do vínculo
        builder.HasIndex(pu => new
        {
            pu.EmpresaId,
            pu.ProfissionalId,
            pu.UnidadeId
        })
            .IsUnique()
            .HasDatabaseName(
                "UX_ProfissionalUnidade_Empresa_Profissional_Unidade");

        // Índices auxiliares
        builder.HasIndex(pu => new
        {
            pu.EmpresaId,
            pu.UnidadeId,
            pu.Ativo
        })
            .HasDatabaseName(
                "IX_ProfissionalUnidade_Empresa_Unidade_Ativo");
    }
}
