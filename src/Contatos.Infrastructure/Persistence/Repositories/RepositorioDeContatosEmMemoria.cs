using Contatos.Application.Interfaces;
using Contatos.Domain.Entities;

namespace Contatos.Infrastructure.Persistence.Repositories;

public sealed class RepositorioDeContatosEmMemoria : IRepositorioDeContatos
{
    private readonly Dictionary<Guid, Contato> contatos = [];
    private readonly Lock sincronizacao = new();

    public Task AdicionarAsync(Contato contato, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (sincronizacao)
            contatos.Add(contato.Id, contato);
        return Task.CompletedTask;
    }

    public Task<bool> ExcluirAsync(Guid id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (sincronizacao)
            return Task.FromResult(contatos.Remove(id));
    }

    public Task<bool> DefinirAtivoAsync(Guid id, bool ativo, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (sincronizacao)
        {
            if (!contatos.TryGetValue(id, out var contato))
                return Task.FromResult(false);

            if (contato.Ativo != ativo)
                contatos[id] = contato.ComEstadoAtivo(ativo);

            return Task.FromResult(true);
        }
    }

    public Task<bool> AtualizarAtivoAsync(Contato atualizado, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (sincronizacao)
        {
            if (!contatos.TryGetValue(atualizado.Id, out var atual) || !atual.Ativo)
                return Task.FromResult(false);

            contatos[atualizado.Id] = atualizado;
            return Task.FromResult(true);
        }
    }

    public Task<Contato?> BuscarAtivoPorIdAsync(Guid id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (sincronizacao)
            return Task.FromResult(contatos.TryGetValue(id, out var contato) && contato.Ativo ? contato : null);
    }

    public Task<IReadOnlyList<Contato>> ListarAtivosAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (sincronizacao)
            return Task.FromResult<IReadOnlyList<Contato>>(contatos.Values.Where(contato => contato.Ativo).ToArray());
    }
}
