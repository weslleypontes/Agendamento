
using Agendamento.Domain.Entities.Seguranca;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Agendamento.Infrastructure.Configurations.Seguranca;

public class UsuarioPerfilConfiguration
    : IEntityTypeConfiguration<UsuarioPerfil>
{
    public void Configure(EntityTypeBuilder<UsuarioPerfil> builder)
    {
        builder.ToTable("UsuarioPerfil");

        // Chave primária
        builder.HasKey(up => up.Id);

        builder.Property(up => up.Id)
            .ValueGeneratedOnAdd();

        // Identificadores
        builder.Property(up => up.EmpresaId)
            .IsRequired();

        builder.Property(up => up.UsuarioEmpresaId)
            .IsRequired();

        builder.Property(up => up.PerfilId)
            .IsRequired();

        // Relacionamento com UsuarioEmpresa
        builder.HasOne(up => up.UsuarioEmpresa)
            .WithMany()
            .HasForeignKey(up => new
            {
                up.EmpresaId,
                up.UsuarioEmpresaId
            })
            .HasPrincipalKey(ue => new
            {
                ue.EmpresaId,
                ue.Id
            })
            .OnDelete(DeleteBehavior.Restrict);

        // Relacionamento com Perfil
        builder.HasOne(up => up.Perfil)
            .WithMany()
            .HasForeignKey(up => new
            {
                up.EmpresaId,
                up.PerfilId
            })
            .HasPrincipalKey(p => new
            {
                p.EmpresaId,
                p.Id
            })
            .OnDelete(DeleteBehavior.Restrict);

        // Controle
        builder.Property(up => up.Ativo)
            .HasDefaultValue(true)
            .IsRequired();

        // Data do vínculo
        builder.Property(up => up.DataVinculo)
            .HasColumnType("datetime2(0)")
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .IsRequired();

        // Índices
        builder.HasIndex(up => new
        {
            up.EmpresaId,
            up.UsuarioEmpresaId,
            up.PerfilId
        })
        .IsUnique()
        .HasDatabaseName("UX_UsuarioPerfil_Empresa_Usuario_Perfil");

        builder.HasIndex(up => new
        {
            up.EmpresaId,
            up.PerfilId,
            up.Ativo
        })
        .HasDatabaseName("IX_UsuarioPerfil_Empresa_Perfil_Ativo");
    }
}
