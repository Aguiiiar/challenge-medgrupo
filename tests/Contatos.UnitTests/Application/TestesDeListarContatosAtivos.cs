using Contatos.Domain.Enums;
using Contatos.Application.Contatos;
using Contatos.Domain.Entities;
using Contatos.Infrastructure.Persistence.Repositories;

namespace Contatos.UnitTests.Application;

public class TestesDeListarContatosAtivos
{
    private sealed class RelogioFixo : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => new(2026, 12, 14, 12, 0, 0, TimeSpan.Zero);
        public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ListaVaziaQuandoNaoHaAtivos(bool temInativo)
    {
        var repositorio = new RepositorioDeContatosEmMemoria();
        if (temInativo)
        {
            var contato = CriarContato("Ana");
            contato.Desativar();
            await repositorio.AdicionarAsync(contato, default);
        }

        var listar = new ListarContatosAtivos(repositorio, new RelogioFixo());
        Assert.Empty(await listar.ExecutarAsync());
    }

    [Fact]
    public async Task RetornaTodosOsAtivosComIdadeNaDataDaConsulta()
    {
        var repositorio = new RepositorioDeContatosEmMemoria();
        var ana = CriarContato("Ana");
        var bia = CriarContato("Bia");
        var leo = CriarContato("Leo");
        bia.Desativar();

        foreach (var contato in new[] { ana, bia, leo })
            await repositorio.AdicionarAsync(contato, default);

        var listar = new ListarContatosAtivos(repositorio, new RelogioFixo());
        var resultado = await listar.ExecutarAsync();

        Assert.Equal(2, resultado.Count);
        Assert.Contains(resultado, item => item.Id == ana.Id);
        Assert.Contains(resultado, item => item.Id == leo.Id);
        Assert.All(resultado, item => Assert.Equal(26, item.Idade));
    }

    private static Contato CriarContato(string nome) =>
        new(nome, new DateOnly(2000, 12, 14), Sexo.F, new DateOnly(2020, 1, 1));
}
