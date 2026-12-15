using Contatos.Application.Interfaces;

namespace Contatos.Application.Contatos;

public class ListarContatosAtivos(IRepositorioDeContatos repositorio, TimeProvider relogio)
{
    public async Task<IReadOnlyList<DadosDoContato>> ExecutarAsync(CancellationToken cancellationToken = default)
    {
        var contatos = await repositorio.ListarAtivosAsync(cancellationToken);
        var hoje = DateOnly.FromDateTime(relogio.GetLocalNow().DateTime);
        return contatos.Select(contato => DadosDoContato.De(contato, hoje)).ToArray();
    }
}
