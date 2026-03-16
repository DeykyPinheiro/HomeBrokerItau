using HomeBrokerItau.Modules.Cotacoes.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HomeBrokerItau.Modules.Cotacoes.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CotacoesController : ControllerBase
{
    private readonly IMediator _mediator;

    public CotacoesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("{ticker}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObterPorTicker(string ticker, CancellationToken cancellationToken)
    {
        var query = new ObterCotacaoPorTickerQuery(ticker);
        var cotacao = await _mediator.Send(query, cancellationToken);

        return cotacao is null
            ? NotFound(new { message = $"Cotação não encontrada para o ticker: {ticker}" })
            : Ok(cotacao);
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListarPorData([FromQuery] DateTime? data, CancellationToken cancellationToken)
    {
        var query = new ListarCotacoesPorDataQuery(data);
        var cotacoes = await _mediator.Send(query, cancellationToken);
        return Ok(cotacoes);
    }
}
