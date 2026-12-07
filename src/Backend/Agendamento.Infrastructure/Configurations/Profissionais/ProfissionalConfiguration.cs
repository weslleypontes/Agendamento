
using Agendamento.Domain.Entities.Profissionais;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Agendamento.Infrastructure.Configurations.Profissionais;

public class ProfissionalConfiguration
    : IEntityTypeConfiguration<Profissional>
{
    public void Configure(EntityTypeBuilder<Profissional> builder)
    {
        builder.ToTable("Profissional");

        // Chave primária
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
            .ValueGeneratedOnAdd();

        // Chave alternativa para relacionamentos compostos
        builder.HasAlternateKey(p => new { p.EmpresaId, p.Id })
            .HasName("AK_Profissional_EmpresaId_Id");

        // Empresa
        builder.Property(p => p.EmpresaId)
            .IsRequired();

        builder.HasOne(p => p.Empresa)
            .WithMany(e => e.Profissionais)
            .HasForeignKey(p => p.EmpresaId)
            .OnDelete(DeleteBehavior.Restrict);

        // Dados cadastrais
        builder.Property(p => p.Nome)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(p => p.Telefone)
            .HasColumnType("varchar(20)");

        builder.Property(p => p.Email)
            .HasMaxLength(150);

        // Controle
        builder.Property(p => p.Ativo)
            .HasDefaultValue(true)
            .IsRequired();

        builder.Property(p => p.DataCadastro)
            .HasColumnType("datetime2(0)")
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .IsRequired();

        builder.Property(p => p.DataAtualizacao)
            .HasColumnType("datetime2(0)");

        // Índices
        builder.HasIndex(p => p.EmpresaId)
            .HasDatabaseName("IX_Profissional_EmpresaId");

        builder.HasIndex(p => new { p.EmpresaId, p.Nome })
            .HasDatabaseName("IX_Profissional_Empresa_Nome");
    }
}
