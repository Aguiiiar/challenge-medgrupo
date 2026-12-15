using Contatos.Api.DTOs;
using Contatos.Application.Contatos;
using Contatos.Application.Interfaces;
using Contatos.Infrastructure.Persistence.Repositories;
using Contatos.Infrastructure.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers().AddJsonOptions(opcoes =>
    opcoes.JsonSerializerOptions.Converters.Add(new ConversorDeSexo()));
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddDbContext<ContatosDbContext>(opcoes =>
{
    var conexao = new SqlConnectionStringBuilder(builder.Configuration.GetConnectionString("Contatos"));
    if (builder.Configuration["Banco:Senha"] is { Length: > 0 } senha)
        conexao.Password = senha;
    opcoes.UseSqlServer(conexao.ConnectionString);
});
builder.Services.AddScoped<IRepositorioDeContatos, RepositorioDeContatosSqlServer>();
builder.Services.AddScoped<CriarContato>();
builder.Services.AddScoped<ExcluirContato>();
builder.Services.AddScoped<AtivarContato>();
builder.Services.AddScoped<DesativarContato>();
builder.Services.AddScoped<EditarContato>();
builder.Services.AddScoped<ConsultarContatoAtivo>();
builder.Services.AddScoped<ListarContatosAtivos>();

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

if (app.Configuration.GetValue<bool>("Banco:AplicarMigrations"))
{
    await using var escopo = app.Services.CreateAsyncScope();
    var banco = escopo.ServiceProvider.GetRequiredService<ContatosDbContext>();
    await banco.Database.MigrateAsync();
}

app.MapControllers();
app.Run();
