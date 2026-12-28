
using Agendamento.Domain.Entities.Seguranca;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Agendamento.Infrastructure.Configurations.Seguranca;

public class UsuarioUnidadeConfiguration
    : IEntityTypeConfiguration<UsuarioUnidade>
{
    public void Configure(EntityTypeBuilder<UsuarioUnidade> builder)
    {
        builder.ToTable("UsuarioUnidade");

        // Chave primária
        builder.HasKey(uu => uu.Id);

        builder.Property(uu => uu.Id)
            .ValueGeneratedOnAdd();

        // Identificadores
        builder.Property(uu => uu.EmpresaId)
            .IsRequired();

        builder.Property(uu => uu.UsuarioEmpresaId)
            .IsRequired();

        builder.Property(uu => uu.UnidadeId)
            .IsRequired();

        // Relacionamento com UsuarioEmpresa
        builder.HasOne(uu => uu.UsuarioEmpresa)
            .WithMany()
            .HasForeignKey(uu => new
            {
                uu.EmpresaId,
                uu.UsuarioEmpresaId
            })
            .HasPrincipalKey(ue => new
            {
                ue.EmpresaId,
                ue.Id
            })
            .OnDelete(DeleteBehavior.Restrict);

        // Relacionamento com Unidade
        builder.HasOne(uu => uu.Unidade)
            .WithMany()
            .HasForeignKey(uu => new
            {
                uu.EmpresaId,
                uu.UnidadeId
            })
            .HasPrincipalKey(u => new
            {
                u.EmpresaId,
                u.Id
            })
            .OnDelete(DeleteBehavior.Restrict);

        // Controle
        builder.Property(uu => uu.Ativo)
            .HasDefaultValue(true)
            .IsRequired();

        // Índices
        builder.HasIndex(uu => new
        {
            uu.EmpresaId,
            uu.UsuarioEmpresaId,
            uu.UnidadeId
        })
        .IsUnique()
        .HasDatabaseName("UX_UsuarioUnidade_Empresa_UsuarioEmpresa_Unidade");

        builder.HasIndex(uu => new
        {
            uu.EmpresaId,
            uu.UnidadeId,
            uu.Ativo
        })
        .HasDatabaseName("IX_UsuarioUnidade_Empresa_Unidade_Ativo");
    }
}
