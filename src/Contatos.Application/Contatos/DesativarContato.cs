using Contatos.Application.Interfaces;

namespace Contatos.Application.Contatos;

public class DesativarContato(IRepositorioDeContatos repositorio)
{
    public Task<bool> ExecutarAsync(Guid id, CancellationToken cancellationToken = default) =>
        repositorio.DefinirAtivoAsync(id, ativo: false, cancellationToken);
}
