using HomeBrokerItau.Modules.Cestas.Contracts.Interfaces;
using HomeBrokerItau.Modules.Cestas.Domain.Entities;
using HomeBrokerItau.Modules.Cestas.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HomeBrokerItau.Modules.Cestas.Infrastructure.Persistence.Repositories;

public class CestaQueryRepository : ICestaQueryRepository
{
    private readonly DbContext _context;
    private readonly DbSet<Cesta> _dbSet;

    public CestaQueryRepository(DbContext context)
    {
        _context = context;
        _dbSet = context.Set<Cesta>();
    }

    public async Task<CestaDto?> GetAtivaAsync(CancellationToken cancellationToken = default)
    {
        var cesta = await _dbSet
            .Include(c => c.Ativos)
            .FirstOrDefaultAsync(c => c.Status == StatusCesta.Ativa, cancellationToken);
        return cesta == null ? null : MapToDto(cesta);
    }

    public async Task<CestaDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        var cesta = await _dbSet
            .Include(c => c.Ativos)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        return cesta == null ? null : MapToDto(cesta);
    }

    public async Task<IReadOnlyList<CestaDto>> ListarHistoricoAsync(CancellationToken cancellationToken = default)
    {
        var cestas = await _dbSet
            .Include(c => c.Ativos)
            .OrderByDescending(c => c.DataCriacao)
            .ToListAsync(cancellationToken);
        return cestas.Select(MapToDto).ToList();
    }

    private static CestaDto MapToDto(Cesta c)
    {
        return new CestaDto
        {
            Id = c.Id,
            Nome = c.Nome,
            Descricao = c.Descricao,
            Ativa = c.Status == StatusCesta.Ativa,
            DataInicioVigencia = c.DataCriacao,
            DataFimVigencia = c.DataDesativacao,
            Ativos = c.Ativos
                .OrderBy(a => a.Ordem)
                .Select(a => new AtivoCestaInfoDto
                {
                    CodigoAtivo = a.Ticker,
                    Percentual = a.PercentualAlocacao
                })
                .ToList()
        };
    }
}
