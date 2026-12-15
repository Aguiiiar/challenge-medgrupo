using Contatos.Domain.Enums;
using Contatos.Application.Contatos;
using Contatos.UnitTests.Fakes;

namespace Contatos.UnitTests.Application;

public class TestesDeCriarContato
{
    private sealed class RelogioFixo : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => new(2026, 12, 14, 12, 0, 0, TimeSpan.Zero);
        public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
    }

    private readonly RepositorioDeContatosEmMemoria repositorio = new();

    [Fact]
    public async Task SalvaUmContatoERetornaOsDadosDoCadastro()
    {
        var casoDeUso = new CriarContato(repositorio, new RelogioFixo());
        var nascimento = new DateOnly(2008, 12, 14);

        var resultado = await casoDeUso.ExecutarAsync(" Ana ", nascimento, Sexo.F);

        var salvo = Assert.Single(repositorio.Contatos);
        Assert.Equal("Ana", salvo.Nome);
        Assert.Equal(nascimento, salvo.DataDeNascimento);
        Assert.Equal("F", salvo.Sexo);
        Assert.True(salvo.Ativo);
        Assert.NotEqual(Guid.Empty, salvo.Id);
        Assert.Equal(new DadosDoContato(salvo.Id, "Ana", nascimento, "F", 18, true), resultado);
    }

    [Fact]
    public async Task RecusaMenorDeIdadeAntesDeSalvar()
    {
        var casoDeUso = new CriarContato(repositorio, new RelogioFixo());

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            casoDeUso.ExecutarAsync("Ana", new DateOnly(2008, 12, 15), Sexo.F));

        Assert.Empty(repositorio.Contatos);
    }

    [Fact]
    public async Task RepassaCancelamentoAoRepositorio()
    {
        var casoDeUso = new CriarContato(repositorio, new RelogioFixo());
        var cancelado = new CancellationToken(canceled: true);

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            casoDeUso.ExecutarAsync("Ana", new DateOnly(2000, 1, 1), Sexo.F, cancelado));

        Assert.Empty(repositorio.Contatos);
    }
}
