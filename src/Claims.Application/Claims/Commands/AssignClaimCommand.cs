namespace Claims.Application.Claims.Commands;

public record AssignClaimCommand(Guid ClaimId, Guid OfficerId);