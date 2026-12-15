using Contatos.Domain.Enums;
using Contatos.Application.Interfaces;

namespace Contatos.Application.Contatos;

public class EditarContato(IRepositorioDeContatos repositorio, TimeProvider relogio)
{
    public async Task<bool> ExecutarAsync(Guid id, string nome, DateOnly nascimento, Sexo sexo,
        CancellationToken cancellationToken = default)
    {
        var contato = await repositorio.BuscarAtivoPorIdAsync(id, cancellationToken);
        if (contato is null)
            return false;

        var hoje = DateOnly.FromDateTime(relogio.GetLocalNow().DateTime);
        var atualizado = contato.ComDadosEditados(nome, nascimento, sexo, hoje);
        return await repositorio.AtualizarAtivoAsync(atualizado, cancellationToken);
    }
}
