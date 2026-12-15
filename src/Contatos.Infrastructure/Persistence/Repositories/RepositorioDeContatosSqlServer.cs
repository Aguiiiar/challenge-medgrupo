using Contatos.Application.Interfaces;
using Contatos.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Contatos.Infrastructure.Persistence.Repositories;

public sealed class RepositorioDeContatosSqlServer(ContatosDbContext banco) : IRepositorioDeContatos
{
    private IQueryable<Contato> Ativos => banco.Contatos.AsNoTracking().Where(contato => contato.Ativo);

    public async Task AdicionarAsync(Contato contato, CancellationToken cancellationToken)
    {
        banco.Contatos.Add(contato);
        await banco.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> ExcluirAsync(Guid id, CancellationToken cancellationToken) =>
        await banco.Contatos.Where(contato => contato.Id == id).ExecuteDeleteAsync(cancellationToken) != 0;

    public async Task<bool> DefinirAtivoAsync(Guid id, bool ativo, CancellationToken cancellationToken) =>
        await banco.Contatos.Where(contato => contato.Id == id)
            .ExecuteUpdateAsync(campos => campos.SetProperty(contato => contato.Ativo, ativo), cancellationToken) != 0;

    public async Task<bool> AtualizarAtivoAsync(Contato atualizado, CancellationToken cancellationToken) =>
        await Ativos.Where(contato => contato.Id == atualizado.Id)
            .ExecuteUpdateAsync(campos => campos
                .SetProperty(contato => contato.Nome, atualizado.Nome)
                .SetProperty(contato => contato.DataDeNascimento, atualizado.DataDeNascimento)
                .SetProperty(contato => contato.Sexo, atualizado.Sexo), cancellationToken) != 0;

    public Task<Contato?> BuscarAtivoPorIdAsync(Guid id, CancellationToken cancellationToken) =>
        Ativos.SingleOrDefaultAsync(contato => contato.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Contato>> ListarAtivosAsync(CancellationToken cancellationToken) =>
        await Ativos.ToListAsync(cancellationToken);
}
