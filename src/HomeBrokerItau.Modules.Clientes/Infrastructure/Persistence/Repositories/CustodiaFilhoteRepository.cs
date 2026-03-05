using HomeBrokerItau.Modules.Clientes.Application.Interfaces;
using HomeBrokerItau.Modules.Clientes.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HomeBrokerItau.Modules.Clientes.Infrastructure.Persistence.Repositories;

public class CustodiaFilhoteRepository : ICustodiaFilhoteRepository
{
    private readonly ClientesDbContext _context;

    public CustodiaFilhoteRepository(ClientesDbContext context)
    {
        _context = context;
    }

    public async Task<CustodiaFilhote?> ObterPorIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return await _context.CustodiasFilhotes
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<CustodiaFilhote?> ObterPorClienteIdAsync(long clienteId, CancellationToken cancellationToken = default)
    {
        return await _context.CustodiasFilhotes
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.ClienteId == clienteId, cancellationToken);
    }

    public async Task AdicionarAsync(CustodiaFilhote custodiaFilhote, CancellationToken cancellationToken = default)
    {
        await _context.CustodiasFilhotes.AddAsync(custodiaFilhote, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
