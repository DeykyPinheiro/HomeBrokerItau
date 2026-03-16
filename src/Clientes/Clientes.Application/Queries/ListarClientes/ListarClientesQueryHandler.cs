using HomeBrokerItau.Modules.Clientes.Application.DTOs;
using HomeBrokerItau.Modules.Clientes.Application.Interfaces;
using HomeBrokerItau.Modules.Clientes.Domain.Entities;
using MediatR;

namespace HomeBrokerItau.Modules.Clientes.Application.Queries.ListarClientes;

public class ListarClientesQueryHandler : IRequestHandler<ListarClientesQuery, PaginatedList<ClienteDto>>
{
    private readonly IClienteRepository _clienteRepository;

    public ListarClientesQueryHandler(IClienteRepository clienteRepository)
    {
        _clienteRepository = clienteRepository;
    }

    public async Task<PaginatedList<ClienteDto>> Handle(ListarClientesQuery request, CancellationToken cancellationToken)
    {
        IReadOnlyCollection<Cliente> clientes;
        int totalCount;

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            clientes = await _clienteRepository.ListarPorStatusAsync(
                request.Status, request.Page, request.PageSize, cancellationToken);
            totalCount = await _clienteRepository.ContarAsync(cancellationToken);
        }
        else
        {
            clientes = await _clienteRepository.ListarAsync(
                request.Page, request.PageSize, cancellationToken);
            totalCount = await _clienteRepository.ContarAsync(cancellationToken);
        }

        var dtos = clientes.Select(c => new ClienteDto(
            c.Id,
            c.Nome,
            c.Cpf.Valor,
            c.Email.Endereco,
            c.ValorAporteMensal,
            c.Status.ToString(),
            c.DataAdesao
        )).ToList();

        return new PaginatedList<ClienteDto>(dtos, request.Page, request.PageSize, totalCount);
    }
}
