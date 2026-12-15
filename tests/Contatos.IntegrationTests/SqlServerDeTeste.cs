using System.Diagnostics;
using System.Security.Cryptography;
using Contatos.Infrastructure.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Contatos.IntegrationTests;

public sealed class SqlServerDeTeste : IAsyncLifetime
{
    private readonly string projeto = $"contatos-testes-{Guid.NewGuid():N}";
    private readonly string senha = "Aa1!" + Convert.ToHexString(RandomNumberGenerator.GetBytes(24));
    private string endereco = "";

    public async Task InitializeAsync()
    {
        await ComposeAsync("up", "-d", "--wait", "--wait-timeout", "180");
        var porta = await ComposeAsync("port", "sqlserver", "1433");
        endereco = porta.Trim().Replace(':', ',');
    }

    public async Task<DbContextOptions<ContatosDbContext>> CriarBancoAsync()
    {
        var conexao = new SqlConnectionStringBuilder
        {
            DataSource = endereco,
            InitialCatalog = $"ContatosTeste_{Guid.NewGuid():N}",
            UserID = "sa",
            Password = senha,
            TrustServerCertificate = true
        };
        var opcoes = new DbContextOptionsBuilder<ContatosDbContext>().UseSqlServer(conexao.ConnectionString).Options;
        await using var banco = new ContatosDbContext(opcoes);
        await banco.Database.MigrateAsync();
        return opcoes;
    }

    public Task DisposeAsync() => ComposeAsync("down", "--volumes");

    private async Task<string> ComposeAsync(params string[] argumentos)
    {
        var inicio = new ProcessStartInfo("docker")
        {
            WorkingDirectory = AppContext.BaseDirectory,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false
        };
        foreach (var argumento in new[] { "compose", "-f", "compose.testes.yaml", "-p", projeto }.Concat(argumentos))
            inicio.ArgumentList.Add(argumento);
        inicio.Environment["SENHA_SQL_TESTES"] = senha;

        using var processo = Process.Start(inicio) ?? throw new InvalidOperationException("Docker indisponível.");
        var saida = processo.StandardOutput.ReadToEndAsync();
        var erro = processo.StandardError.ReadToEndAsync();
        await processo.WaitForExitAsync();
        if (processo.ExitCode != 0)
            throw new InvalidOperationException($"Falha no Docker Compose de testes: {await erro}");
        return await saida;
    }
}
