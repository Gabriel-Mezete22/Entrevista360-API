using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Dominio.Entidades;

namespace Repositorio.Configuracoes;

public class SugestaoAvaliacaoConfiguracoes : IEntityTypeConfiguration<SugestaoAvaliacao>
{
    public void Configure(EntityTypeBuilder<SugestaoAvaliacao> builder)
    {
        builder.ToTable("SugestoesAvaliacao");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.Parecer)
            .HasMaxLength(2000);

        builder.Property(s => s.Modelo)
            .HasMaxLength(100)
            .IsRequired();

        builder.HasOne(s => s.Entrevista)
            .WithMany()
            .HasForeignKey(s => s.IdEntrevista)
            .OnDelete(DeleteBehavior.Cascade);

        // Uma entrevista pode ter várias sugestões; a busca é sempre pela mais recente.
        builder.HasIndex(s => new { s.IdEntrevista, s.CriadaEm });
    }
}
