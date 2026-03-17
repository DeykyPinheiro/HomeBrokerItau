using HomeBrokerItau.Modules.Clientes.Contracts.Interfaces;
using HomeBrokerItau.Modules.Clientes.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HomeBrokerItau.Modules.Clientes.Infrastructure.Persistence.Repositories;

public class ClienteQueryRepository : IClienteQueryRepository
{
    private readonly ClientesDbContext _context;

    public ClienteQueryRepository(ClientesDbContext context)
    {
        _context = context;
    }

    public async Task<ClienteDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        var cliente = await _context.Clientes
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        return cliente == null ? null : MapToDto(cliente);
    }

    public async Task<ClienteDto?> GetByCpfAsync(string cpf, CancellationToken cancellationToken = default)
    {
        var cpfLimpo = cpf.Replace(".", "").Replace("-", "");
        var cliente = await _context.Clientes
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Cpf.Valor == cpfLimpo, cancellationToken);
        return cliente == null ? null : MapToDto(cliente);
    }

    public async Task<bool> ExisteCpfAsync(string cpf, CancellationToken cancellationToken = default)
    {
        var cpfLimpo = cpf.Replace(".", "").Replace("-", "");
        return await _context.Clientes
            .AsNoTracking()
            .AnyAsync(c => c.Cpf.Valor == cpfLimpo, cancellationToken);
    }

    public async Task<IReadOnlyList<ClienteResumoDto>> ListarAtivosAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Clientes
            .AsNoTracking()
            .Where(c => c.Status == Domain.Enums.StatusCliente.Ativo)
            .OrderBy(c => c.Nome)
            .Select(c => new ClienteResumoDto
            {
                Id = c.Id,
                Nome = c.Nome,
                Cpf = c.Cpf.Valor,
                ValorAporteMensal = c.ValorAporteMensal
            })
            .ToListAsync(cancellationToken);
    }

    private static ClienteDto MapToDto(Cliente c)
    {
        return new ClienteDto
        {
            Id = c.Id,
            Cpf = c.Cpf.Valor,
            Nome = c.Nome,
            Email = c.Email.Endereco,
            ValorAporteMensal = c.ValorAporteMensal,
            Status = c.Status.ToString(),
            DataAdesao = c.DataAdesao,
            DataCancelamento = c.DataCancelamento
        };
    }
}
