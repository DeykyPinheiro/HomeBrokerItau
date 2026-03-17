using HomeBrokerItau.Modules.Clientes.Application.Interfaces;
using HomeBrokerItau.Modules.Clientes.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HomeBrokerItau.Modules.Clientes.Infrastructure.Persistence.Repositories;

public class HistoricoAporteRepository : IHistoricoAporteRepository
{
    private readonly ClientesDbContext _context;

    public HistoricoAporteRepository(ClientesDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyCollection<HistoricoAporte>> ObterPorClienteIdAsync(long clienteId, CancellationToken cancellationToken = default)
    {
        return await _context.HistoricoAportes
            .AsNoTracking()
            .Where(h => h.ClienteId == clienteId)
            .OrderByDescending(h => h.DataAlteracao)
            .ToListAsync(cancellationToken);
    }

    public async Task AdicionarAsync(HistoricoAporte historicoAporte, CancellationToken cancellationToken = default)
    {
        await _context.HistoricoAportes.AddAsync(historicoAporte, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
