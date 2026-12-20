
using Claims.Domain.Entities;

namespace Claims.Application.Interfaces
{
    public interface IClaimRepository
    {
        Task<Claim?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Claim>> GetByClaimantIdAsync(
            Guid claimantId,
            CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Claim>> GetAllAsync(
            CancellationToken cancellationToken = default);
        Task AddAsync(
            Claim claim,
            CancellationToken cancellationToken = default);
        Task UpdateAsync(
            Claim claim,
            CancellationToken cancellationToken = default);
    }
}
