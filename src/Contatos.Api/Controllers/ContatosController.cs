using Contatos.Api.DTOs;
using Contatos.Application.Contatos;
using Microsoft.AspNetCore.Mvc;

namespace Contatos.Api.Controllers;

[ApiController]
[Route("api/contatos")]
public class ContatosController(
    CriarContato criarContato,
    AtivarContato ativarContato,
    DesativarContato desativarContato,
    ExcluirContato excluirContato,
    EditarContato editarContato,
    ListarContatosAtivos listarAtivos,
    ConsultarContatoAtivo consultarAtivo) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Listar contatos ativos")]
    [ProducesResponseType<IReadOnlyList<DadosDoContato>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<DadosDoContato>>> Listar(CancellationToken cancellationToken)
    {
        return Ok(await listarAtivos.ExecutarAsync(cancellationToken));
    }

    [HttpGet("{id:guid}")]
    [EndpointSummary("Consultar contato ativo por ID")]
    [ProducesResponseType<DadosDoContato>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DadosDoContato>> Consultar(Guid id, CancellationToken cancellationToken)
    {
        var contato = await consultarAtivo.ExecutarAsync(id, cancellationToken);
        return contato is null ? NotFound() : Ok(contato);
    }

    [HttpDelete("{id:guid}")]
    [EndpointSummary("Excluir contato definitivamente")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Excluir(Guid id, CancellationToken cancellationToken)
    {
        var excluido = await excluirContato.ExecutarAsync(id, cancellationToken);
        return excluido ? NoContent() : NotFound();
    }

    [HttpPatch("{id:guid}/ativar")]
    [EndpointSummary("Ativar contato")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Ativar(Guid id, CancellationToken cancellationToken)
    {
        var encontrado = await ativarContato.ExecutarAsync(id, cancellationToken);
        return encontrado ? NoContent() : NotFound();
    }

    [HttpPatch("{id:guid}/desativar")]
    [EndpointSummary("Desativar contato")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Desativar(Guid id, CancellationToken cancellationToken)
    {
        var encontrado = await desativarContato.ExecutarAsync(id, cancellationToken);
        return encontrado ? NoContent() : NotFound();
    }

    [HttpPut("{id:guid}")]
    [EndpointSummary("Editar dados de contato ativo")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Editar(Guid id, DadosCadastraisDoContato pedido, CancellationToken cancellationToken)
    {
        try
        {
            var atualizado = await editarContato.ExecutarAsync(
                id, pedido.Nome, pedido.DataDeNascimento, pedido.Sexo, cancellationToken);

            return atualizado ? NoContent() : NotFound();
        }
        catch (ArgumentOutOfRangeException erro) when (erro.ParamName == "nascimento")
        {
            return NascimentoInvalido(erro);
        }
    }

    private ActionResult NascimentoInvalido(ArgumentOutOfRangeException erro)
    {
        ModelState.AddModelError("dataDeNascimento", erro.Message.Split(Environment.NewLine)[0]);
        return ValidationProblem(ModelState);
    }

    [HttpPost]
    [EndpointSummary("Criar contato")]
    [ProducesResponseType<DadosDoContato>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<DadosDoContato>> Criar(
        DadosCadastraisDoContato pedido, CancellationToken cancellationToken)
    {
        try
        {
            var contato = await criarContato.ExecutarAsync(
                pedido.Nome, pedido.DataDeNascimento, pedido.Sexo, cancellationToken);

            return StatusCode(StatusCodes.Status201Created, contato);
        }
        catch (ArgumentOutOfRangeException erro) when (erro.ParamName == "nascimento")
        {
            return NascimentoInvalido(erro);
        }
    }
}
