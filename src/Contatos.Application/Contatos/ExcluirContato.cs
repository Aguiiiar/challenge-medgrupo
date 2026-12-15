using Contatos.Application.Interfaces;

namespace Contatos.Application.Contatos;

public class ExcluirContato(IRepositorioDeContatos repositorio)
{
    public Task<bool> ExecutarAsync(Guid id, CancellationToken cancellationToken = default) =>
        repositorio.ExcluirAsync(id, cancellationToken);
}
