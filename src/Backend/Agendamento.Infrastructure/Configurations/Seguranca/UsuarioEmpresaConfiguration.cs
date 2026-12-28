
using Agendamento.Domain.Entities.Empresas;
using Agendamento.Domain.Entities.Seguranca;
using Agendamento.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Agendamento.Infrastructure.Configurations.Seguranca;

public class UsuarioEmpresaConfiguration
    : IEntityTypeConfiguration<UsuarioEmpresa>
{
    public void Configure(EntityTypeBuilder<UsuarioEmpresa> builder)
    {
        builder.ToTable("UsuarioEmpresa");

        // Chave primária
        builder.HasKey(ue => ue.Id);

        builder.Property(ue => ue.Id)
            .ValueGeneratedOnAdd();

        // Chave alternativa para relacionamentos compostos
        builder.HasAlternateKey(ue => new
        {
            ue.EmpresaId,
            ue.Id
        })
        .HasName("AK_UsuarioEmpresa_EmpresaId_Id");

        // Identificadores
        builder.Property(ue => ue.UsuarioId)
            .IsRequired();

        builder.Property(ue => ue.EmpresaId)
            .IsRequired();

        // Relacionamento com usuário
        builder.HasOne<UsuarioIdentity>()
            .WithMany()
            .HasForeignKey(ue => ue.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);

        // Relacionamento com empresa
        builder.HasOne(ue => ue.Empresa)
            .WithMany()
            .HasForeignKey(ue => ue.EmpresaId)
            .OnDelete(DeleteBehavior.Restrict);

        // Controle de acesso
        builder.Property(ue => ue.Ativo)
            .HasDefaultValue(true)
            .IsRequired();

        builder.Property(ue => ue.AcessoTodasUnidades)
            .HasDefaultValue(false)
            .IsRequired();

        // Data do vínculo
        builder.Property(ue => ue.DataVinculo)
            .HasColumnType("datetime2(0)")
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .IsRequired();

        // Índices
        builder.HasIndex(ue => new
        {
            ue.UsuarioId,
            ue.EmpresaId
        })
        .IsUnique()
        .HasDatabaseName("UX_UsuarioEmpresa_Usuario_Empresa");

        builder.HasIndex(ue => new
        {
            ue.EmpresaId,
            ue.Ativo
        })
        .HasDatabaseName("IX_UsuarioEmpresa_Empresa_Ativo");
    }
}
