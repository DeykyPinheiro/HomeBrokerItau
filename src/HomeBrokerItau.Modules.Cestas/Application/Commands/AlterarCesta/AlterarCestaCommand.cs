using HomeBrokerItau.Modules.Cestas.Application.DTOs;
using HomeBrokerItau.Modules.BuildingBlocks.Application;
using MediatR;

namespace HomeBrokerItau.Modules.Cestas.Application.Commands.AlterarCesta;

public record AtivoCestaInput(
    string Ticker,
    decimal Percentual,
    int Ordem
);

public record AlterarCestaCommand(
    string Nome,
    string Descricao,
    List<AtivoCestaInput> Ativos
) : IRequest<Result<CadastrarCestaResponseDto>>;