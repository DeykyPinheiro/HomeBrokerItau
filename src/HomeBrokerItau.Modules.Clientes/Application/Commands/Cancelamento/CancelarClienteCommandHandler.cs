using HomeBrokerItau.Modules.Clientes.Application.Interfaces;
using HomeBrokerItau.Modules.Clientes.Domain.Exceptions;
using HomeBrokerItau.Shared.Domain;
using MediatR;

namespace HomeBrokerItau.Modules.Clientes.Application.Commands.Cancelamento;

public class CancelarClienteCommandHandler : IRequestHandler<CancelarClienteCommand, Result<Unit>>
{
    private readonly IClienteRepository _clienteRepository;

    public CancelarClienteCommandHandler(IClienteRepository clienteRepository)
    {
        _clienteRepository = clienteRepository;
    }

    public async Task<Result<Unit>> Handle(CancelarClienteCommand request, CancellationToken cancellationToken)
    {
        // RN-007: Buscar cliente
        var cliente = await _clienteRepository.ObterPorIdAsync(request.ClienteId, cancellationToken);
        if (cliente == null)
        {
            return Result<Unit>.Failure(new[] { $"Cliente com ID {request.ClienteId} não encontrado." });
        }

        try
        {
            // RN-007: Cancelar cliente (mantém custódia - RN-008)
            cliente.Cancelar();
            await _clienteRepository.AtualizarAsync(cliente, cancellationToken);

            return Result<Unit>.Success(Unit.Value);
        }
        catch (InvalidOperationException ex)
        {
            return Result<Unit>.Failure(new[] { ex.Message });
        }
    }
}
