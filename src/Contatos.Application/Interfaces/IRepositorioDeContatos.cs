using Contatos.Domain.Entities;

namespace Contatos.Application.Interfaces;

public interface IRepositorioDeContatos
{
    Task AdicionarAsync(Contato contato, CancellationToken cancellationToken);
    Task<bool> ExcluirAsync(Guid id, CancellationToken cancellationToken);
    Task<bool> DefinirAtivoAsync(Guid id, bool ativo, CancellationToken cancellationToken);
    Task<bool> AtualizarAtivoAsync(Contato atualizado, CancellationToken cancellationToken);
    Task<Contato?> BuscarAtivoPorIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<Contato>> ListarAtivosAsync(CancellationToken cancellationToken);
}
