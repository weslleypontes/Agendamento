
using Agendamento.Domain.Entities.Profissionais;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Agendamento.Infrastructure.Configurations.Profissionais;

public class DisponibilidadeProfissionalConfiguration
    : IEntityTypeConfiguration<DisponibilidadeProfissional>
{
    public void Configure(
        EntityTypeBuilder<DisponibilidadeProfissional> builder)
    {
        builder.ToTable("DisponibilidadeProfissional", table =>
        {
            table.HasCheckConstraint(
                "CK_DisponibilidadeProfissional_DiaSemana",
                "[DiaSemana] BETWEEN 0 AND 6");

            table.HasCheckConstraint(
                "CK_DisponibilidadeProfissional_Horario",
                "[HoraFim] > [HoraInicio]");
        });

        // Chave primária
        builder.HasKey(d => d.Id);

        builder.Property(d => d.Id)
            .ValueGeneratedOnAdd();

        // Empresa
        builder.Property(d => d.EmpresaId)
            .IsRequired();

        // Vínculo entre profissional e unidade
        builder.Property(d => d.ProfissionalUnidadeId)
            .IsRequired();

        builder.HasOne(d => d.ProfissionalUnidade)
            .WithMany(pu => pu.Disponibilidades)
            .HasForeignKey(d => new
            {
                d.EmpresaId,
                d.ProfissionalUnidadeId
            })
            .HasPrincipalKey(pu => new
            {
                pu.EmpresaId,
                pu.Id
            })
            .OnDelete(DeleteBehavior.Restrict);

        // Dia da semana
        builder.Property(d => d.DiaSemana)
            .HasColumnType("tinyint")
            .IsRequired();

        // Horários
        builder.Property(d => d.HoraInicio)
            .HasColumnType("time(0)")
            .IsRequired();

        builder.Property(d => d.HoraFim)
            .HasColumnType("time(0)")
            .IsRequired();

        // Controle
        builder.Property(d => d.Ativo)
            .HasDefaultValue(true)
            .IsRequired();

        // Índice para consultas de disponibilidade
        builder.HasIndex(d => new
        {
            d.EmpresaId,
            d.ProfissionalUnidadeId,
            d.DiaSemana,
            d.Ativo
        })
            .HasDatabaseName(
                "IX_DisponibilidadeProfissional_Empresa_Vinculo_Dia_Ativo");
    }
}
