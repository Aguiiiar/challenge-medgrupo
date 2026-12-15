using Contatos.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Contatos.Infrastructure.Persistence.Configurations;

internal sealed class ConfiguracaoDeContato : IEntityTypeConfiguration<Contato>
{
    public void Configure(EntityTypeBuilder<Contato> entidade)
    {
        entidade.ToTable("Contatos");
        entidade.HasKey(contato => contato.Id);
        entidade.Property(contato => contato.Id).ValueGeneratedNever();
        entidade.Property(contato => contato.Nome).IsRequired();
        entidade.Property(contato => contato.DataDeNascimento).HasColumnType("date");
        entidade.Property(contato => contato.Sexo).IsRequired();
        entidade.Property(contato => contato.Ativo).IsRequired();
    }
}
