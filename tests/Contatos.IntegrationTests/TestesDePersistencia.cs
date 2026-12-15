using Contatos.Domain.Enums;
using Contatos.Domain.Entities;
using Contatos.Infrastructure.Persistence;
using Contatos.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Contatos.IntegrationTests;

public sealed class TestesDePersistencia(SqlServerDeTeste servidor) : IClassFixture<SqlServerDeTeste>
{
    private static readonly DateOnly Hoje = new(2026, 12, 14);

    [Fact]
    public async Task MigrationPermiteGravarELerContatoEmOutroContexto()
    {
        var opcoes = await servidor.CriarBancoAsync();
        var ana = new Contato("Ana", new DateOnly(1990, 5, 10), Sexo.F, Hoje);
        await using (var gravacao = new ContatosDbContext(opcoes))
        {
            Assert.Contains("20261214200816_CriacaoInicial", await gravacao.Database.GetAppliedMigrationsAsync());
            Assert.Empty(await gravacao.Database.GetPendingMigrationsAsync());
            await new RepositorioDeContatosSqlServer(gravacao).AdicionarAsync(ana, default);
        }

        await using var leitura = new ContatosDbContext(opcoes);
        var salvo = await new RepositorioDeContatosSqlServer(leitura).BuscarAtivoPorIdAsync(ana.Id, default);
        Assert.NotNull(salvo);
        Assert.Equal((ana.Id, ana.Nome, ana.DataDeNascimento, ana.Sexo, true, 36),
            (salvo.Id, salvo.Nome, salvo.DataDeNascimento, salvo.Sexo, salvo.Ativo, salvo.ObterIdade(Hoje)));
    }

    [Fact]
    public async Task EditaSomenteAtivosEOcultaInativoAteReativacao()
    {
        var opcoes = await servidor.CriarBancoAsync();
        await using var banco = new ContatosDbContext(opcoes);
        var repositorio = new RepositorioDeContatosSqlServer(banco);
        var ana = new Contato("Ana", new DateOnly(1990, 5, 10), Sexo.F, Hoje);
        var bia = new Contato("Bia", new DateOnly(2000, 3, 1), Sexo.F, Hoje);
        await repositorio.AdicionarAsync(ana, default);
        await repositorio.AdicionarAsync(bia, default);

        var edicao = ana.ComDadosEditados("Alex", new DateOnly(1980, 2, 29), Sexo.M, Hoje);
        Assert.True(await repositorio.AtualizarAtivoAsync(edicao, default));
        Assert.True(await repositorio.DefinirAtivoAsync(ana.Id, false, default));
        Assert.True(await repositorio.DefinirAtivoAsync(ana.Id, false, default));
        Assert.False(await repositorio.AtualizarAtivoAsync(ana, default));
        Assert.Null(await repositorio.BuscarAtivoPorIdAsync(ana.Id, default));
        Assert.Equal(bia.Id, Assert.Single(await repositorio.ListarAtivosAsync(default)).Id);

        Assert.True(await repositorio.DefinirAtivoAsync(ana.Id, true, default));
        Assert.True(await repositorio.DefinirAtivoAsync(ana.Id, true, default));
        var reativado = await repositorio.BuscarAtivoPorIdAsync(ana.Id, default);
        Assert.NotNull(reativado);
        Assert.Equal((edicao.Nome, edicao.DataDeNascimento, edicao.Sexo),
            (reativado.Nome, reativado.DataDeNascimento, reativado.Sexo));
        Assert.Contains(await repositorio.ListarAtivosAsync(default), contato => contato.Id == ana.Id);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ExclusaoRemoveLinhaDeContatoAtivoOuInativo(bool ativo)
    {
        var opcoes = await servidor.CriarBancoAsync();
        await using var banco = new ContatosDbContext(opcoes);
        var repositorio = new RepositorioDeContatosSqlServer(banco);
        var contato = new Contato("Ana", new DateOnly(1990, 5, 10), Sexo.F, Hoje);
        await repositorio.AdicionarAsync(contato, default);
        if (!ativo)
            Assert.True(await repositorio.DefinirAtivoAsync(contato.Id, false, default));

        Assert.True(await repositorio.ExcluirAsync(contato.Id, default));
        Assert.False(await banco.Contatos.AnyAsync(item => item.Id == contato.Id));
        Assert.False(await repositorio.ExcluirAsync(contato.Id, default));
        Assert.False(await repositorio.DefinirAtivoAsync(contato.Id, true, default));
    }
}
