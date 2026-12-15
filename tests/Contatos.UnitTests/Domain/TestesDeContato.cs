using Contatos.Domain.Enums;
using Contatos.Domain.Entities;

namespace Contatos.UnitTests.Domain;

public class TestesDeContato
{
    private static readonly DateOnly Hoje = new(2026, 12, 14);
    private static readonly DateOnly Nascimento = new(2008, 12, 14);

    private static Contato CriarContato() => new("Ana", Nascimento, Sexo.F, Hoje);

    [Fact]
    public void CriaContatoAtivoNoAniversarioDeDezoitoAnos()
    {
        var contato = CriarContato();

        Assert.True(contato.Ativo);
        Assert.NotEqual(Guid.Empty, contato.Id);
        Assert.Equal(18, contato.ObterIdade(Hoje));
    }

    [Theory]
    [InlineData(2008, 12, 15)]
    [InlineData(2026, 12, 14)]
    [InlineData(2026, 12, 15)]
    public void RecusaNascimentoInvalidoNaCriacao(int ano, int mes, int dia)
    {
        var nascimento = new DateOnly(ano, mes, dia);
        Assert.Throws<ArgumentOutOfRangeException>(() => new Contato("Ana", nascimento, Sexo.F, Hoje));
    }

    [Fact]
    public void IdadeMudaNoAniversarioSemEditarContato()
    {
        var contato = CriarContato();

        Assert.Equal(18, contato.ObterIdade(new DateOnly(2027, 12, 13)));
        Assert.Equal(19, contato.ObterIdade(new DateOnly(2027, 12, 14)));
    }

    [Fact]
    public void NascimentoEmAnoBissextoCompletaIdadeEm28DeFevereiroNoAnoComum()
    {
        var nascimento = new DateOnly(2008, 2, 29);
        var contato = new Contato("Ana", nascimento, Sexo.F, new DateOnly(2026, 2, 28));

        Assert.Equal(18, contato.ObterIdade(new DateOnly(2026, 2, 28)));
        Assert.Equal(17, contato.ObterIdade(new DateOnly(2026, 2, 27)));
    }

    [Fact]
    public void EditaSomenteEnquantoAtivoMesmoAposRepetirTransicoes()
    {
        var contato = CriarContato();
        contato.Desativar();
        contato.Desativar();

        Assert.False(contato.Ativo);
        Assert.Throws<InvalidOperationException>(() => contato.Editar("Bia", Nascimento, Sexo.F, Hoje));
        Assert.Equal("Ana", contato.Nome);

        contato.Ativar();
        contato.Ativar();
        var novoNascimento = new DateOnly(1999, 1, 1);
        contato.Editar("Alex", novoNascimento, Sexo.M, Hoje);

        Assert.True(contato.Ativo);
        Assert.Equal("Alex", contato.Nome);
        Assert.Equal(novoNascimento, contato.DataDeNascimento);
        Assert.Equal("M", contato.Sexo);
    }

    [Theory]
    [InlineData(2008, 12, 15)]
    [InlineData(2026, 12, 15)]
    public void EdicaoComNascimentoInvalidoPreservaDados(int ano, int mes, int dia)
    {
        var contato = CriarContato();

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            contato.Editar("Alex", new DateOnly(ano, mes, dia), Sexo.M, Hoje));

        Assert.Equal("Ana", contato.Nome);
        Assert.Equal(Nascimento, contato.DataDeNascimento);
        Assert.Equal("F", contato.Sexo);
    }

    [Fact]
    public void ExigeNomeNoCadastro() =>
        Assert.Throws<ArgumentException>(() => new Contato(" ", Nascimento, Sexo.F, Hoje));

    [Fact]
    public void RecusaValorDeSexoForaDoEnum() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new Contato("Ana", Nascimento, (Sexo)99, Hoje));
}
