using HomeBrokerItau.Modules.Custodia.Application.Interfaces;
using HomeBrokerItau.Modules.Custodia.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HomeBrokerItau.Modules.Custodia.Infrastructure.Persistence;

public class CustodiaFilhoteRepository : ICustodiaFilhoteRepository
{
    private readonly DbContext _context;

    public CustodiaFilhoteRepository(DbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyCollection<CustodiaFilhote>> ObterPorClienteIdAsync(long clienteId, CancellationToken cancellationToken = default)
    {
        return await _context.Set<CustodiaFilhote>()
            .AsNoTracking()
            .Where(f => f.CustodiaMasterId == clienteId)
            .ToListAsync(cancellationToken);
    }

    public async Task<CustodiaFilhote?> ObterPorIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<CustodiaFilhote>()
            .AsNoTracking()
            .FirstOrDefaultAsync(f => f.Id == id, cancellationToken);
    }

    public async Task AdicionarAsync(CustodiaFilhote custodiaFilhote, CancellationToken cancellationToken = default)
    {
        await _context.Set<CustodiaFilhote>().AddAsync(custodiaFilhote, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task AtualizarAsync(CustodiaFilhote custodiaFilhote, CancellationToken cancellationToken = default)
    {
        _context.Set<CustodiaFilhote>().Update(custodiaFilhote);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
