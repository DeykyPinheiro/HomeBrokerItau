using HomeBrokerItau.Modules.Clientes.Application.DTOs;
using BuildingBlocks.Application;
using MediatR;

namespace HomeBrokerItau.Modules.Clientes.Application.Commands.Adesao;

public record RealizarAdesaoCommand(
    string Cpf,
    string Nome,
    string Email,
    decimal ValorAporteMensal
) : IRequest<Result<AdesaoResponseDto>>;
