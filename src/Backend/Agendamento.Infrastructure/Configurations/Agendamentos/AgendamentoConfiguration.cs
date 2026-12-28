using Agendamento.Domain.Entities.Clientes;
using Agendamento.Domain.Entities.Empresas;
using Agendamento.Domain.Entities.Profissionais;
using Agendamento.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Agendamento.Infrastructure.Configurations.Agendamentos;

public class AgendamentoConfiguration
    : IEntityTypeConfiguration<Agendamento.Domain.Entities.Agendamentos.Agendamento>
{
    public void Configure(EntityTypeBuilder<Agendamento.Domain.Entities.Agendamentos.Agendamento> builder)
    {
        builder.ToTable("Agendamento", table =>
        {
            table.HasCheckConstraint(
                "CK_Agendamento_Periodo",
                "[DataHoraFimUtc] > [DataHoraInicioUtc]");

            table.HasCheckConstraint(
                "CK_Agendamento_Status",
                "[Status] BETWEEN 1 AND 6");
        });

        // Chave primária
        builder.HasKey(a => a.Id);

        builder.Property(a => a.Id)
            .ValueGeneratedOnAdd();

        // Chave alternativa para relacionamentos futuros
        builder.HasAlternateKey(a => new
        {
            a.EmpresaId,
            a.Id
        })
        .HasName("AK_Agendamento_EmpresaId_Id");

        builder.HasAlternateKey(a => new
        {
            a.EmpresaId,
            a.UnidadeId,
            a.Id
        })
        .HasName("AK_Agendamento_Empresa_Unidade_Id");

        // Empresa
        builder.Property(a => a.EmpresaId)
            .IsRequired();

        builder.HasOne<Empresa>()
            .WithMany()
            .HasForeignKey(a => a.EmpresaId)
            .OnDelete(DeleteBehavior.Restrict);

        // Unidade
        builder.Property(a => a.UnidadeId)
            .IsRequired();

        builder.HasOne(a => a.Unidade)
            .WithMany()
            .HasForeignKey(a => new
            {
                a.EmpresaId,
                a.UnidadeId
            })
            .HasPrincipalKey(u => new
            {
                u.EmpresaId,
                u.Id
            })
            .OnDelete(DeleteBehavior.Restrict);

        // Cliente
        builder.Property(a => a.ClienteId)
            .IsRequired();

        builder.HasOne(a => a.Cliente)
            .WithMany()
            .HasForeignKey(a => new
            {
                a.EmpresaId,
                a.ClienteId
            })
            .HasPrincipalKey(c => new
            {
                c.EmpresaId,
                c.Id
            })
            .OnDelete(DeleteBehavior.Restrict);

        // Profissional vinculado à unidade
        builder.Property(a => a.ProfissionalUnidadeId)
            .IsRequired();

        builder.HasOne(a => a.ProfissionalUnidade)
            .WithMany()
            .HasForeignKey(a => new
            {
                a.EmpresaId,
                a.UnidadeId,
                a.ProfissionalUnidadeId
            })
            .HasPrincipalKey(pu => new
            {
                pu.EmpresaId,
                pu.UnidadeId,
                pu.Id
            })
            .OnDelete(DeleteBehavior.Restrict);

        // Horários
        builder.Property(a => a.DataHoraInicioUtc)
            .HasColumnType("datetime2(0)")
            .IsRequired();

        builder.Property(a => a.DataHoraFimUtc)
            .HasColumnType("datetime2(0)")
            .IsRequired();

        // Fuso horário da unidade
        builder.Property(a => a.FusoHorario)
            .HasMaxLength(100)
            .IsRequired();

        // Status
        // Status
        builder.Property(a => a.Status)
            .HasConversion<byte>()
            .HasColumnType("tinyint")
            .HasDefaultValue(
                Agendamento.Domain.Enums.StatusAgendamento.Pendente)
            .HasSentinel((StatusAgendamento)0)
            .IsRequired();

        // Observações
        builder.Property(a => a.Observacoes)
            .HasMaxLength(1000);

        // Data de cadastro
        builder.Property(a => a.DataCadastro)
            .HasColumnType("datetime2(0)")
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .IsRequired();

        builder.Property(a => a.DataAtualizacao)
            .HasColumnType("datetime2(0)");

        // Índice para consultas da agenda do profissional
        builder.HasIndex(a => new
        {
            a.EmpresaId,
            a.ProfissionalUnidadeId,
            a.DataHoraInicioUtc
        })
        .HasDatabaseName(
            "IX_Agendamento_Empresa_ProfissionalUnidade_Inicio");

        // Índice para consultas da agenda do cliente
        builder.HasIndex(a => new
        {
            a.EmpresaId,
            a.ClienteId,
            a.DataHoraInicioUtc
        })
        .HasDatabaseName(
            "IX_Agendamento_Empresa_Cliente_Inicio");

        // Índice para consultas por unidade e período
        builder.HasIndex(a => new
        {
            a.EmpresaId,
            a.UnidadeId,
            a.DataHoraInicioUtc
        })
        .HasDatabaseName(
            "IX_Agendamento_Empresa_Unidade_Inicio");
    }
}
