using HomeBrokerItau.Modules.Clientes.Application.DTOs;
using HomeBrokerItau.Modules.Clientes.Application.Interfaces;
using MediatR;

namespace HomeBrokerItau.Modules.Clientes.Application.Queries.ObterClientePorCpf;

public class ObterClientePorCpfQueryHandler : IRequestHandler<ObterClientePorCpfQuery, ClienteDetalheDto?>
{
    private readonly IClienteRepository _clienteRepository;
    private readonly IContaGraficaRepository _contaGraficaRepository;
    private readonly ICustodiaFilhoteRepository _custodiaFilhoteRepository;

    public ObterClientePorCpfQueryHandler(
        IClienteRepository clienteRepository,
        IContaGraficaRepository contaGraficaRepository,
        ICustodiaFilhoteRepository custodiaFilhoteRepository)
    {
        _clienteRepository = clienteRepository;
        _contaGraficaRepository = contaGraficaRepository;
        _custodiaFilhoteRepository = custodiaFilhoteRepository;
    }

    public async Task<ClienteDetalheDto?> Handle(ObterClientePorCpfQuery request, CancellationToken cancellationToken)
    {
        var cpfLimpo = request.Cpf.Replace(".", "").Replace("-", "");
        var cliente = await _clienteRepository.ObterPorCpfAsync(cpfLimpo, cancellationToken);
        if (cliente == null)
            return null;

        var contaGrafica = await _contaGraficaRepository.ObterPorClienteIdAsync(cliente.Id, cancellationToken);
        var custodia = await _custodiaFilhoteRepository.ObterPorClienteIdAsync(cliente.Id, cancellationToken);

        return new ClienteDetalheDto(
            cliente.Id,
            cliente.Nome,
            cliente.Cpf.Valor,
            cliente.Email.Endereco,
            cliente.ValorAporteMensal,
            cliente.Status.ToString(),
            cliente.DataAdesao,
            cliente.DataCancelamento,
            contaGrafica != null ? new ContaGraficaDto(
                contaGrafica.NumeroConta,
                contaGrafica.Digito,
                contaGrafica.DataAbertura
            ) : null,
            custodia != null ? new CustodiaResumoDto(
                custodia.Saldo,
                0
            ) : null
        );
    }
}
