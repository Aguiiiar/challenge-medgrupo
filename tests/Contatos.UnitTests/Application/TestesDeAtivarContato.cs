using Contatos.Domain.Enums;
using Contatos.Application.Contatos;
using Contatos.Domain.Entities;
using Contatos.UnitTests.Fakes;

namespace Contatos.UnitTests.Application;

public class TestesDeAtivarContato
{
    [Fact]
    public async Task ReativarDuasVezesPreservaContatoNasConsultas()
    {
        var repositorio = new RepositorioDeContatosEmMemoria();
        var contato = new Contato("Ana", new DateOnly(1990, 1, 1), Sexo.F, new DateOnly(2026, 1, 1));
        contato.Desativar();
        await repositorio.AdicionarAsync(contato, default);
        var ativar = new AtivarContato(repositorio);

        Assert.True(await ativar.ExecutarAsync(contato.Id));
        Assert.True(await ativar.ExecutarAsync(contato.Id));

        var listado = Assert.Single(await repositorio.ListarAtivosAsync(default));
        Assert.Equal(contato.Id, listado.Id);
        var detalhes = await repositorio.BuscarAtivoPorIdAsync(contato.Id, default);
        Assert.NotNull(detalhes);
        Assert.True(detalhes.Ativo);
    }

    [Fact]
    public async Task IndicaQuandoIdNaoExiste()
    {
        var ativar = new AtivarContato(new RepositorioDeContatosEmMemoria());
        Assert.False(await ativar.ExecutarAsync(Guid.NewGuid()));
    }
}
