using HomeBrokerItau.Modules.Clientes.Application.Interfaces;
using HomeBrokerItau.Modules.Clientes.Domain.Entities;
using HomeBrokerItau.Modules.Clientes.Domain.Exceptions;
using HomeBrokerItau.Modules.BuildingBlocks.Domain;
using MediatR;

namespace HomeBrokerItau.Modules.Clientes.Application.Commands.AlteracaoValor;

public class AlterarValorAporteCommandHandler : IRequestHandler<AlterarValorAporteCommand, Result<Unit>>
{
    private readonly IClienteRepository _clienteRepository;
    private readonly IHistoricoAporteRepository _historicoAporteRepository;

    public AlterarValorAporteCommandHandler(
        IClienteRepository clienteRepository,
        IHistoricoAporteRepository historicoAporteRepository)
    {
        _clienteRepository = clienteRepository;
        _historicoAporteRepository = historicoAporteRepository;
    }

    public async Task<Result<Unit>> Handle(AlterarValorAporteCommand request, CancellationToken cancellationToken)
    {
        var cliente = await _clienteRepository.ObterPorIdAsync(request.ClienteId, cancellationToken);
        if (cliente == null)
        {
            return Result<Unit>.Failure(new[] { $"Cliente com ID {request.ClienteId} não encontrado." });
        }

        try
        {
            var valorAnterior = cliente.ValorAporteMensal;
            cliente.AlterarValorAporte(request.NovoValorAporte);
            var historico = HistoricoAporte.Criar(cliente.Id, valorAnterior, request.NovoValorAporte);
            await _historicoAporteRepository.AdicionarAsync(historico, cancellationToken);
            await _clienteRepository.AtualizarAsync(cliente, cancellationToken);
            return Result<Unit>.Success(Unit.Value);
        }
        catch (ValorAporteInvalidoException ex)
        {
            return Result<Unit>.Failure(new[] { ex.Message });
        }
    }
}
