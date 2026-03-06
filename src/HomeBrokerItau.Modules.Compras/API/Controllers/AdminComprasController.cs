using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using HomeBrokerItau.Modules.Compras.Application.Commands.ExecutarCompraManual;
using HomeBrokerItau.Modules.Compras.Application.DTOs;

namespace HomeBrokerItau.Modules.Compras.API.Controllers;

[ApiController]
[Route("api/admin/compras")]
[Produces("application/json")]
public class AdminComprasController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<AdminComprasController> _logger;

    public AdminComprasController(IMediator mediator, ILogger<AdminComprasController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Executar compra programada manualmente
    /// </summary>
    /// <param name="request">Dados da execução manual</param>
    /// <param name="cancellationToken">Token de cancelamento</param>
    /// <returns>Resultado da execução</returns>
    [HttpPost("executar")]
    [ProducesResponseType(typeof(ExecucaoManualResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ExecucaoManualResponseDto>> ExecutarCompraManual(
        [FromBody] ExecutarCompraManualRequestDto request,
        CancellationToken cancellationToken)
    {
        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var dataReferencia = request.DataReferencia?.ToString("yyyy-MM-dd") ?? "atual";

        _logger.LogInformation(
            "Endpoint admin chamado - IP: {RemoteIpAddress}, Data: {DataReferencia}",
            ipAddress, dataReferencia);

        var command = new ExecutarCompraManualCommand
        {
            DataReferencia = request.DataReferencia,
            IpOrigem = ipAddress
        };

        var resultado = await _mediator.Send(command, cancellationToken);

        if (resultado.IsFailure)
        {
            _logger.LogWarning("Execução manual falhou: {Error}", resultado.Error);

            return resultado.Error!.Code switch
            {
                "CompraProgramada.JaExecutada" => Conflict(new { Erro = resultado.Error.Message }),
                _ => BadRequest(new { Erro = resultado.Error.Message })
            };
        }

        _logger.LogInformation(
            "Execução manual concluída - Clientes: {TotalClientes}, Valor: {ValorTotal}",
            resultado.Value!.TotalClientes, resultado.Value.ValorTotalConsolidado);

        return Ok(resultado.Value);
    }
}