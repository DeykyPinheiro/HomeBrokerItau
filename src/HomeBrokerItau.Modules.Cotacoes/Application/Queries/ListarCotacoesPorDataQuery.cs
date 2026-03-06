using HomeBrokerItau.Modules.Cotacoes.Application.Interfaces;
using HomeBrokerItau.Modules.Cotacoes.Domain.Entities;
using MediatR;

namespace HomeBrokerItau.Modules.Cotacoes.Application.Queries;

public record ListarCotacoesPorDataQuery(DateTime? Data) : IRequest<IEnumerable<Cotacao>>;

public class ListarCotacoesPorDataQueryHandler : IRequestHandler<ListarCotacoesPorDataQuery, IEnumerable<Cotacao>>
{
    private readonly ICotacaoRepository _repository;

    public ListarCotacoesPorDataQueryHandler(ICotacaoRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<Cotacao>> Handle(ListarCotacoesPorDataQuery request, CancellationToken cancellationToken)
    {
        if (request.Data.HasValue)
        {
            return await _repository.ObterPorDataAsync(request.Data.Value, cancellationToken);
        }
        else
        {
            return await _repository.ObterUltimasCotacoesAsync(cancellationToken);
        }
    }
}
