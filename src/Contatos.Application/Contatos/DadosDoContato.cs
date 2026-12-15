using Contatos.Domain.Entities;

namespace Contatos.Application.Contatos;

public record DadosDoContato(
    Guid Id,
    string Nome,
    DateOnly DataDeNascimento,
    string Sexo,
    int Idade,
    bool Ativo)
{
    internal static DadosDoContato De(Contato contato, DateOnly hoje) =>
        new(contato.Id, contato.Nome, contato.DataDeNascimento,
            contato.Sexo, contato.ObterIdade(hoje), contato.Ativo);
}
