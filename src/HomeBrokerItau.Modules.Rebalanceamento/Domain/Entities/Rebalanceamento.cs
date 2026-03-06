using HomeBrokerItau.Modules.Rebalanceamento.Domain.Enums;
using HomeBrokerItau.Modules.Rebalanceamento.Domain.Events;
using HomeBrokerItau.Modules.Rebalanceamento.Domain.ValueObjects;
using HomeBrokerItau.Shared.Domain;

namespace HomeBrokerItau.Modules.Rebalanceamento.Domain.Entities;

public class RebalanceamentoCesta : Entity, IAggregateRoot
{
    public long CestaAnteriorId { get; private set; }
    public long CestaNovaId { get; private set; }
    public DateTime DataRebalanceamento { get; private set; }
    public StatusRebalanceamento Status { get; private set; }

    private readonly List<OperacaoCliente> _operacoes = new();
    public IReadOnlyCollection<OperacaoCliente> Operacoes => _operacoes.AsReadOnly();

    private RebalanceamentoCesta() { }

    public static RebalanceamentoCesta Criar(long cestaAnteriorId, long cestaNovaId, DateTime dataRebalanceamento)
    {
        return new RebalanceamentoCesta
        {
            CestaAnteriorId = cestaAnteriorId,
            CestaNovaId = cestaNovaId,
            DataRebalanceamento = dataRebalanceamento,
            Status = StatusRebalanceamento.Pendente
        };
    }

    public void IniciarExecucao()
    {
        if (Status != StatusRebalanceamento.Pendente)
            throw new InvalidOperationException("Rebalanceamento deve estar pendente para iniciar execução");

        Status = StatusRebalanceamento.EmExecucao;
        SetUpdatedAt();
    }

    public void RegistrarOperacaoCliente(long clienteId, string nomeCliente, IEnumerable<VendaRebalanceamento> vendas, IEnumerable<CompraRebalanceamento> compras, decimal valorIr)
    {
        var operacao = new OperacaoCliente
        {
            ClienteId = clienteId,
            NomeCliente = nomeCliente,
            Vendas = vendas.ToList(),
            Compras = compras.ToList(),
            ValorIr = valorIr
        };

        _operacoes.Add(operacao);
        SetUpdatedAt();
    }

    public void ConcluirRebalanceamento()
    {
        if (Status != StatusRebalanceamento.EmExecucao)
            throw new InvalidOperationException("Rebalanceamento deve estar em execução para ser concluído");

        Status = StatusRebalanceamento.Concluido;
        SetUpdatedAt();

        AddDomainEvent(new RebalanceamentoRealizadoEvent(
            Id,
            CestaAnteriorId,
            CestaNovaId,
            _operacoes.Count,
            _operacoes.Sum(o => o.Vendas.Count),
            _operacoes.Sum(o => o.Compras.Count),
            _operacoes.Sum(o => o.ValorIr)));
    }

    public void MarcarComErro(string erro)
    {
        Status = StatusRebalanceamento.ComErro;
        SetUpdatedAt();
    }

    public int TotalClientesProcessados => _operacoes.Count;
    public int TotalVendasRealizadas => _operacoes.Sum(o => o.Vendas.Count);
    public int TotalComprasRealizadas => _operacoes.Sum(o => o.Compras.Count);
    public decimal ValorTotalVendas => _operacoes.Sum(o => o.Vendas.Sum(v => v.ValorVenda));
    public decimal ValorTotalCompras => _operacoes.Sum(o => o.Compras.Sum(c => c.ValorCompra));
    public decimal ValorTotalIr => _operacoes.Sum(o => o.ValorIr);
}

public class OperacaoCliente
{
    public long ClienteId { get; set; }
    public string NomeCliente { get; set; } = string.Empty;
    public List<VendaRebalanceamento> Vendas { get; set; } = new();
    public List<CompraRebalanceamento> Compras { get; set; } = new();
    public decimal ValorIr { get; set; }
}

public interface IAggregateRoot { }