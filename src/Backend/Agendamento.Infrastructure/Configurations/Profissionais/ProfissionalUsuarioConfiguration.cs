
using Agendamento.Domain.Entities.Profissionais;
using Agendamento.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Agendamento.Infrastructure.Configurations.Profissionais;

public class ProfissionalUsuarioConfiguration
    : IEntityTypeConfiguration<ProfissionalUsuario>
{
    public void Configure(EntityTypeBuilder<ProfissionalUsuario> builder)
    {
        builder.ToTable("ProfissionalUsuario");

        // Chave primária
        builder.HasKey(pu => pu.Id);

        builder.Property(pu => pu.Id)
            .ValueGeneratedOnAdd();

        // Empresa
        builder.Property(pu => pu.EmpresaId)
            .IsRequired();

        // Profissional
        builder.Property(pu => pu.ProfissionalId)
            .IsRequired();

        builder.HasOne(pu => pu.Profissional)
            .WithMany(p => p.Usuarios)
            .HasForeignKey(pu => new
            {
                pu.EmpresaId,
                pu.ProfissionalId
            })
            .HasPrincipalKey(p => new
            {
                p.EmpresaId,
                p.Id
            })
            .OnDelete(DeleteBehavior.Restrict);

        // Usuário do sistema
        builder.Property(pu => pu.UsuarioId)
            .IsRequired();

        builder.HasOne<UsuarioIdentity>()
            .WithMany()
            .HasForeignKey(pu => pu.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);

        // Data de cadastro
        builder.Property(pu => pu.DataCadastro)
            .HasColumnType("datetime2(0)")
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .IsRequired();

        // Garante apenas um usuário por profissional em cada empresa
        builder.HasIndex(pu => new
        {
            pu.EmpresaId,
            pu.ProfissionalId
        })
        .IsUnique()
        .HasDatabaseName(
            "UX_ProfissionalUsuario_Empresa_Profissional");

        // Impede que o mesmo usuário seja vinculado
        // a dois profissionais diferentes na mesma empresa
        builder.HasIndex(pu => new
        {
            pu.EmpresaId,
            pu.UsuarioId
        })
        .IsUnique()
        .HasDatabaseName(
            "UX_ProfissionalUsuario_Empresa_Usuario");

        // Índice para localizar profissionais vinculados a um usuário
        builder.HasIndex(pu => pu.UsuarioId)
            .HasDatabaseName("IX_ProfissionalUsuario_UsuarioId");
    }
}
