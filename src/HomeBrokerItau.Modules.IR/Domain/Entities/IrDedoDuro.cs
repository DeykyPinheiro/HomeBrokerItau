using HomeBrokerItau.Modules.IR.Domain.Enums;
using HomeBrokerItau.Modules.BuildingBlocks.Domain;

namespace HomeBrokerItau.Modules.IR.Domain.Entities;

public class IrDedoDuro : Entity
{
    public long DistribuicaoCompraId { get; private set; }
    public long ClienteId { get; private set; }
    public decimal ValorBase { get; private set; }
    public decimal Aliquota { get; private set; }
    public decimal ValorIr { get; private set; }
    public DateTime? DataPublicacaoKafka { get; private set; }
    public StatusPublicacaoIr StatusPublicacao { get; private set; }

    private IrDedoDuro() { }

    public IrDedoDuro(long distribuicaoCompraId, long clienteId, decimal valorBase,
        decimal aliquota, decimal valorIr)
    {
        DistribuicaoCompraId = distribuicaoCompraId;
        ClienteId = clienteId;
        ValorBase = valorBase;
        Aliquota = aliquota;
        ValorIr = valorIr;
        StatusPublicacao = StatusPublicacaoIr.Pendente;
    }

    public void MarcarComoPublicado()
    {
        StatusPublicacao = StatusPublicacaoIr.Publicado;
        DataPublicacaoKafka = DateTime.UtcNow;
        SetUpdatedAt();
    }

    public void MarcarComoErro()
    {
        StatusPublicacao = StatusPublicacaoIr.Erro;
        SetUpdatedAt();
    }
}
