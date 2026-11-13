using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Dominio.Entidades;

namespace Repositorio.Configuracoes;

public class SugestaoCriterioConfiguracoes : IEntityTypeConfiguration<SugestaoCriterio>
{
    public void Configure(EntityTypeBuilder<SugestaoCriterio> builder)
    {
        builder.ToTable("SugestoesCriterio", t => t.HasCheckConstraint("CK_SugestoesCriterio_Nota", "[Nota] BETWEEN 0 AND 10"));

        builder.HasKey(s => s.Id);

        builder.Property(s => s.Nota)
            .HasPrecision(4, 2)
            .IsRequired();

        builder.Property(s => s.Justificativa)
            .HasMaxLength(1000);

        builder.Property(s => s.Evidencia)
            .HasMaxLength(2000);

        builder.HasOne(s => s.SugestaoAvaliacao)
            .WithMany(sa => sa.Criterios)
            .HasForeignKey(s => s.IdSugestaoAvaliacao)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(s => s.Criterio)
            .WithMany()
            .HasForeignKey(s => s.IdCriterio)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(s => new { s.IdSugestaoAvaliacao, s.IdCriterio })
            .IsUnique();
    }
}
