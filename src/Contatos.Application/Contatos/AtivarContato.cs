using Contatos.Application.Interfaces;

namespace Contatos.Application.Contatos;

public class AtivarContato(IRepositorioDeContatos repositorio)
{
    public Task<bool> ExecutarAsync(Guid id, CancellationToken cancellationToken = default) =>
        repositorio.DefinirAtivoAsync(id, ativo: true, cancellationToken);
}
