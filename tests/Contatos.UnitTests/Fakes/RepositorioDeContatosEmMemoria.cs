using Contatos.Application.Interfaces;
using Contatos.Domain.Entities;

namespace Contatos.UnitTests.Fakes;

internal sealed class RepositorioDeContatosEmMemoria : IRepositorioDeContatos
{
    private readonly List<Contato> contatos = [];

    public IReadOnlyList<Contato> Contatos => contatos;

    public Task AdicionarAsync(Contato contato, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        contatos.Add(contato);
        return Task.CompletedTask;
    }

    public Task<bool> ExcluirAsync(Guid id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(contatos.RemoveAll(contato => contato.Id == id) > 0);
    }

    public Task<bool> DefinirAtivoAsync(Guid id, bool ativo, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var contato = contatos.Find(item => item.Id == id);
        if (contato is null)
            return Task.FromResult(false);

        if (ativo)
            contato.Ativar();
        else
            contato.Desativar();

        return Task.FromResult(true);
    }

    public Task<bool> AtualizarAtivoAsync(Contato atualizado, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var indice = contatos.FindIndex(contato => contato.Id == atualizado.Id && contato.Ativo);
        if (indice < 0)
            return Task.FromResult(false);

        contatos[indice] = atualizado;
        return Task.FromResult(true);
    }

    public Task<Contato?> BuscarAtivoPorIdAsync(Guid id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(contatos.FirstOrDefault(contato => contato.Id == id && contato.Ativo));
    }

    public Task<IReadOnlyList<Contato>> ListarAtivosAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult<IReadOnlyList<Contato>>(contatos.Where(contato => contato.Ativo).ToArray());
    }
}
