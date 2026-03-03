using HomeBrokerItau.Modules.Cotacoes.Domain.Entities;

namespace HomeBrokerItau.Modules.Cotacoes.Application.Interfaces;

public interface ICotahistParser
{
    IAsyncEnumerable<Cotacao> ParseAsync(string filePath, CancellationToken ct = default);
    Cotacao? ParseLinha(string linha); // para testes unitários, retorna null se linha for inválida/filtrada
}
