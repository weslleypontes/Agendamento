
using Agendamento.Domain.Entities.Profissionais;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Agendamento.Infrastructure.Configurations.Profissionais;

public class ProfissionalServicoConfiguration
    : IEntityTypeConfiguration<ProfissionalServico>
{
    public void Configure(EntityTypeBuilder<ProfissionalServico> builder)
    {
        builder.ToTable("ProfissionalServico", table =>
        {
            table.HasCheckConstraint(
                "CK_ProfissionalServico_PrecoPersonalizado",
                "[PrecoPersonalizado] IS NULL OR [PrecoPersonalizado] >= 0");

            table.HasCheckConstraint(
                "CK_ProfissionalServico_DuracaoPersonalizada",
                "[DuracaoPersonalizadaMinutos] IS NULL OR [DuracaoPersonalizadaMinutos] > 0");
        });

        // Chave primária
        builder.HasKey(ps => ps.Id);

        builder.Property(ps => ps.Id)
            .ValueGeneratedOnAdd();

        // Empresa
        builder.Property(ps => ps.EmpresaId)
            .IsRequired();

        // Profissional
        builder.Property(ps => ps.ProfissionalId)
            .IsRequired();

        builder.HasOne(ps => ps.Profissional)
            .WithMany(p => p.Servicos)
            .HasForeignKey(ps => new
            {
                ps.EmpresaId,
                ps.ProfissionalId
            })
            .HasPrincipalKey(p => new
            {
                p.EmpresaId,
                p.Id
            })
            .OnDelete(DeleteBehavior.Restrict);

        // Serviço
        builder.Property(ps => ps.ServicoId)
            .IsRequired();

        builder.HasOne(ps => ps.Servico)
            .WithMany(s => s.Profissionais)
            .HasForeignKey(ps => new
            {
                ps.EmpresaId,
                ps.ServicoId
            })
            .HasPrincipalKey(s => new
            {
                s.EmpresaId,
                s.Id
            })
            .OnDelete(DeleteBehavior.Restrict);

        // Preço personalizado
        builder.Property(ps => ps.PrecoPersonalizado)
            .HasColumnType("decimal(18,2)");

        // Duração personalizada
        builder.Property(ps => ps.DuracaoPersonalizadaMinutos);

        // Controle
        builder.Property(ps => ps.Ativo)
            .HasDefaultValue(true)
            .IsRequired();

        builder.Property(ps => ps.DataCadastro)
            .HasColumnType("datetime2(0)")
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .IsRequired();

        builder.Property(ps => ps.DataAtualizacao)
            .HasColumnType("datetime2(0)");

        // Impede duplicidade do mesmo vínculo
        builder.HasIndex(ps => new
        {
            ps.EmpresaId,
            ps.ProfissionalId,
            ps.ServicoId
        })
            .IsUnique()
            .HasDatabaseName(
                "UX_ProfissionalServico_Empresa_Profissional_Servico");

        // Índice auxiliar para consultas por serviço
        builder.HasIndex(ps => new
        {
            ps.EmpresaId,
            ps.ServicoId,
            ps.Ativo
        })
            .HasDatabaseName(
                "IX_ProfissionalServico_Empresa_Servico_Ativo");
    }
}
