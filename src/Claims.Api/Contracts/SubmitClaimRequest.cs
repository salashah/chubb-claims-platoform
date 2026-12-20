using System.ComponentModel.DataAnnotations;
using Claims.Domain.Enums;

namespace Claims.Api.Contracts;

public record SubmitClaimRequest(
    [Required, StringLength(150)] string ClaimantName,
    [Required, EmailAddress] string ClaimantEmail,
    [Required, StringLength(2, MinimumLength = 2)] string MarketCode,
    [Required] string PolicyNumber,
    ClaimType ClaimType,
    [Required, StringLength(2000)] string Description,
    DateTime IncidentDate,
    decimal EstimatedAmount,
    [Required, StringLength(3, MinimumLength = 3)] string CurrencyCode
);
