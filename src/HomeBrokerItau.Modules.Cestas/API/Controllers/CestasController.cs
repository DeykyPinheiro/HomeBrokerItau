using HomeBrokerItau.Modules.Cestas.Application.Commands.AlterarCesta;
using HomeBrokerItau.Modules.Cestas.Application.Commands.CadastrarCesta;
using HomeBrokerItau.Modules.Cestas.Application.DTOs;
using HomeBrokerItau.Modules.Cestas.Application.Queries.ListarCestas;
using HomeBrokerItau.Modules.Cestas.Application.Queries.ObterCestaAtiva;
using HomeBrokerItau.Modules.Cestas.Application.Queries.ObterHistoricoCestas;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HomeBrokerItau.Modules.Cestas.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CestasController : ControllerBase
{
    private readonly IMediator _mediator;

    public CestasController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    [ProducesResponseType(typeof(CadastrarCestaResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Cadastrar([FromBody] CadastrarCestaCommand command)
    {
        var result = await _mediator.Send(command);
        return result.IsSuccess
            ? CreatedAtAction(nameof(ObterAtiva), new { }, result.Value)
            : BadRequest(new { errors = result.Errors });
    }

    [HttpPut("alterar")]
    [ProducesResponseType(typeof(CadastrarCestaResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Alterar([FromBody] AlterarCestaCommand command)
    {
        var result = await _mediator.Send(command);
        return result.IsSuccess
            ? Ok(result.Value)
            : BadRequest(new { errors = result.Errors });
    }

    [HttpGet("ativa")]
    [ProducesResponseType(typeof(CestaDetalheDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObterAtiva()
    {
        var result = await _mediator.Send(new ObterCestaAtivaQuery());
        return result != null ? Ok(result) : NotFound();
    }

    [HttpGet("historico")]
    [ProducesResponseType(typeof(List<CestaDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ObterHistorico()
    {
        var result = await _mediator.Send(new ObterHistoricoCestasQuery());
        return Ok(result);
    }

    [HttpGet]
    [ProducesResponseType(typeof(PaginatedList<CestaDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar([FromQuery] ListarCestasQuery query)
    {
        var result = await _mediator.Send(query);
        return Ok(result);
    }
}