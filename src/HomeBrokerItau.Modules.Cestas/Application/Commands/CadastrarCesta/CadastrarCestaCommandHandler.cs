using HomeBrokerItau.Modules.Cestas.Application.DTOs;
using HomeBrokerItau.Modules.Cestas.Application.Interfaces;
using HomeBrokerItau.Modules.Cestas.Domain.Entities;
using HomeBrokerItau.Modules.BuildingBlocks.Domain;
using MediatR;

namespace HomeBrokerItau.Modules.Cestas.Application.Commands.CadastrarCesta;

public class CadastrarCestaCommandHandler : IRequestHandler<CadastrarCestaCommand, Result<CadastrarCestaResponseDto>>
{
    private readonly ICestaRepository _cestaRepository;

    public CadastrarCestaCommandHandler(ICestaRepository cestaRepository)
    {
        _cestaRepository = cestaRepository;
    }

    public async Task<Result<CadastrarCestaResponseDto>> Handle(CadastrarCestaCommand request, CancellationToken cancellationToken)
    {
        // RN-018: Verificar se já existe cesta ativa
        if (await _cestaRepository.ExisteCestaAtivaAsync(cancellationToken))
        {
            return Result<CadastrarCestaResponseDto>.Failure(
                "Já existe uma cesta ativa. Use o endpoint de alteração para modificar a cesta atual.");
        }

        // Converter input para o formato da entidade
        var ativosInput = request.Ativos
            .Select(a => new Domain.Entities.AtivoCestaInput(a.Ticker, a.Percentual, a.Ordem))
            .ToList();

        // Criar entidade Cesta (validações RN-014 a RN-016 estão no factory method)
        var resultadoCesta = Cesta.Criar(request.Nome, request.Descricao, ativosInput);

        if (resultadoCesta.IsFailure)
        {
            return Result<CadastrarCestaResponseDto>.Failure(resultadoCesta.Errors);
        }

        var cesta = resultadoCesta.Value!;

        // Salvar cesta
        await _cestaRepository.AdicionarAsync(cesta, cancellationToken);

        // Retornar DTO de resposta
        var response = new CadastrarCestaResponseDto(
            cesta.Id,
            cesta.Nome,
            cesta.Status.ToString(),
            cesta.DataCriacao,
            cesta.Ativos.Select(a => new AtivoCestaDto(a.Ticker, a.PercentualAlocacao, a.Ordem)).ToList()
        );

        return Result<CadastrarCestaResponseDto>.Success(response);
    }
}