using HomeBrokerItau.Modules.Rebalanceamento.Domain.Enums;
using HomeBrokerItau.Modules.Rebalanceamento.Domain.Events;
using HomeBrokerItau.Modules.Rebalanceamento.Domain.ValueObjects;
using HomeBrokerItau.Modules.BuildingBlocks.Domain;

namespace HomeBrokerItau.Modules.Rebalanceamento.Domain.Entities;

public class RebalanceamentoPorDesvio : Entity, IAggregateRoot
{
    public long ClienteId { get; private set; }
    public DateTime DataAnalise { get; private set; }
    public DateTime? DataExecucao { get; private set; }
    public StatusRebalanceamento Status { get; private set; }
    public decimal LimiarDesvioPercentual { get; private set; }
    public decimal ValorTotalCarteira { get; private set; }

    private readonly List<DesvioProporcao> _desviosIdentificados = new();
    public IReadOnlyCollection<DesvioProporcao> DesviosIdentificados => _desviosIdentificados.AsReadOnly();

    private readonly List<VendaRebalanceamento> _vendasRealizadas = new();
    public IReadOnlyCollection<VendaRebalanceamento> VendasRealizadas => _vendasRealizadas.AsReadOnly();

    private readonly List<CompraRebalanceamento> _comprasRealizadas = new();
    public IReadOnlyCollection<CompraRebalanceamento> ComprasRealizadas => _comprasRealizadas.AsReadOnly();

    public decimal ValorTotalVendas => _vendasRealizadas.Sum(v => v.ValorVenda);
    public decimal ValorTotalCompras => _comprasRealizadas.Sum(c => c.ValorCompra);
    public decimal ValorIr { get; private set; }

    private RebalanceamentoPorDesvio() { }

    public static RebalanceamentoPorDesvio Criar(long clienteId, DateTime dataAnalise, decimal limiarDesvioPercentual = 5.0m)
    {
        return new RebalanceamentoPorDesvio
        {
            ClienteId = clienteId,
            DataAnalise = dataAnalise,
            LimiarDesvioPercentual = limiarDesvioPercentual,
            Status = StatusRebalanceamento.Pendente,
            ValorIr = 0
        };
    }

    public void RegistrarDesvios(IEnumerable<DesvioProporcao> desvios, decimal valorTotalCarteira)
    {
        _desviosIdentificados.Clear();
        _desviosIdentificados.AddRange(desvios);
        ValorTotalCarteira = valorTotalCarteira;
        SetUpdatedAt();
    }

    public void MarcarSemDesvio()
    {
        Status = StatusRebalanceamento.SemDesvio;
        DataExecucao = DateTime.UtcNow;
        SetUpdatedAt();
    }

    public void IniciarExecucao()
    {
        if (Status != StatusRebalanceamento.Pendente)
            throw new InvalidOperationException("Rebalanceamento deve estar pendente para iniciar execução");

        Status = StatusRebalanceamento.EmExecucao;
        DataExecucao = DateTime.UtcNow;
        SetUpdatedAt();
    }

    public void ExecutarVendas(IEnumerable<AtivoSobreAlocado> ativosSobreAlocados)
    {
        if (Status != StatusRebalanceamento.EmExecucao)
            throw new InvalidOperationException("Rebalanceamento deve estar em execução para realizar vendas");

        foreach (var ativo in ativosSobreAlocados)
        {
            _vendasRealizadas.Add(new VendaRebalanceamento
            {
                Ticker = ativo.Ticker,
                Quantidade = ativo.Quantidade,
                PrecoVenda = ativo.PrecoAtual,
                PrecoMedio = ativo.PrecoMedio
            });
        }

        SetUpdatedAt();
    }

    public void ExecutarCompras(IEnumerable<AtivoSubAlocado> ativosSubAlocados)
    {
        if (Status != StatusRebalanceamento.EmExecucao)
            throw new InvalidOperationException("Rebalanceamento deve estar em execução para realizar compras");

        foreach (var ativo in ativosSubAlocados)
        {
            if (ativo.QuantidadeAComprar > 0)
            {
                _comprasRealizadas.Add(new CompraRebalanceamento
                {
                    Ticker = ativo.Ticker,
                    Quantidade = ativo.QuantidadeAComprar,
                    PrecoCompra = ativo.PrecoAtual
                });
            }
        }

        SetUpdatedAt();
    }

    public void RegistrarIr(decimal valorIr)
    {
        ValorIr = valorIr;
        SetUpdatedAt();
    }

    public void ConcluirRebalanceamento()
    {
        if (Status != StatusRebalanceamento.EmExecucao)
            throw new InvalidOperationException("Rebalanceamento deve estar em execução para ser concluído");

        Status = StatusRebalanceamento.Concluido;
        SetUpdatedAt();

        AddDomainEvent(new RebalanceamentoPorDesvioRealizadoEvent(
            Id,
            ClienteId,
            DataAnalise,
            _desviosIdentificados.Count,
            _desviosIdentificados.Count(d => d.NecessitaRebalanceamento(LimiarDesvioPercentual)),
            _vendasRealizadas.Count,
            _comprasRealizadas.Count,
            ValorTotalVendas,
            ValorTotalCompras,
            ValorIr));
    }

    public void MarcarComErro(string erro)
    {
        Status = StatusRebalanceamento.ComErro;
        SetUpdatedAt();
    }

    public bool PossuiDesviosSignificativos()
    {
        return _desviosIdentificados.Any(d => d.NecessitaRebalanceamento(LimiarDesvioPercentual));
    }

    public int QuantidadeDesviosSignificativos()
    {
        return _desviosIdentificados.Count(d => d.NecessitaRebalanceamento(LimiarDesvioPercentual));
    }
}
