using Contatos.Domain.Enums;
using Contatos.Application.Contatos;
using Contatos.Domain.Entities;
using Contatos.UnitTests.Fakes;

namespace Contatos.UnitTests.Application;

public class TestesDeDesativarContato
{
    [Fact]
    public async Task MantemCadastroInativoEOmiteContatoNasConsultas()
    {
        var repositorio = new RepositorioDeContatosEmMemoria();
        var contato = new Contato("Ana", new DateOnly(1990, 1, 1), Sexo.F, new DateOnly(2026, 1, 1));
        await repositorio.AdicionarAsync(contato, default);
        var desativar = new DesativarContato(repositorio);

        Assert.True(await desativar.ExecutarAsync(contato.Id));
        Assert.True(await desativar.ExecutarAsync(contato.Id));
        var salvo = Assert.Single(repositorio.Contatos);
        Assert.Equal(contato.Id, salvo.Id);
        Assert.False(salvo.Ativo);
        Assert.Empty(await repositorio.ListarAtivosAsync(default));
        Assert.Null(await repositorio.BuscarAtivoPorIdAsync(contato.Id, default));
    }

    [Fact]
    public async Task IndicaQuandoIdNaoExiste()
    {
        var desativar = new DesativarContato(new RepositorioDeContatosEmMemoria());
        Assert.False(await desativar.ExecutarAsync(Guid.NewGuid()));
    }
}
