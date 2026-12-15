using Contatos.Domain.Enums;
using Contatos.Application.Contatos;
using Contatos.Domain.Entities;
using Contatos.UnitTests.Fakes;

namespace Contatos.UnitTests.Application;

public class TestesDeConsultarContatoAtivo
{
    private readonly RepositorioDeContatosEmMemoria repositorio = new();

    [Fact]
    public async Task RetornaSomenteOContatoDoIdInformado()
    {
        var primeiro = Criar("Ana");
        var segundo = Criar("Bia");
        await repositorio.AdicionarAsync(primeiro, default);
        await repositorio.AdicionarAsync(segundo, default);

        var consultar = new ConsultarContatoAtivo(repositorio, TimeProvider.System);
        var resultado = await consultar.ExecutarAsync(segundo.Id);

        Assert.NotNull(resultado);
        Assert.Equal(segundo.Id, resultado.Id);
        Assert.Equal("Bia", resultado.Nome);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task RetornaNuloParaContatoInativoOuInexistente(bool cadastrarInativo)
    {
        var contato = Criar("Ana");
        if (cadastrarInativo)
        {
            contato.Desativar();
            await repositorio.AdicionarAsync(contato, default);
        }

        var consultar = new ConsultarContatoAtivo(repositorio, TimeProvider.System);
        Assert.Null(await consultar.ExecutarAsync(contato.Id));
    }

    private static Contato Criar(string nome) =>
        new(nome, new DateOnly(1990, 1, 1), Sexo.F, new DateOnly(2026, 1, 1));
}
