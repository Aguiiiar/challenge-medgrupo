using Contatos.Domain.Enums;
using Contatos.Application.Interfaces;
using Contatos.Domain.Entities;

namespace Contatos.Application.Contatos;

public class CriarContato(IRepositorioDeContatos repositorio, TimeProvider relogio)
{
    public async Task<DadosDoContato> ExecutarAsync(
        string nome, DateOnly dataDeNascimento, Sexo sexo, CancellationToken cancellationToken = default)
    {
        var hoje = DateOnly.FromDateTime(relogio.GetLocalNow().DateTime);
        var contato = new Contato(nome, dataDeNascimento, sexo, hoje);

        await repositorio.AdicionarAsync(contato, cancellationToken);

        return DadosDoContato.De(contato, hoje);
    }
}
