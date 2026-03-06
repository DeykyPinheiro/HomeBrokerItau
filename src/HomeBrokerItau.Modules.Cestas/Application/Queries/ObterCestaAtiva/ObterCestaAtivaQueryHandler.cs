using HomeBrokerItau.Modules.Cestas.Application.DTOs;
using HomeBrokerItau.Modules.Cestas.Application.Interfaces;
using MediatR;

namespace HomeBrokerItau.Modules.Cestas.Application.Queries.ObterCestaAtiva;

public class ObterCestaAtivaQueryHandler : IRequestHandler<ObterCestaAtivaQuery, CestaDetalheDto?>
{
    private readonly ICestaRepository _cestaRepository;

    public ObterCestaAtivaQueryHandler(ICestaRepository cestaRepository)
    {
        _cestaRepository = cestaRepository;
    }

    public async Task<CestaDetalheDto?> Handle(ObterCestaAtivaQuery request, CancellationToken cancellationToken)
    {
        var cesta = await _cestaRepository.ObterCestaAtivaAsync(cancellationToken);

        if (cesta == null)
            return null;

        return new CestaDetalheDto(
            cesta.Id,
            cesta.Nome,
            cesta.Descricao,
            cesta.Status.ToString(),
            cesta.DataCriacao,
            cesta.DataDesativacao,
            cesta.Ativos
                .OrderBy(a => a.Ordem)
                .Select(a => new AtivoCestaDto(a.Ticker, a.PercentualAlocacao, a.Ordem))
                .ToList()
        );
    }
}