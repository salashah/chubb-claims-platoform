using Claims.Application.Interfaces;
using Claims.Domain.Entities;
using Claims.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Claims.Infrastructure.Repositories;

public class ClaimantRepository : IClaimantRepository
{
    private readonly ClaimsDbContext _context;

    public ClaimantRepository(ClaimsDbContext context)
    {
        _context = context;
    }

    public async Task<Claimant?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Claimants.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }
    public async Task AddAsync(Claimant claimant, CancellationToken cancellationToken = default)
    {
        await _context.Claimants.AddAsync(claimant, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
