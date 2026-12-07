
using Agendamento.Domain.Entities.Profissionais;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Agendamento.Infrastructure.Configurations.Profissionais;

public class ServicoConfiguration : IEntityTypeConfiguration<Servico>
{
    public void Configure(EntityTypeBuilder<Servico> builder)
    {
        builder.ToTable("Servico", table =>
        {
            table.HasCheckConstraint(
                "CK_Servico_PrecoPadrao",
                "[PrecoPadrao] >= 0");

            table.HasCheckConstraint(
                "CK_Servico_DuracaoPadraoMinutos",
                "[DuracaoPadraoMinutos] > 0");
        });

        // Chave primária
        builder.HasKey(s => s.Id);

        builder.Property(s => s.Id)
            .ValueGeneratedOnAdd();

        // Chave alternativa para relacionamentos compostos
        builder.HasAlternateKey(s => new { s.EmpresaId, s.Id })
            .HasName("AK_Servico_EmpresaId_Id");

        // Empresa
        builder.Property(s => s.EmpresaId)
            .IsRequired();

        builder.HasOne(s => s.Empresa)
            .WithMany(e => e.Servicos)
            .HasForeignKey(s => s.EmpresaId)
            .OnDelete(DeleteBehavior.Restrict);

        // Dados do serviço
        builder.Property(s => s.Nome)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(s => s.Descricao)
            .HasMaxLength(1000);

        builder.Property(s => s.PrecoPadrao)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(s => s.DuracaoPadraoMinutos)
            .IsRequired();

        // Controle
        builder.Property(s => s.Ativo)
            .HasDefaultValue(true)
            .IsRequired();

        builder.Property(s => s.DataCadastro)
            .HasColumnType("datetime2(0)")
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .IsRequired();

        builder.Property(s => s.DataAtualizacao)
            .HasColumnType("datetime2(0)");

        // Índices
        builder.HasIndex(s => s.EmpresaId)
            .HasDatabaseName("IX_Servico_EmpresaId");

        builder.HasIndex(s => new
        {
            s.EmpresaId,
            s.Nome
        })
            .HasDatabaseName("IX_Servico_Empresa_Nome");
    }
}
