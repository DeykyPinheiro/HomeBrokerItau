using HomeBrokerItau.Modules.Cestas.Application.Interfaces;
using HomeBrokerItau.Modules.Cestas.Domain.Entities;
using HomeBrokerItau.Modules.Cestas.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HomeBrokerItau.Modules.Cestas.Infrastructure.Persistence.Repositories;

public class CestaRepository : ICestaRepository
{
    private readonly DbContext _context;
    private readonly DbSet<Cesta> _dbSet;

    public CestaRepository(DbContext context)
    {
        _context = context;
        _dbSet = context.Set<Cesta>();
    }

    public async Task<Cesta?> ObterPorIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(c => c.Ativos)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<Cesta?> ObterCestaAtivaAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(c => c.Ativos)
            .FirstOrDefaultAsync(c => c.Status == StatusCesta.Ativa, cancellationToken);
    }

    public async Task<IEnumerable<Cesta>> ListarTodasAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(c => c.Ativos)
            .OrderByDescending(c => c.DataCriacao)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Cesta>> ListarPorStatusAsync(StatusCesta status, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(c => c.Ativos)
            .Where(c => c.Status == status)
            .OrderByDescending(c => c.DataCriacao)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExisteCestaAtivaAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet.AnyAsync(c => c.Status == StatusCesta.Ativa, cancellationToken);
    }

    public async Task AdicionarAsync(Cesta cesta, CancellationToken cancellationToken = default)
    {
        await _dbSet.AddAsync(cesta, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task AtualizarAsync(Cesta cesta, CancellationToken cancellationToken = default)
    {
        _dbSet.Update(cesta);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<(IEnumerable<Cesta> Items, int TotalCount)> ListarPaginadoAsync(
        int pageNumber,
        int pageSize,
        StatusCesta? status = null,
        string? nome = null,
        DateTime? dataCriacaoInicio = null,
        DateTime? dataCriacaoFim = null,
        CancellationToken cancellationToken = default)
    {
        var query = _dbSet.Include(c => c.Ativos).AsQueryable();

        if (status.HasValue)
        {
            query = query.Where(c => c.Status == status.Value);
        }

        if (!string.IsNullOrWhiteSpace(nome))
        {
            query = query.Where(c => c.Nome.Contains(nome));
        }

        if (dataCriacaoInicio.HasValue)
        {
            query = query.Where(c => c.DataCriacao >= dataCriacaoInicio.Value);
        }

        if (dataCriacaoFim.HasValue)
        {
            query = query.Where(c => c.DataCriacao <= dataCriacaoFim.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(c => c.DataCriacao)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }
}