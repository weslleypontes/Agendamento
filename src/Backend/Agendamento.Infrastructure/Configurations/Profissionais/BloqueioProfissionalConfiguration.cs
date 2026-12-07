
using Agendamento.Domain.Entities.Profissionais;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Agendamento.Infrastructure.Configurations.Profissionais;

public class BloqueioProfissionalConfiguration
    : IEntityTypeConfiguration<BloqueioProfissional>
{
    public void Configure(EntityTypeBuilder<BloqueioProfissional> builder)
    {
        builder.ToTable("BloqueioProfissional", table =>
        {
            table.HasCheckConstraint(
                "CK_BloqueioProfissional_Periodo",
                "[DataHoraFim] > [DataHoraInicio]");
        });

        // Chave primária
        builder.HasKey(b => b.Id);

        builder.Property(b => b.Id)
            .ValueGeneratedOnAdd();

        // Empresa
        builder.Property(b => b.EmpresaId)
            .IsRequired();

        // Vínculo entre profissional e unidade
        builder.Property(b => b.ProfissionalUnidadeId)
            .IsRequired();

        builder.HasOne(b => b.ProfissionalUnidade)
            .WithMany(pu => pu.Bloqueios)
            .HasForeignKey(b => new
            {
                b.EmpresaId,
                b.ProfissionalUnidadeId
            })
            .HasPrincipalKey(pu => new
            {
                pu.EmpresaId,
                pu.Id
            })
            .OnDelete(DeleteBehavior.Restrict);

        // Período do bloqueio
        builder.Property(b => b.DataHoraInicio)
            .HasColumnType("datetime2(0)")
            .IsRequired();

        builder.Property(b => b.DataHoraFim)
            .HasColumnType("datetime2(0)")
            .IsRequired();

        // Motivo
        builder.Property(b => b.Motivo)
            .HasMaxLength(300);

        // Controle
        builder.Property(b => b.Ativo)
            .HasDefaultValue(true)
            .IsRequired();

        builder.Property(b => b.DataCadastro)
            .HasColumnType("datetime2(0)")
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .IsRequired();

        // Índice para consultas de bloqueios por período
        builder.HasIndex(b => new
        {
            b.EmpresaId,
            b.ProfissionalUnidadeId,
            b.DataHoraInicio,
            b.Ativo
        })
            .HasDatabaseName(
                "IX_BloqueioProfissional_Empresa_Vinculo_Inicio_Ativo");
    }
}
