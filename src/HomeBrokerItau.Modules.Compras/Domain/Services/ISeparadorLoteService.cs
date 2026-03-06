using HomeBrokerItau.Modules.Compras.Domain.ValueObjects;

namespace HomeBrokerItau.Modules.Compras.Domain.Services;

public interface ISeparadorLoteService
{
    SeparacaoLote Separar(int quantidadeTotal, string ticker);
}
