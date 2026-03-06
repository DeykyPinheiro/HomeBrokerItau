using HomeBrokerItau.Modules.Cestas.Domain.Entities;
using HomeBrokerItau.Modules.Custodia.Domain.Entities;
using HomeBrokerItau.Modules.Rebalanceamento.Domain.ValueObjects;

namespace HomeBrokerItau.Modules.Rebalanceamento.Domain.Services;

public interface IAnalisadorDesvioProporcaoService
{
    IEnumerable<DesvioProporcao> AnalisarDesvios(IEnumerable<PosicaoAtivo> carteira, Cesta cesta, CotacoesDto cotacoes);
    bool NecessitaRebalanceamento(IEnumerable<DesvioProporcao> desvios, decimal limiarPercentual);
    IEnumerable<AtivoSobreAlocado> IdentificarSobreAlocados(IEnumerable<DesvioProporcao> desvios, IEnumerable<CustodiaFilhote> custodia);
    IEnumerable<AtivoSubAlocado> IdentificarSubAlocados(IEnumerable<DesvioProporcao> desvios, decimal valorDisponivel, CotacoesDto cotacoes);
}
