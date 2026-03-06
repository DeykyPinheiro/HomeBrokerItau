using Microsoft.EntityFrameworkCore;
using HomeBrokerItau.Modules.Compras.Domain.Entities;
using HomeBrokerItau.Modules.Compras.Domain.Enums;
using HomeBrokerItau.Modules.Compras.Domain.Repositories;

namespace HomeBrokerItau.Modules.Compras.Infrastructure.Persistence.Repositories;

public class CompraProgramadaRepository : ICompraProgramadaRepository
{
    private readonly DbContext _context;

    public CompraProgramadaRepository(DbContext context)
    {
        _context = context;
    }

    public async Task<CompraProgramada?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<CompraProgramada>()
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id.GetHashCode(), cancellationToken);
    }

    public async Task<IReadOnlyCollection<CompraProgramada>> ObterTodosAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<CompraProgramada>()
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task AdicionarAsync(CompraProgramada entidade, CancellationToken cancellationToken = default)
    {
        await _context.Set<CompraProgramada>().AddAsync(entidade, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task AtualizarAsync(CompraProgramada entidade, CancellationToken cancellationToken = default)
    {
        _context.Set<CompraProgramada>().Update(entidade);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoverAsync(CompraProgramada entidade, CancellationToken cancellationToken = default)
    {
        _context.Set<CompraProgramada>().Remove(entidade);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> ExisteExecucaoParaDataAsync(DateTime data, CancellationToken cancellationToken = default)
    {
        var dataInicio = data.Date;
        var dataFim = dataInicio.AddDays(1);

        return await _context.Set<CompraProgramada>()
            .AsNoTracking()
            .AnyAsync(c =>
                c.Status == StatusCompra.Executada &&
                c.DataExecucao >= dataInicio &&
                c.DataExecucao < dataFim,
                cancellationToken);
    }

    public async Task RegistrarExecucaoAsync(DateTime data, string correlationId, CancellationToken cancellationToken = default)
    {
        var registro = new CompraProgramadaExecucao
        {
            DataExecucao = data.Date,
            CorrelationId = correlationId,
            ExecutadoEm = DateTime.UtcNow
        };

        await _context.Set<CompraProgramadaExecucao>().AddAsync(registro, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<CompraProgramada>> ObterPendentesPorDataAsync(DateTime data, CancellationToken cancellationToken = default)
    {
        return await _context.Set<CompraProgramada>()
            .AsNoTracking()
            .Where(c =>
                c.Status == StatusCompra.Programada &&
                c.DataProgramada.Date == data.Date)
            .ToListAsync(cancellationToken);
    }
}

public class CompraProgramadaExecucao
{
    public long Id { get; set; }
    public DateTime DataExecucao { get; set; }
    public string CorrelationId { get; set; } = string.Empty;
    public DateTime ExecutadoEm { get; set; }
}
