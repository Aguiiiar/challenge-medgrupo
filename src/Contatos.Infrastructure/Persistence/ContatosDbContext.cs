using Contatos.Domain.Entities;
using Contatos.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace Contatos.Infrastructure.Persistence;

public sealed class ContatosDbContext(DbContextOptions<ContatosDbContext> opcoes) : DbContext(opcoes)
{
    public DbSet<Contato> Contatos => Set<Contato>();

    protected override void OnModelCreating(ModelBuilder modelo) =>
        modelo.ApplyConfiguration(new ConfiguracaoDeContato());
}
