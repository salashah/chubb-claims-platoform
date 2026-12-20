using Claims.Application.Interfaces;
using Claims.Domain.Entities;

namespace Claims.Application.Claims.Commands
{
    public class SubmitClaimHandler
    {
        private readonly IClaimRepository _claimRepository;
        private readonly IClaimantRepository _claimantRepository;

        public SubmitClaimHandler(IClaimRepository claimRepository, IClaimantRepository claimantRepository)
        {
            _claimRepository = claimRepository;
            _claimantRepository = claimantRepository;
        }

        public async Task<Guid> HandleAsync(SubmitClaimCommand command, CancellationToken cancellationToken = default)
        {
            var claimant = new Claimant(command.ClaimantName, command.ClaimantEmail, command.MarketCode);

            await _claimantRepository.AddAsync(claimant, cancellationToken);
            var claimNumber = $"CLM-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid():N}"[..21];

            // The frontend sends a date-only value.
            // Treat the incident date as midnight UTC.
            var incidentDateUtc = DateTime.SpecifyKind(
                command.IncidentDate.Date,
                DateTimeKind.Utc);

            var claim = Claim.Create(
                claimNumber,
                claimant.Id,
                command.PolicyNumber,
                command.ClaimType,
                command.Description,
                incidentDateUtc,
                command.EstimatedAmount,
                command.CurrencyCode);

            await _claimRepository.AddAsync(claim, cancellationToken);
            return claim.Id;
        }
    }
}
