
using Agendamento.Domain.Entities.Seguranca;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Agendamento.Infrastructure.Configurations.Seguranca;

public class PerfilPermissaoConfiguration
    : IEntityTypeConfiguration<PerfilPermissao>
{
    public void Configure(EntityTypeBuilder<PerfilPermissao> builder)
    {
        builder.ToTable("PerfilPermissao");

        // Chave primária
        builder.HasKey(pp => pp.Id);

        builder.Property(pp => pp.Id)
            .ValueGeneratedOnAdd();

        // Identificadores
        builder.Property(pp => pp.EmpresaId)
            .IsRequired();

        builder.Property(pp => pp.PerfilId)
            .IsRequired();

        builder.Property(pp => pp.PermissaoId)
            .IsRequired();

        // Relacionamento com Perfil
        builder.HasOne(pp => pp.Perfil)
            .WithMany()
            .HasForeignKey(pp => new
            {
                pp.EmpresaId,
                pp.PerfilId
            })
            .HasPrincipalKey(p => new
            {
                p.EmpresaId,
                p.Id
            })
            .OnDelete(DeleteBehavior.Restrict);

        // Relacionamento com Permissao
        builder.HasOne(pp => pp.Permissao)
            .WithMany()
            .HasForeignKey(pp => pp.PermissaoId)
            .OnDelete(DeleteBehavior.Restrict);

        // Controle
        builder.Property(pp => pp.Ativo)
            .HasDefaultValue(true)
            .IsRequired();

        // Data do vínculo
        builder.Property(pp => pp.DataVinculo)
            .HasColumnType("datetime2(0)")
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .IsRequired();

        // Índices
        builder.HasIndex(pp => new
        {
            pp.EmpresaId,
            pp.PerfilId,
            pp.PermissaoId
        })
        .IsUnique()
        .HasDatabaseName("UX_PerfilPermissao_Empresa_Perfil_Permissao");

        builder.HasIndex(pp => new
        {
            pp.PermissaoId,
            pp.Ativo
        })
        .HasDatabaseName("IX_PerfilPermissao_Permissao_Ativo");
    }
}
