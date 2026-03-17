using HomeBrokerItau.Modules.Cestas.Application.DTOs;
using HomeBrokerItau.Modules.BuildingBlocks.Domain;
using MediatR;

namespace HomeBrokerItau.Modules.Cestas.Application.Commands.CadastrarCesta;

public record AtivoCestaInput(
    string Ticker,
    decimal Percentual,
    int Ordem
);

public record CadastrarCestaCommand(
    string Nome,
    string Descricao,
    List<AtivoCestaInput> Ativos
) : IRequest<Result<CadastrarCestaResponseDto>>;