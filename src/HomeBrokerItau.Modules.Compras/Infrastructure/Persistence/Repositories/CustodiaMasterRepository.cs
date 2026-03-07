using HomeBrokerItau.Modules.Compras.Domain.Repositories;
using HomeBrokerItau.Modules.Custodia.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HomeBrokerItau.Modules.Compras.Infrastructure.Persistence.Repositories;

public class CustodiaMasterRepository : ICustodiaMasterRepository
{
    private readonly DbContext _context;

    public CustodiaMasterRepository(DbContext context)
    {
        _context = context;
    }

    public async Task<int> ObterSaldoAsync(string ticker, CancellationToken cancellationToken)
    {
        var filhote = await _context.Set<CustodiaFilhote>()
            .AsNoTracking()
            .FirstOrDefaultAsync(f => f.Ticker == ticker, cancellationToken);

        return filhote is null ? 0 : (int)filhote.Quantidade;
    }

    public async Task AtualizarSaldoAsync(string ticker, int quantidade, CancellationToken cancellationToken)
    {
        var filhote = await _context.Set<CustodiaFilhote>()
            .FirstOrDefaultAsync(f => f.Ticker == ticker, cancellationToken);

        if (filhote is not null)
        {
            filhote.AtualizarQuantidade(quantidade, filhote.PrecoMedio);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
