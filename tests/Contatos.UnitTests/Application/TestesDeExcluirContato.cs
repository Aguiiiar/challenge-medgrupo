using Contatos.Domain.Enums;
using Contatos.Application.Contatos;
using Contatos.Domain.Entities;
using Contatos.UnitTests.Fakes;

namespace Contatos.UnitTests.Application;

public class TestesDeExcluirContato
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task RemoveCadastroAtivoOuInativo(bool desativarAntes)
    {
        var repositorio = new RepositorioDeContatosEmMemoria();
        var contato = new Contato("Ana", new DateOnly(1990, 1, 1), Sexo.F, new DateOnly(2026, 1, 1));
        if (desativarAntes)
            contato.Desativar();
        await repositorio.AdicionarAsync(contato, default);

        var excluir = new ExcluirContato(repositorio);
        Assert.True(await excluir.ExecutarAsync(contato.Id));
        Assert.Empty(repositorio.Contatos);
        Assert.False(await excluir.ExecutarAsync(contato.Id));
    }
}
