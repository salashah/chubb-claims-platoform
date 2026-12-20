using Claims.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Claims.Application.Interfaces
{
    public interface IClaimantRepository
    {
        Task<Claimant?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

        Task AddAsync(
            Claimant claimant,
            CancellationToken cancellationToken = default);
    }
}
