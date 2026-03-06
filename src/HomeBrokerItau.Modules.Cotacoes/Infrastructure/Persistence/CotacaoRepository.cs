using HomeBrokerItau.Modules.Cotacoes.Application.Interfaces;
using HomeBrokerItau.Modules.Cotacoes.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HomeBrokerItau.Modules.Cotacoes.Infrastructure.Persistence;

public class CotacaoRepository : ICotacaoRepository
{
    private readonly DbContext _context;
    private readonly DbSet<Cotacao> _dbSet;

    public CotacaoRepository(DbContext context)
    {
        _context = context;
        _dbSet = context.Set<Cotacao>();
    }

    public async Task SalvarAsync(Cotacao cotacao, CancellationToken ct = default)
    {
        await _dbSet.AddAsync(cotacao, ct);
        await _context.SaveChangesAsync(ct);
    }

    public async Task SalvarLoteAsync(IEnumerable<Cotacao> cotacoes, CancellationToken ct = default)
    {
        await _dbSet.AddRangeAsync(cotacoes, ct);
        await _context.SaveChangesAsync(ct);
    }

    public async Task<Cotacao?> ObterPorTickerEDataAsync(string ticker, DateTime data, CancellationToken ct = default)
    {
        return await _dbSet
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Ticker == ticker && c.DataPregao.Date == data.Date, ct);
    }

    public async Task<IEnumerable<Cotacao>> ObterPorDataAsync(DateTime data, CancellationToken ct = default)
    {
        return await _dbSet
            .AsNoTracking()
            .Where(c => c.DataPregao.Date == data.Date)
            .OrderBy(c => c.Ticker)
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<Cotacao>> ObterUltimasCotacoesAsync(CancellationToken ct = default)
    {
        var ultimaData = await _dbSet
            .AsNoTracking()
            .MaxAsync(c => (DateTime?)c.DataPregao, ct);

        if (ultimaData == null)
            return Enumerable.Empty<Cotacao>();

        return await _dbSet
            .AsNoTracking()
            .Where(c => c.DataPregao.Date == ultimaData.Value.Date)
            .OrderBy(c => c.Ticker)
            .ToListAsync(ct);
    }

    public async Task<Cotacao?> ObterUltimaCotacaoPorTickerAsync(string ticker, CancellationToken ct = default)
    {
        return await _dbSet
            .AsNoTracking()
            .Where(c => c.Ticker == ticker)
            .OrderByDescending(c => c.DataPregao)
            .FirstOrDefaultAsync(ct);
    }
}
