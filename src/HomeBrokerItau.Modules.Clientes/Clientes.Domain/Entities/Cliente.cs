using HomeBrokerItau.Modules.Clientes.Domain.Enums;
using HomeBrokerItau.Modules.Clientes.Domain.Events;
using HomeBrokerItau.Modules.Clientes.Domain.Exceptions;
using HomeBrokerItau.Modules.BuildingBlocks.Domain;
using HomeBrokerItau.Modules.BuildingBlocks.Domain.ValueObjects;

namespace HomeBrokerItau.Modules.Clientes.Domain.Entities;

public class Cliente : Entity, IAggregateRoot
{
    public CPF Cpf { get; private set; } = null!;
    public string Nome { get; private set; } = string.Empty;
    public Email Email { get; private set; } = null!;
    public decimal ValorAporteMensal { get; private set; }
    public StatusCliente Status { get; private set; }
    public DateTime DataAdesao { get; private set; }
    public DateTime? DataCancelamento { get; private set; }

    public ContaGrafica? ContaGrafica { get; private set; }
    public CustodiaFilhote? CustodiaFilhote { get; private set; }
    public ICollection<HistoricoAporte> HistoricoAportes { get; private set; } = new List<HistoricoAporte>();

    private Cliente() { }

    public static Result<Cliente> Criar(string cpf, string nome, string email, decimal valorAporteMensal)
    {
        var erros = new List<string>();

        if (string.IsNullOrWhiteSpace(nome))
            erros.Add("Nome é obrigatório");

        if (string.IsNullOrWhiteSpace(cpf))
            erros.Add("CPF é obrigatório");

        if (string.IsNullOrWhiteSpace(email))
            erros.Add("Email é obrigatório");

        if (valorAporteMensal < 100)
            erros.Add("Valor mínimo de aporte é R$ 100,00");

        if (erros.Any())
            return Result<Cliente>.Failure(erros);

        try
        {
            var cpfVo = new CPF(cpf);
            var emailVo = new Email(email);

            var cliente = new Cliente
            {
                Cpf = cpfVo,
                Nome = nome.Trim(),
                Email = emailVo,
                ValorAporteMensal = valorAporteMensal,
                Status = StatusCliente.Ativo,
                DataAdesao = DateTime.UtcNow
            };

            cliente.AddDomainEvent(new ClienteAdesaoRealizadaEvent(cliente.Id, cliente.Cpf.Valor, cliente.Nome));

            return Result<Cliente>.Success(cliente);
        }
        catch (ArgumentException ex)
        {
            return Result<Cliente>.Failure(new[] { ex.Message });
        }
    }

    public void Cancelar()
    {
        if (Status == StatusCliente.Cancelado)
            throw new InvalidOperationException("Cliente já está cancelado");

        Status = StatusCliente.Cancelado;
        DataCancelamento = DateTime.UtcNow;
        SetUpdatedAt();

        AddDomainEvent(new ClienteCanceladoEvent(Id));
    }

    public void AlterarValorAporte(decimal novoValor)
    {
        if (novoValor < 100)
            throw new ValorAporteInvalidoException("Valor mínimo de aporte é R$ 100,00");

        var valorAnterior = ValorAporteMensal;
        ValorAporteMensal = novoValor;
        SetUpdatedAt();

        AddDomainEvent(new ValorAporteAlteradoEvent(Id, valorAnterior, novoValor));
    }
}
