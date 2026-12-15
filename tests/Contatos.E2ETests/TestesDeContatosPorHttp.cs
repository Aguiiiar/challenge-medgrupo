using Contatos.Application.Interfaces;
using Contatos.Infrastructure.Persistence.Repositories;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Contatos.Api.Controllers;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Contatos.E2ETests;

public sealed class TestesDeContatosPorHttp : IDisposable
{
    private const string Rota = "/api/contatos";
    private readonly WebApplicationFactory<ContatosController> api =
        new WebApplicationFactory<ContatosController>().WithWebHostBuilder(host =>
        {
            host.UseSetting("Banco:AplicarMigrations", "false");
            host.ConfigureServices(servicos =>
            {
                servicos.RemoveAll<IRepositorioDeContatos>();
                servicos.AddSingleton<IRepositorioDeContatos, RepositorioDeContatosEmMemoria>();
            });
        });
    private readonly HttpClient cliente;

    public TestesDeContatosPorHttp()
    {
        api.UseKestrel(0);
        cliente = api.CreateClient();
    }

    [Fact]
    public async Task ListaVaziaDepoisCriaEListaOMesmoContato()
    {
        Assert.Empty(await Listar());

        var pedido = new { nome = "Ana", dataDeNascimento = "2000-01-01", sexo = "F" };
        using var resposta = await cliente.PostAsJsonAsync(Rota, pedido);

        Assert.Equal(HttpStatusCode.Created, resposta.StatusCode);
        var criado = await resposta.Content.ReadFromJsonAsync<JsonElement>();
        Assert.NotEqual(Guid.Empty, criado.GetProperty("id").GetGuid());
        Assert.Equal(pedido.nome, criado.GetProperty("nome").GetString());
        Assert.Equal(pedido.dataDeNascimento, criado.GetProperty("dataDeNascimento").GetString());
        Assert.Equal(pedido.sexo, criado.GetProperty("sexo").GetString());
        Assert.True(criado.GetProperty("ativo").GetBoolean());
        Assert.Equal(DateTime.Now.Year - 2000, criado.GetProperty("idade").GetInt32());

        var listado = Assert.Single(await Listar());
        Assert.True(JsonElement.DeepEquals(criado, listado));
    }

    [Fact]
    public async Task ConsultaPorIdDevolveContatoCriadoPorHttp()
    {
        var pedido = new { nome = "Bia", dataDeNascimento = "1990-05-20", sexo = "F" };
        using var cadastro = await cliente.PostAsJsonAsync(Rota, pedido);
        Assert.Equal(HttpStatusCode.Created, cadastro.StatusCode);
        var criado = await cadastro.Content.ReadFromJsonAsync<JsonElement>();
        var id = criado.GetProperty("id").GetGuid();

        using var resposta = await cliente.GetAsync($"{Rota}/{id}");

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        Assert.True(JsonElement.DeepEquals(criado, await resposta.Content.ReadFromJsonAsync<JsonElement>()));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ConsultaPorIdRetorna404ParaInativoOuInexistente(bool cadastrarInativo)
    {
        var id = cadastrarInativo ? await CadastrarInativo() : Guid.NewGuid();

        using var resposta = await cliente.GetAsync($"{Rota}/{id}");
        Assert.Equal(HttpStatusCode.NotFound, resposta.StatusCode);
    }

    [Theory]
    [InlineData("zero")]
    [InlineData("sem-data")]
    [InlineData("menor")]
    [InlineData("futura")]
    [InlineData("ausente")]
    public async Task CadastroInvalidoRetorna400EPreservaListaVazia(string cenario)
    {
        var pedido = new Dictionary<string, string> { ["nome"] = "Ana", ["sexo"] = "F" };
        if (cenario != "ausente")
            pedido["dataDeNascimento"] = cenario switch
            {
                "zero" => DateTime.Today.ToString("yyyy-MM-dd"),
                "sem-data" => "0001-01-01",
                "menor" => $"{DateTime.Now.Year - 1}-01-01",
                _ => "9999-12-31"
            };

        using var resposta = await cliente.PostAsJsonAsync(Rota, pedido);

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
        var problema = await resposta.Content.ReadFromJsonAsync<JsonElement>();
        Assert.NotEmpty(problema.GetProperty("errors").EnumerateObject());
        Assert.Empty(await Listar());
    }

    [Fact]
    public async Task EditaContatoAtivoEConsultaOsDadosAtualizados()
    {
        var criado = await CadastrarContato();
        var id = criado.GetProperty("id").GetGuid();
        var dados = new { nome = "Alex", dataDeNascimento = "1980-01-01", sexo = "M" };
        using var edicao = await cliente.PutAsJsonAsync($"{Rota}/{id}", dados);
        Assert.Equal(HttpStatusCode.NoContent, edicao.StatusCode);
        Assert.Empty(await edicao.Content.ReadAsByteArrayAsync());

        var atualizado = await cliente.GetFromJsonAsync<JsonElement>($"{Rota}/{id}");
        Assert.Equal(id, atualizado.GetProperty("id").GetGuid());
        Assert.True(atualizado.GetProperty("ativo").GetBoolean());
        Assert.Equal(dados.nome, atualizado.GetProperty("nome").GetString());
        Assert.Equal(dados.sexo, atualizado.GetProperty("sexo").GetString());
        Assert.Equal(dados.dataDeNascimento, atualizado.GetProperty("dataDeNascimento").GetString());
        Assert.Equal(DateTime.Now.Year - 1980, atualizado.GetProperty("idade").GetInt32());
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task EdicaoDeInativoOuInexistenteRetorna404(bool cadastrarInativo)
    {
        var id = cadastrarInativo ? await CadastrarInativo() : Guid.NewGuid();

        var pedido = new { nome = "Alex", dataDeNascimento = "1980-01-01", sexo = "M" };
        using var resposta = await cliente.PutAsJsonAsync($"{Rota}/{id}", pedido);
        Assert.Equal(HttpStatusCode.NotFound, resposta.StatusCode);
        Assert.Empty(await Listar());
    }

    [Theory]
    [InlineData("zero")]
    [InlineData("sem-data")]
    [InlineData("menor")]
    [InlineData("futura")]
    [InlineData("incompleto")]
    public async Task EdicaoInvalidaRetorna400EPreservaDetalhes(string cenario)
    {
        var original = await CadastrarContato();
        var rota = $"{Rota}/{original.GetProperty("id").GetGuid()}";
        var pedido = new Dictionary<string, string> { ["nome"] = "Alex", ["sexo"] = "M" };
        if (cenario != "incompleto")
            pedido["dataDeNascimento"] = cenario switch
            {
                "zero" => DateTime.Today.ToString("yyyy-MM-dd"),
                "sem-data" => "0001-01-01",
                "menor" => $"{DateTime.Now.Year - 1}-01-01",
                _ => "9999-12-31"
            };

        using var resposta = await cliente.PutAsJsonAsync(rota, pedido);
        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
        var depois = await cliente.GetFromJsonAsync<JsonElement>(rota);
        Assert.True(JsonElement.DeepEquals(original, depois));
    }

    [Fact]
    public async Task DesativacaoRepetidaOcultaSomenteOContatoEscolhido()
    {
        var id = (await CadastrarContato()).GetProperty("id").GetGuid();
        var outro = await CadastrarContato();
        Assert.Equal(2, (await Listar()).Length);

        await Desativar(id);
        await Desativar(id);

        using var detalhes = await cliente.GetAsync($"{Rota}/{id}");
        Assert.Equal(HttpStatusCode.NotFound, detalhes.StatusCode);
        Assert.True(JsonElement.DeepEquals(outro, Assert.Single(await Listar())));
    }

    [Fact]
    public async Task DesativacaoDeIdInexistenteRetorna404()
    {
        using var resposta = await cliente.PatchAsync($"{Rota}/{Guid.NewGuid()}/desativar", null);
        Assert.Equal(HttpStatusCode.NotFound, resposta.StatusCode);
    }

    [Fact]
    public async Task ReativacaoRestabeleceListagemEDetalhesDoMesmoContato()
    {
        var original = await CadastrarContato();
        var id = original.GetProperty("id").GetGuid();
        await Desativar(id);
        await CadastrarInativo();
        Assert.Empty(await Listar());
        using var oculto = await cliente.GetAsync($"{Rota}/{id}");
        Assert.Equal(HttpStatusCode.NotFound, oculto.StatusCode);

        for (var tentativa = 0; tentativa < 2; tentativa++)
        {
            using var resposta = await cliente.PatchAsync($"{Rota}/{id}/ativar", null);
            Assert.Equal(HttpStatusCode.NoContent, resposta.StatusCode);
            Assert.Empty(await resposta.Content.ReadAsByteArrayAsync());
        }

        Assert.True(JsonElement.DeepEquals(original, Assert.Single(await Listar())));
        using var detalhes = await cliente.GetAsync($"{Rota}/{id}");
        Assert.Equal(HttpStatusCode.OK, detalhes.StatusCode);
        Assert.True(JsonElement.DeepEquals(original, await detalhes.Content.ReadFromJsonAsync<JsonElement>()));
    }

    [Fact]
    public async Task AtivacaoDeIdInexistenteRetorna404()
    {
        using var resposta = await cliente.PatchAsync($"{Rota}/{Guid.NewGuid()}/ativar", null);
        Assert.Equal(HttpStatusCode.NotFound, resposta.StatusCode);
        Assert.Empty(await Listar());
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ExclusaoDefinitivaRemoveSomenteOContatoEscolhido(bool desativarAntes)
    {
        var id = (await CadastrarContato()).GetProperty("id").GetGuid();
        var outro = await CadastrarContato();
        if (desativarAntes)
            await Desativar(id);

        using var exclusao = await cliente.DeleteAsync($"{Rota}/{id}");
        Assert.Equal(HttpStatusCode.NoContent, exclusao.StatusCode);
        Assert.Empty(await exclusao.Content.ReadAsByteArrayAsync());

        using var detalhes = await cliente.GetAsync($"{Rota}/{id}");
        Assert.Equal(HttpStatusCode.NotFound, detalhes.StatusCode);
        using var reativacao = await cliente.PatchAsync($"{Rota}/{id}/ativar", null);
        Assert.Equal(HttpStatusCode.NotFound, reativacao.StatusCode);
        using var repeticao = await cliente.DeleteAsync($"{Rota}/{id}");
        Assert.Equal(HttpStatusCode.NotFound, repeticao.StatusCode);
        Assert.True(JsonElement.DeepEquals(outro, Assert.Single(await Listar())));
    }

    [Theory]
    [InlineData("M", true)]
    [InlineData("F", true)]
    [InlineData("O", true)]
    [InlineData("X", false)]
    [InlineData("m", false)]
    [InlineData("Outros", false)]
    public async Task ValidaSexoNoCadastroENaEdicao(string sexo, bool permitido)
    {
        var existente = await CadastrarContato();
        var id = existente.GetProperty("id").GetGuid();
        var pedido = new { nome = "Alex", dataDeNascimento = "1990-01-01", sexo };

        using var cadastro = await cliente.PostAsJsonAsync(Rota, pedido);
        using var edicao = await cliente.PutAsJsonAsync($"{Rota}/{id}", pedido);

        Assert.Equal(permitido ? HttpStatusCode.Created : HttpStatusCode.BadRequest, cadastro.StatusCode);
        Assert.Equal(permitido ? HttpStatusCode.NoContent : HttpStatusCode.BadRequest, edicao.StatusCode);
    }

    private async Task<Guid> CadastrarInativo()
    {
        var id = (await CadastrarContato()).GetProperty("id").GetGuid();
        await Desativar(id);
        return id;
    }

    private async Task Desativar(Guid id)
    {
        using var resposta = await cliente.PatchAsync($"{Rota}/{id}/desativar", null);
        Assert.Equal(HttpStatusCode.NoContent, resposta.StatusCode);
        Assert.Empty(await resposta.Content.ReadAsByteArrayAsync());
    }

    private async Task<JsonElement> CadastrarContato()
    {
        var pedido = new { nome = "Ana", dataDeNascimento = "1990-01-01", sexo = "F" };
        using var resposta = await cliente.PostAsJsonAsync(Rota, pedido);
        Assert.Equal(HttpStatusCode.Created, resposta.StatusCode);
        return await resposta.Content.ReadFromJsonAsync<JsonElement>();
    }

    private async Task<JsonElement[]> Listar()
    {
        using var resposta = await cliente.GetAsync(Rota);
        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        return Assert.IsType<JsonElement[]>(await resposta.Content.ReadFromJsonAsync<JsonElement[]>());
    }

    public void Dispose()
    {
        cliente.Dispose();
        api.Dispose();
    }
}
