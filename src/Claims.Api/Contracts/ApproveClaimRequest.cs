using System.ComponentModel.DataAnnotations;

namespace Claims.Api.Contracts;

public record ApproveClaimRequest(
    [Required] Guid OfficerId,
    [Range(0.01, double.MaxValue)] decimal ApprovedAmount,
    [Required, StringLength(1000)] string Notes
);
