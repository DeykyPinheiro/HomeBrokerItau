using HomeBrokerItau.Modules.Cotacoes.Application.Interfaces;
using HomeBrokerItau.Modules.Cotacoes.Domain.Entities;
using MediatR;

namespace HomeBrokerItau.Modules.Cotacoes.Application.Queries;

public record ObterCotacaoPorTickerQuery(string Ticker) : IRequest<Cotacao?>;

public class ObterCotacaoPorTickerQueryHandler : IRequestHandler<ObterCotacaoPorTickerQuery, Cotacao?>
{
    private readonly ICotacaoRepository _repository;

    public ObterCotacaoPorTickerQueryHandler(ICotacaoRepository repository)
    {
        _repository = repository;
    }

    public async Task<Cotacao?> Handle(ObterCotacaoPorTickerQuery request, CancellationToken cancellationToken)
    {
        // Busca a última cotação disponível para o ticker
        var ultimasCotacoes = await _repository.ObterUltimasCotacoesAsync(cancellationToken);
        return ultimasCotacoes.FirstOrDefault(c => 
            c.Ticker.Equals(request.Ticker, StringComparison.OrdinalIgnoreCase));
    }
}
