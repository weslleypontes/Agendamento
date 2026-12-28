
using Agendamento.Domain.Entities.Seguranca;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Agendamento.Infrastructure.Configurations.Seguranca;

public class PermissaoConfiguration
    : IEntityTypeConfiguration<Permissao>
{
    public void Configure(EntityTypeBuilder<Permissao> builder)
    {
        builder.ToTable("Permissao");

        // Chave primária
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
            .ValueGeneratedOnAdd();

        // Dados da permissão
        builder.Property(p => p.Codigo)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(p => p.Nome)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(p => p.Modulo)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(p => p.Descricao)
            .HasMaxLength(500);

        // Controle
        builder.Property(p => p.Ativo)
            .HasDefaultValue(true)
            .IsRequired();

        // Data de cadastro
        builder.Property(p => p.DataCadastro)
            .HasColumnType("datetime2(0)")
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .IsRequired();

        // Índices
        builder.HasIndex(p => p.Codigo)
            .IsUnique()
            .HasDatabaseName("UX_Permissao_Codigo");

        builder.HasIndex(p => new
        {
            p.Modulo,
            p.Ativo
        })
        .HasDatabaseName("IX_Permissao_Modulo_Ativo");
    }
}
