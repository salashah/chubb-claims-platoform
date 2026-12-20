
using Claims.Application.Interfaces;
using Claims.Domain.Entities;

namespace Claims.Application.Claims.Commands
{
    public class SubmitClaimHandler
    {
        private readonly IClaimRepository _claimRepository;
        private readonly IClaimantRepository _claimantRepository;
        private readonly IClaimEventPublisher _eventPublisher;
        public SubmitClaimHandler(
            IClaimRepository claimRepository,
            IClaimantRepository claimantRepository,
            IClaimEventPublisher eventPublisher)
        {
            _claimRepository = claimRepository;
            _claimantRepository = claimantRepository;
            _eventPublisher = eventPublisher;
        }

        public async Task<Guid> HandleAsync(
            SubmitClaimCommand command,
            CancellationToken cancellationToken = default)
        {
            var claimant = new Claimant(
                command.ClaimantName,
                command.ClaimantEmail,
                command.MarketCode);

            await _claimantRepository.AddAsync(
                claimant, cancellationToken);

            var claimNumber =
                $"CLM-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid():N}"[..21];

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

            await _claimRepository.AddAsync(
                claim, cancellationToken);

            await _eventPublisher.PublishAsync(
                "ClaimSubmitted",
                claim.Id,
                new
                {
                    claim.ClaimNumber,
                    claim.PolicyNumber,
                    claim.ClaimType,
                    claim.EstimatedAmount,
                    claim.CurrencyCode,
                    claim.Status
                },
                cancellationToken);

            return claim.Id;
        }
    }
}
