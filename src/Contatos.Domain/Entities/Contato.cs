using Contatos.Domain.Enums;

namespace Contatos.Domain.Entities;

public sealed class Contato
{
    public Guid Id { get; private set; }
    public string Nome { get; private set; }
    public DateOnly DataDeNascimento { get; private set; }
    public string Sexo { get; private set; }
    public bool Ativo { get; private set; } = true;

    // Usado pelo EF Core ao materializar um cadastro existente.
    private Contato()
    {
        Nome = null!;
        Sexo = null!;
    }

    public Contato(string nome, DateOnly dataDeNascimento, Sexo sexo, DateOnly hoje)
    {
        ValidarDados(nome, dataDeNascimento, sexo, hoje);
        Id = Guid.NewGuid();
        Nome = nome.Trim();
        DataDeNascimento = dataDeNascimento;
        Sexo = sexo.ToString();
    }

    public int ObterIdade(DateOnly hoje) => CalcularIdade(DataDeNascimento, hoje);

    public void Ativar() => Ativo = true;

    public void Desativar() => Ativo = false;

    public void Editar(string nome, DateOnly dataDeNascimento, Sexo sexo, DateOnly hoje)
    {
        if (!Ativo)
            throw new InvalidOperationException("Apenas contatos ativos podem ser editados.");

        ValidarDados(nome, dataDeNascimento, sexo, hoje);
        Nome = nome.Trim();
        DataDeNascimento = dataDeNascimento;
        Sexo = sexo.ToString();
    }

    public Contato ComEstadoAtivo(bool ativo)
    {
        var copia = (Contato)MemberwiseClone();
        if (ativo)
            copia.Ativar();
        else
            copia.Desativar();
        return copia;
    }

    public Contato ComDadosEditados(string nome, DateOnly nascimento, Sexo sexo, DateOnly hoje)
    {
        var copia = (Contato)MemberwiseClone();
        copia.Editar(nome, nascimento, sexo, hoje);
        return copia;
    }

    private static void ValidarDados(string nome, DateOnly nascimento, Sexo sexo, DateOnly hoje)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nome);
        if (!Enum.IsDefined(sexo))
            throw new ArgumentOutOfRangeException(nameof(sexo), "Sexo deve ser M, F ou O.");
        if (nascimento == default)
            throw new ArgumentOutOfRangeException(nameof(nascimento), "Informe a data de nascimento.");

        if (CalcularIdade(nascimento, hoje) < 18)
            throw new ArgumentOutOfRangeException(nameof(nascimento), "O contato deve ter pelo menos 18 anos.");
    }

    private static int CalcularIdade(DateOnly nascimento, DateOnly hoje)
    {
        if (nascimento > hoje)
            throw new ArgumentOutOfRangeException(nameof(nascimento), "A data de nascimento não pode ser futura.");

        int anos = hoje.Year - nascimento.Year;
        return nascimento.AddYears(anos) > hoje ? anos - 1 : anos;
    }
}
