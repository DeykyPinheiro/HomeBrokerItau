using HomeBrokerItau.Modules.Clientes.Application.Interfaces;
using HomeBrokerItau.Modules.Clientes.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HomeBrokerItau.Modules.Clientes.Infrastructure.Persistence.Repositories;

public class ContaGraficaRepository : IContaGraficaRepository
{
    private readonly ClientesDbContext _context;

    public ContaGraficaRepository(ClientesDbContext context)
    {
        _context = context;
    }

    public async Task<ContaGrafica?> ObterPorIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return await _context.ContasGraficas
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<ContaGrafica?> ObterPorClienteIdAsync(long clienteId, CancellationToken cancellationToken = default)
    {
        return await _context.ContasGraficas
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.ClienteId == clienteId, cancellationToken);
    }

    public async Task AdicionarAsync(ContaGrafica contaGrafica, CancellationToken cancellationToken = default)
    {
        await _context.ContasGraficas.AddAsync(contaGrafica, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
