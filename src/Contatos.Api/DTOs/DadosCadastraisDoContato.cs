using Contatos.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Contatos.Api.DTOs;

public class DadosCadastraisDoContato
{
    [Required]
    public required string Nome { get; init; }
    public required DateOnly DataDeNascimento { get; init; }
    public required Sexo Sexo { get; init; }
}
