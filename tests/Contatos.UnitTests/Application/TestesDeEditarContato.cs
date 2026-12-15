using Contatos.Domain.Enums;
using Contatos.Application.Contatos;
using Contatos.Domain.Entities;
using Contatos.UnitTests.Fakes;

namespace Contatos.UnitTests.Application;

public class TestesDeEditarContato
{
    private readonly RepositorioDeContatosEmMemoria repositorio = new();
    private readonly Contato original = new("Ana", new DateOnly(1990, 1, 1), Sexo.F, new DateOnly(2026, 1, 1));

    [Fact]
    public async Task SubstituiDadosDoAtivoPreservandoIdEEstado()
    {
        await repositorio.AdicionarAsync(original, default);
        var editar = new EditarContato(repositorio, TimeProvider.System);
        var nascimento = new DateOnly(1980, 1, 1);

        Assert.True(await editar.ExecutarAsync(original.Id, "Alex", nascimento, Sexo.M));

        var salvo = Assert.Single(repositorio.Contatos);
        Assert.Equal((original.Id, "Alex", nascimento, "M", true),
            (salvo.Id, salvo.Nome, salvo.DataDeNascimento, salvo.Sexo, salvo.Ativo));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task RecusaInativoOuInexistente(bool cadastrarInativo)
    {
        if (cadastrarInativo)
        {
            original.Desativar();
            await repositorio.AdicionarAsync(original, default);
        }
        var editar = new EditarContato(repositorio, TimeProvider.System);
        Assert.False(await editar.ExecutarAsync(original.Id, "Alex", original.DataDeNascimento, Sexo.M));
        Assert.DoesNotContain(repositorio.Contatos, contato => contato.Nome == "Alex");
    }

    [Fact]
    public async Task DadosInvalidosPreservamCadastroAnterior()
    {
        await repositorio.AdicionarAsync(original, default);
        var editar = new EditarContato(repositorio, TimeProvider.System);

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            editar.ExecutarAsync(original.Id, "Alex", DateOnly.MaxValue, Sexo.M));
        Assert.Same(original, Assert.Single(repositorio.Contatos));
        Assert.Equal("Ana", original.Nome);
    }
}
