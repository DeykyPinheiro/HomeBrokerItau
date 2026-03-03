using HomeBrokerItau.Modules.Clientes.Domain.Enums;
using HomeBrokerItau.Shared.Domain;
using HomeBrokerItau.Shared.ValueObjects;

namespace HomeBrokerItau.Modules.Clientes.Domain.Entities;

public class Cliente : Entity
{
    public CPF Cpf { get; private set; } = null!;
    public string Nome { get; private set; } = string.Empty;
    public Email Email { get; private set; } = null!;
    public decimal ValorAporteMensal { get; private set; }
    public int DiaVencimentoAporte { get; private set; }
    public long CestaId { get; private set; }
    public StatusCliente Status { get; private set; }
    public DateTime DataAdesao { get; private set; }
    public DateTime? DataCancelamento { get; private set; }

    private Cliente() { }

    public Cliente(CPF cpf, string nome, Email email, decimal valorAporteMensal,
        int diaVencimentoAporte, long cestaId)
    {
        Cpf = cpf;
        Nome = nome;
        Email = email;
        ValorAporteMensal = valorAporteMensal;
        DiaVencimentoAporte = diaVencimentoAporte;
        CestaId = cestaId;
        Status = StatusCliente.Ativo;
        DataAdesao = DateTime.UtcNow;
    }

    public void Cancelar()
    {
        Status = StatusCliente.Cancelado;
        DataCancelamento = DateTime.UtcNow;
        SetUpdatedAt();
    }

    public void Suspender()
    {
        Status = StatusCliente.Suspenso;
        SetUpdatedAt();
    }

    public void Ativar()
    {
        Status = StatusCliente.Ativo;
        SetUpdatedAt();
    }
}
