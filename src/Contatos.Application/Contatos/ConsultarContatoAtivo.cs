using Contatos.Application.Interfaces;

namespace Contatos.Application.Contatos;

public class ConsultarContatoAtivo(IRepositorioDeContatos repositorio, TimeProvider relogio)
{
    public async Task<DadosDoContato?> ExecutarAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var contato = await repositorio.BuscarAtivoPorIdAsync(id, cancellationToken);
        if (contato is null)
            return null;

        var hoje = DateOnly.FromDateTime(relogio.GetLocalNow().DateTime);
        return DadosDoContato.De(contato, hoje);
    }
}
