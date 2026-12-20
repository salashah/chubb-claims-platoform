using Claims.Domain.Enums;

namespace Claims.Application.Claims.Commands
{
    public record SubmitClaimCommand(
        string ClaimantName,
        string ClaimantEmail,
        string MarketCode,
        string PolicyNumber,
        ClaimType ClaimType,
        string Description,
        DateTime IncidentDate,
        decimal EstimatedAmount,
        string CurrencyCode
    );
}
