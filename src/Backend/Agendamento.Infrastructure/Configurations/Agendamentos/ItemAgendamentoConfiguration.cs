
using Agendamento.Domain.Entities.Agendamentos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Agendamento.Infrastructure.Configurations.Agendamentos;

public class ItemAgendamentoConfiguration
    : IEntityTypeConfiguration<ItemAgendamento>
{
    public void Configure(EntityTypeBuilder<ItemAgendamento> builder)
    {
        builder.ToTable("ItemAgendamento", table =>
        {
            table.HasCheckConstraint(
                "CK_ItemAgendamento_PrecoAplicado",
                "[PrecoAplicado] >= 0");

            table.HasCheckConstraint(
                "CK_ItemAgendamento_DuracaoAplicada",
                "[DuracaoAplicadaMinutos] > 0");
        });

        // Chave primária
        builder.HasKey(i => i.Id);

        builder.Property(i => i.Id)
            .ValueGeneratedOnAdd();

        // Chave alternativa para relacionamentos futuros
        builder.HasAlternateKey(i => new
        {
            i.EmpresaId,
            i.Id
        })
        .HasName("AK_ItemAgendamento_EmpresaId_Id");

        // Empresa
        builder.Property(i => i.EmpresaId)
            .IsRequired();

        // Agendamento
        builder.Property(i => i.AgendamentoId)
            .IsRequired();

        builder.HasOne(i => i.Agendamento)
            .WithMany(a => a.Itens)
            .HasForeignKey(i => new
            {
                i.EmpresaId,
                i.AgendamentoId
            })
            .HasPrincipalKey(a => new
            {
                a.EmpresaId,
                a.Id
            })
            .OnDelete(DeleteBehavior.Restrict);

        // Serviço original
        builder.Property(i => i.ServicoId)
            .IsRequired();

        builder.HasOne<Agendamento.Domain.Entities.Profissionais.Servico>()
            .WithMany(s => s.ItensAgendamento)
            .HasForeignKey(i => new
            {
                i.EmpresaId,
                i.ServicoId
            })
            .HasPrincipalKey(s => new
            {
                s.EmpresaId,
                s.Id
            })
            .OnDelete(DeleteBehavior.Restrict);

        // Cópia histórica do nome
        builder.Property(i => i.NomeServico)
            .HasMaxLength(200)
            .IsRequired();

        // Cópia histórica do preço
        builder.Property(i => i.PrecoAplicado)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        // Cópia histórica da duração
        builder.Property(i => i.DuracaoAplicadaMinutos)
            .IsRequired();

        // Índices
        builder.HasIndex(i => new
        {
            i.EmpresaId,
            i.AgendamentoId
        })
        .HasDatabaseName(
            "IX_ItemAgendamento_Empresa_Agendamento");

        builder.HasIndex(i => new
        {
            i.EmpresaId,
            i.ServicoId
        })
        .HasDatabaseName(
            "IX_ItemAgendamento_Empresa_Servico");
    }
}
