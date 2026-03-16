using HomeBrokerItau.Modules.Rebalanceamento.Application.Commands.RebalancearPorDesvioProporcao;
using HomeBrokerItau.Modules.Rebalanceamento.Application.Commands.RebalancearPorMudancaCesta;
using HomeBrokerItau.Modules.Rebalanceamento.Application.Queries.ConsultarDesviosProporcao;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HomeBrokerItau.Modules.Rebalanceamento.API.Controllers;

[ApiController]
[Route("api/admin/rebalanceamento")]
public class RebalanceamentoController : ControllerBase
{
    private readonly IMediator _mediator;

    public RebalanceamentoController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("executar")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ExecutarRebalanceamento(
        [FromBody] RebalancearPorDesvioProporcaoCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Errors);
    }

    [HttpPost("por-mudanca-cesta")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RebalancearPorMudancaCesta(
        [FromBody] RebalancearPorMudancaCestaCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Errors);
    }

    [HttpGet("desvios/{clienteId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ConsultarDesvios(
        long clienteId,
        [FromQuery] decimal limiarDesvioPercentual = 5.0m,
        CancellationToken cancellationToken = default)
    {
        var query = new ConsultarDesviosProporcaoQuery
        {
            ClienteId = clienteId,
            LimiarDesvioPercentual = limiarDesvioPercentual
        };
        var result = await _mediator.Send(query, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Errors);
    }
}
