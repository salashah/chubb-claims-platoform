using Claims.Application.Interfaces;
using Claims.Domain.Entities;
using Claims.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Claims.Infrastructure.Repositories;

public class ClaimRepository : IClaimRepository
{
    private readonly ClaimsDbContext _context;
    public ClaimRepository(ClaimsDbContext context)
    {
        _context = context;
    }
    public async Task<Claim?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Claims
            .Include(c => c.Claimant)
            .Include(c => c.StatusHistory)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }
    public async Task<IReadOnlyList<Claim>> GetByClaimantIdAsync(Guid claimantId, CancellationToken cancellationToken = default)
    {
        return await _context.Claims
            .Include(c => c.StatusHistory)
            .Where(c => c.ClaimantId == claimantId)
            .OrderByDescending(c => c.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }
    public async Task<IReadOnlyList<Claim>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Claims
            .Include(c => c.Claimant)
            .Include(c => c.StatusHistory)
            .OrderByDescending(c => c.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }
    public async Task AddAsync(Claim claim, CancellationToken cancellationToken = default)
    {
        await _context.Claims.AddAsync(claim, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(
    Claim claim,
    CancellationToken cancellationToken = default)
    {
        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            foreach (var entry in ex.Entries)
            {
                Console.WriteLine($"Entity: {entry.Metadata.ClrType.Name}");
                Console.WriteLine($"State: {entry.State}");
                Console.WriteLine($"Key: {entry.Property("Id").CurrentValue}");
            }

            throw;
        }
    }

}
