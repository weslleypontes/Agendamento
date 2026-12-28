
using Agendamento.Domain.Entities.Seguranca;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Agendamento.Infrastructure.Configurations.Seguranca;

public class PerfilConfiguration
    : IEntityTypeConfiguration<Perfil>
{
    public void Configure(EntityTypeBuilder<Perfil> builder)
    {
        builder.ToTable("Perfil");

        // Chave primária
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
            .ValueGeneratedOnAdd();

        // Chave alternativa para relacionamentos compostos
        builder.HasAlternateKey(p => new
        {
            p.EmpresaId,
            p.Id
        })
        .HasName("AK_Perfil_EmpresaId_Id");

        // Empresa
        builder.Property(p => p.EmpresaId)
            .IsRequired();

        builder.HasOne(p => p.Empresa)
            .WithMany()
            .HasForeignKey(p => p.EmpresaId)
            .OnDelete(DeleteBehavior.Restrict);

        // Dados do perfil
        builder.Property(p => p.Nome)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(p => p.Codigo)
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(p => p.Descricao)
            .HasMaxLength(500);

        builder.Property(p => p.Ativo)
            .HasDefaultValue(true)
            .IsRequired();

        builder.Property(p => p.PerfilPadrao)
            .HasDefaultValue(false)
            .IsRequired();

        // Datas
        builder.Property(p => p.DataCadastro)
            .HasColumnType("datetime2(0)")
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .IsRequired();

        builder.Property(p => p.DataAtualizacao)
            .HasColumnType("datetime2(0)");

        // Índices
        builder.HasIndex(p => new
        {
            p.EmpresaId,
            p.Nome
        })
        .IsUnique()
        .HasDatabaseName("UX_Perfil_Empresa_Nome");

        builder.HasIndex(p => new
        {
            p.EmpresaId,
            p.Ativo
        })
        .HasDatabaseName("IX_Perfil_Empresa_Ativo");

        builder.HasIndex(p => p.EmpresaId)
            .IsUnique()
            .HasFilter("[PerfilPadrao] = 1")
            .HasDatabaseName("UX_Perfil_Empresa_PerfilPadrao");

        builder.HasIndex(p => new
        {
            p.EmpresaId,
            p.Codigo
        })
        .IsUnique()
        .HasDatabaseName("UX_Perfil_Empresa_Codigo");
    }
}
