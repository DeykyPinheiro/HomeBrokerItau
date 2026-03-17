using HomeBrokerItau.Modules.Clientes.Application.Commands.Adesao;
using HomeBrokerItau.Modules.Clientes.Application.Commands.AlteracaoValor;
using HomeBrokerItau.Modules.Clientes.Application.Commands.Cancelamento;
using HomeBrokerItau.Modules.Clientes.Application.DTOs;
using HomeBrokerItau.Modules.Clientes.Application.Queries.ListarClientes;
using HomeBrokerItau.Modules.Clientes.Application.Queries.ObterClientePorCpf;
using HomeBrokerItau.Modules.Clientes.Application.Queries.ObterClientePorId;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace HomeBrokerItau.Modules.Clientes.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientesController : ControllerBase
{
    private readonly IMediator _mediator;

    public ClientesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("adesao")]
    [ProducesResponseType(typeof(AdesaoResponseDto), 201)]
    [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
    public async Task<IActionResult> RealizarAdesao([FromBody] RealizarAdesaoCommand command)
    {
        var result = await _mediator.Send(command);
        return result.IsSuccess
            ? CreatedAtAction(nameof(ObterPorId), new { id = result.Value!.ClienteId }, result.Value)
            : BadRequest(new { errors = result.Errors });
    }

    [HttpPost("{id}/cancelar")]
    [ProducesResponseType(204)]
    [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
    public async Task<IActionResult> Cancelar(long id)
    {
        var result = await _mediator.Send(new CancelarClienteCommand(id));
        return result.IsSuccess ? NoContent() : BadRequest(new { errors = result.Errors });
    }

    [HttpPut("{id}/valor-aporte")]
    [ProducesResponseType(204)]
    [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
    public async Task<IActionResult> AlterarValorAporte(long id, [FromBody] AlterarValorAporteRequest request)
    {
        var command = new AlterarValorAporteCommand(id, request.NovoValorAporte);
        var result = await _mediator.Send(command);
        return result.IsSuccess ? NoContent() : BadRequest(new { errors = result.Errors });
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ClienteDetalheDto), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> ObterPorId(long id)
    {
        var result = await _mediator.Send(new ObterClientePorIdQuery(id));
        return result != null ? Ok(result) : NotFound();
    }

    [HttpGet("cpf/{cpf}")]
    [ProducesResponseType(typeof(ClienteDetalheDto), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> ObterPorCpf(string cpf)
    {
        var result = await _mediator.Send(new ObterClientePorCpfQuery(cpf));
        return result != null ? Ok(result) : NotFound();
    }

    [HttpGet]
    [ProducesResponseType(typeof(PaginatedList<ClienteDto>), 200)]
    public async Task<IActionResult> Listar([FromQuery] ListarClientesQuery query)
    {
        var result = await _mediator.Send(query);
        return Ok(result);
    }
}

public record AlterarValorAporteRequest(decimal NovoValorAporte);
