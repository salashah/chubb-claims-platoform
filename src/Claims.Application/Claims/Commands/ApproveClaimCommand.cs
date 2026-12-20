namespace Claims.Application.Claims.Commands
{
    public record ApproveClaimCommand(
        Guid ClaimId,
        Guid OfficerId,
        decimal ApprovedAmount,
        string Notes);
}
