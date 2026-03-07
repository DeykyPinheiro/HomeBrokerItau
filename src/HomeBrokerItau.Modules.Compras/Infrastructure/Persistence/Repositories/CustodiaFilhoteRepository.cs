using HomeBrokerItau.Modules.Compras.Domain.Repositories;
using HomeBrokerItau.Modules.Custodia.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HomeBrokerItau.Modules.Compras.Infrastructure.Persistence.Repositories;

public class CustodiaFilhoteRepository : ICustodiaFilhoteRepository
{
    private readonly DbContext _context;

    public CustodiaFilhoteRepository(DbContext context)
    {
        _context = context;
    }

    public async Task<CustodiaFilhote?> ObterPorClienteETickerAsync(long clienteId, string ticker, CancellationToken cancellationToken)
    {
        return await _context.Set<CustodiaFilhote>()
            .AsNoTracking()
            .FirstOrDefaultAsync(f => f.CustodiaMasterId == clienteId && f.Ticker == ticker, cancellationToken);
    }

    public async Task AtualizarAsync(CustodiaFilhote custodia, CancellationToken cancellationToken)
    {
        _context.Set<CustodiaFilhote>().Update(custodia);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task AdicionarAsync(CustodiaFilhote custodia, CancellationToken cancellationToken)
    {
        await _context.Set<CustodiaFilhote>().AddAsync(custodia, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
