using HomeBrokerItau.Modules.Clientes.Application.DTOs;
using HomeBrokerItau.Modules.Clientes.Application.Interfaces;
using HomeBrokerItau.Modules.Clientes.Domain.Entities;
using HomeBrokerItau.Modules.Clientes.Domain.Enums;
using HomeBrokerItau.Modules.Clientes.Domain.Exceptions;
using HomeBrokerItau.Shared.Domain;
using MediatR;

namespace HomeBrokerItau.Modules.Clientes.Application.Commands.Adesao;

public class RealizarAdesaoCommandHandler : IRequestHandler<RealizarAdesaoCommand, Result<AdesaoResponseDto>>
{
    private readonly IClienteRepository _clienteRepository;
    private readonly IContaGraficaRepository _contaGraficaRepository;
    private readonly ICustodiaFilhoteRepository _custodiaFilhoteRepository;

    public RealizarAdesaoCommandHandler(
        IClienteRepository clienteRepository,
        IContaGraficaRepository contaGraficaRepository,
        ICustodiaFilhoteRepository custodiaFilhoteRepository)
    {
        _clienteRepository = clienteRepository;
        _contaGraficaRepository = contaGraficaRepository;
        _custodiaFilhoteRepository = custodiaFilhoteRepository;
    }

    public async Task<Result<AdesaoResponseDto>> Handle(RealizarAdesaoCommand request, CancellationToken cancellationToken)
    {
        // RN-002: Verificar CPF único
        var cpfLimpo = request.Cpf.Replace(".", "").Replace("-", "");
        if (await _clienteRepository.ExisteCpfAsync(cpfLimpo, cancellationToken))
        {
            return Result<AdesaoResponseDto>.Failure(new[] { $"CPF {request.Cpf} já está cadastrado no sistema." });
        }

        // Criar cliente
        var resultadoCliente = Cliente.Criar(request.Cpf, request.Nome, request.Email, request.ValorAporteMensal);
        if (resultadoCliente.IsFailure)
        {
            return Result<AdesaoResponseDto>.Failure(resultadoCliente.Errors);
        }

        var cliente = resultadoCliente.Value!;

        // Salvar cliente primeiro para obter o ID
        await _clienteRepository.AdicionarAsync(cliente, cancellationToken);

        // RN-004: Criar Conta Gráfica Filhote
        var contaGrafica = ContaGrafica.Criar(cliente.Id);
        await _contaGraficaRepository.AdicionarAsync(contaGrafica, cancellationToken);

        // RN-004: Criar Custódia Filhote
        var custodiaFilhote = CustodiaFilhote.Criar(cliente.Id, contaGrafica.Id);
        await _custodiaFilhoteRepository.AdicionarAsync(custodiaFilhote, cancellationToken);

        // Retornar DTO de resposta
        var response = new AdesaoResponseDto(
            cliente.Id,
            cliente.Nome,
            cliente.Cpf.Valor,
            cliente.Email.Endereco,
            cliente.ValorAporteMensal,
            $"{contaGrafica.NumeroConta}-{contaGrafica.Digito}",
            cliente.DataAdesao,
            cliente.Status.ToString()
        );

        return Result<AdesaoResponseDto>.Success(response);
    }
}
