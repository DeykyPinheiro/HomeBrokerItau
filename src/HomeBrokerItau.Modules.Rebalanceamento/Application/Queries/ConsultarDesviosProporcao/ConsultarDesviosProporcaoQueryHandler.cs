using HomeBrokerItau.Modules.Cestas.Application.Interfaces;
using HomeBrokerItau.Modules.Cestas.Domain.Entities;
using HomeBrokerItau.Modules.Clientes.Application.Interfaces;
using HomeBrokerItau.Modules.Cotacoes.Application.Interfaces;
using ICustodiaFilhoteRepository = HomeBrokerItau.Modules.Custodia.Application.Interfaces.ICustodiaFilhoteRepository;
using CustodiaFilhote = HomeBrokerItau.Modules.Custodia.Domain.Entities.CustodiaFilhote;
using HomeBrokerItau.Modules.Rebalanceamento.Application.DTOs;
using HomeBrokerItau.Modules.Rebalanceamento.Domain.Services;
using HomeBrokerItau.Shared.Domain;
using MediatR;
using Microsoft.Extensions.Logging;

namespace HomeBrokerItau.Modules.Rebalanceamento.Application.Queries.ConsultarDesviosProporcao;

public class ConsultarDesviosProporcaoQueryHandler : IRequestHandler<ConsultarDesviosProporcaoQuery, Result<IReadOnlyCollection<DesvioProporcaoDto>>>
{
    private readonly ICestaRepository _cestaRepository;
    private readonly ICustodiaFilhoteRepository _custodiaFilhoteRepository;
    private readonly ICotacaoRepository _cotacaoRepository;
    private readonly IAnalisadorDesvioProporcaoService _analisadorDesvio;
    private readonly ILogger<ConsultarDesviosProporcaoQueryHandler> _logger;

    public ConsultarDesviosProporcaoQueryHandler(
        ICestaRepository cestaRepository,
        ICustodiaFilhoteRepository custodiaFilhoteRepository,
        ICotacaoRepository cotacaoRepository,
        IAnalisadorDesvioProporcaoService analisadorDesvio,
        ILogger<ConsultarDesviosProporcaoQueryHandler> logger)
    {
        _cestaRepository = cestaRepository;
        _custodiaFilhoteRepository = custodiaFilhoteRepository;
        _cotacaoRepository = cotacaoRepository;
        _analisadorDesvio = analisadorDesvio;
        _logger = logger;
    }

    public async Task<Result<IReadOnlyCollection<DesvioProporcaoDto>>> Handle(ConsultarDesviosProporcaoQuery request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Consultando desvios de proporção para cliente {ClienteId}", request.ClienteId);

        // 1. Buscar cesta ativa
        var cesta = await _cestaRepository.ObterCestaAtivaAsync(cancellationToken);
        if (cesta == null)
            return Result<IReadOnlyCollection<DesvioProporcaoDto>>.Failure("Nenhuma cesta ativa encontrada");

        // 2. Buscar carteira do cliente
        var custodia = await _custodiaFilhoteRepository.ObterPorClienteIdAsync(request.ClienteId, cancellationToken);
        if (custodia == null || !custodia.Any())
            return Result<IReadOnlyCollection<DesvioProporcaoDto>>.Success(Array.Empty<DesvioProporcaoDto>());

        // 3. Buscar cotações
        var cotacoes = await ObterCotacoesAsync(custodia, cancellationToken);

        // 4. Converter para posições
        var posicoes = custodia.Select(c => new PosicaoAtivo
        {
            Ticker = c.Ticker,
            Quantidade = c.Quantidade,
            PrecoMedio = c.PrecoMedio
        }).ToList();

        // 5. Analisar desvios
        var desvios = _analisadorDesvio.AnalisarDesvios(posicoes, cesta, cotacoes);

        // 6. Mapear para DTOs
        var desviosDto = desvios.Select(d => new DesvioProporcaoDto
        {
            Ticker = d.Ticker,
            PercentualAlvo = d.PercentualAlvo,
            PercentualReal = d.PercentualReal,
            DiferencaPercentual = d.DiferencaPercentual,
            ValorAlvo = d.ValorAlvo,
            ValorReal = d.ValorReal,
            NecessitaRebalanceamento = d.NecessitaRebalanceamento(request.LimiarDesvioPercentual),
            Status = d.EstaSobreAlocado ? "SOBRE_ALOCADO" : "SUB_ALOCADO"
        }).ToList();

        _logger.LogInformation(
            "Desvios consultados para cliente {ClienteId}: {Quantidade} desvios encontrados",
            request.ClienteId, desviosDto.Count);

        return Result<IReadOnlyCollection<DesvioProporcaoDto>>.Success(desviosDto);
    }

    private async Task<CotacoesDto> ObterCotacoesAsync(IEnumerable<CustodiaFilhote> custodia, CancellationToken cancellationToken)
    {
        var precos = new Dictionary<string, decimal>();

        foreach (var item in custodia)
        {
            var cotacao = await _cotacaoRepository.ObterUltimaCotacaoPorTickerAsync(item.Ticker, cancellationToken);
            precos[item.Ticker.ToUpper()] = cotacao?.PrecoFechamento ?? 0;
        }

        return new CotacoesDto { Precos = precos };
    }
}
