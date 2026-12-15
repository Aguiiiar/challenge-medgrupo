# API de contatos

## Executar com SQL Server

Na primeira execução, copie `.env.example` para `.env` e defina `MSSQL_SA_PASSWORD` com uma senha forte. O Docker Compose usa essa senha para o banco local e para a conexão da API.

```sh
docker compose up -d --build --wait
```

Abra o [Swagger UI](http://localhost:8080/swagger/). A API espera o SQL Server ficar disponível e aplica as migrations antes de atender às requisições. Os registros ficam no volume `dados-sqlserver`, que é preservado por `docker compose down`.

## Testes

Com o Docker em execução, rode as três suítes:

```sh
dotnet test Contatos.sln
```

Para executar apenas os testes unitários em memória:

```sh
dotnet test tests/Contatos.UnitTests
```

Para executar apenas a integração entre o EF Core e o SQL Server:

```sh
dotnet test tests/Contatos.IntegrationTests
```

O projeto de integração usa Docker Compose para iniciar um SQL Server 2022 temporário em uma porta livre e o remove ao final da execução. Cada cenário cria seu próprio banco e aplica as migrations do projeto. O primeiro uso baixa a imagem, caso necessário. O Compose de desenvolvimento pode estar ligado ou desligado.

A suíte E2E testa as rotas HTTP com uma API local e um repositório em memória por cenário.

## Migrations

Para conferir as migrations disponíveis no projeto com o SDK do .NET 10:

```sh
dotnet tool restore
dotnet ef migrations list --no-connect --project src/Contatos.Infrastructure --startup-project src/Contatos.Api
```
