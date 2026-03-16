using HomeBrokerItau.Modules.Clientes.Application.DTOs;
using MediatR;

namespace HomeBrokerItau.Modules.Clientes.Application.Queries.ObterClientePorCpf;

public record ObterClientePorCpfQuery(string Cpf) : IRequest<ClienteDetalheDto?>;
