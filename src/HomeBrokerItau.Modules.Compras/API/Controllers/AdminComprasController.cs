using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Swashbuckle.AspNetCore.Annotations;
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

    [HttpPost("executar")]
    [SwaggerOperation(
        Summary = "Executar compra programada manualmente",
        Description = "Endpoint administrativo para trigger manual do motor de compra programada. " +
                      "Usar apenas para testes e demonstrações. " +
                      "Se dataReferencia não informada, usa data atual.",
        Tags = new[] { "Admin" })]
    [SwaggerResponse(200, "Execução concluída com sucesso", typeof(ExecucaoManualResponseDto))]
    [SwaggerResponse(400, "Dados inválidos")]
    [SwaggerResponse(409, "Já existe execução para a data informada")]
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
            return BadRequest(new { errors = resultado.Errors });
        }

        var response = resultado.Value!;

        // Retornar 409 se já foi executado
        if (response.Status == "JA_EXECUTADO")
        {
            return Conflict(new
            {
                erro = response.Mensagem,
                codigo = "JA_EXECUTADO",
                dataReferencia = response.DataReferencia
            });
        }

        return Ok(response);
    }
}

public record ExecutarCompraManualRequestDto
{
    /// <summary>
    /// Data de referência para execução (opcional). Formato: yyyy-MM-dd
    /// </summary>
    /// <example>2026-03-05</example>
    public DateTime? DataReferencia { get; init; }
}
