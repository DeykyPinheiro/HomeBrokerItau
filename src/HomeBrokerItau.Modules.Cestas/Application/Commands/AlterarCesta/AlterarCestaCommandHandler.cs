using HomeBrokerItau.Modules.Cestas.Application.DTOs;
using HomeBrokerItau.Modules.Cestas.Application.Interfaces;
using HomeBrokerItau.Modules.Cestas.Domain.Entities;
using HomeBrokerItau.Modules.Cestas.Domain.Events;
using HomeBrokerItau.Modules.BuildingBlocks.Application;
using MediatR;
using Microsoft.Extensions.Logging;

namespace HomeBrokerItau.Modules.Cestas.Application.Commands.AlterarCesta;

public class AlterarCestaCommandHandler : IRequestHandler<AlterarCestaCommand, Result<CadastrarCestaResponseDto>>
{
    private readonly ICestaRepository _cestaRepository;
    private readonly IMediator _mediator;
    private readonly ILogger<AlterarCestaCommandHandler> _logger;

    public AlterarCestaCommandHandler(
        ICestaRepository cestaRepository,
        IMediator mediator,
        ILogger<AlterarCestaCommandHandler> logger)
    {
        _cestaRepository = cestaRepository;
        _mediator = mediator;
        _logger = logger;
    }

    public async Task<Result<CadastrarCestaResponseDto>> Handle(AlterarCestaCommand request, CancellationToken cancellationToken)
    {
        // 1. Buscar cesta ativa atual
        var cestaAtivaAtual = await _cestaRepository.ObterCestaAtivaAsync(cancellationToken);

        if (cestaAtivaAtual == null)
        {
            return Result<CadastrarCestaResponseDto>.Failure(
                "Não existe cesta ativa para alterar. Use o endpoint de cadastro para criar uma nova cesta.");
        }

        // 2. Validar regras RN-014 a RN-016 nos novos ativos
        var ativosInput = request.Ativos
            .Select(a => new Domain.Entities.AtivoCestaInput(a.Ticker, a.Percentual, a.Ordem))
            .ToList();

        // Criar nova cesta (validações estão no factory method)
        var resultadoNovaCesta = Cesta.Criar(request.Nome, request.Descricao, ativosInput);

        if (resultadoNovaCesta.IsFailure)
        {
            return Result<CadastrarCestaResponseDto>.Failure(resultadoNovaCesta.Errors);
        }

        var novaCesta = resultadoNovaCesta.Value!;

        // 3. Executar operação de alteração
        // RN-017: Desativar cesta atual e criar nova
        var cestaAnteriorId = cestaAtivaAtual.Id;

        cestaAtivaAtual.Desativar();
        await _cestaRepository.AtualizarAsync(cestaAtivaAtual, cancellationToken);

        await _cestaRepository.AdicionarAsync(novaCesta, cancellationToken);

        // RN-019: Publicar evento de cesta alterada
        // O rebalanceamento será disparado automaticamente pelo handler do evento
        novaCesta.AddDomainEvent(new CestaAlteradaEvent(cestaAnteriorId, novaCesta.Id));

        _logger.LogInformation(
            "Cesta alterada com sucesso. Anterior: {CestaAnteriorId}, Nova: {CestaNovaId}. Rebalanceamento será processado via evento.",
            cestaAnteriorId, novaCesta.Id);

        // Retornar DTO de resposta
        var response = new CadastrarCestaResponseDto(
            novaCesta.Id,
            novaCesta.Nome,
            novaCesta.Status.ToString(),
            novaCesta.DataCriacao,
            novaCesta.Ativos.Select(a => new AtivoCestaDto(a.Ticker, a.PercentualAlocacao, a.Ordem)).ToList()
        );

        return Result<CadastrarCestaResponseDto>.Success(response);
    }
}