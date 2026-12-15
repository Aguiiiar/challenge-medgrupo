using Contatos.Domain.Enums;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Contatos.Api.DTOs;

public class ConversorDeSexo : JsonConverter<Sexo>
{
    public override Sexo Read(ref Utf8JsonReader reader, Type tipo, JsonSerializerOptions opcoes) =>
        (reader.TokenType == JsonTokenType.String ? reader.GetString() : null) switch
        {
            nameof(Sexo.M) => Sexo.M,
            nameof(Sexo.F) => Sexo.F,
            nameof(Sexo.O) => Sexo.O,
            _ => throw new JsonException("Sexo deve ser M, F ou O.")
        };

    public override void Write(Utf8JsonWriter writer, Sexo valor, JsonSerializerOptions opcoes) =>
        writer.WriteStringValue(valor.ToString());
}
