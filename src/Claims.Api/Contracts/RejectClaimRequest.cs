using System.ComponentModel.DataAnnotations;

namespace Claims.Api.Contracts;

public record RejectClaimRequest(
    [Required] Guid OfficerId,
    [Required, StringLength(1000)] string Reason
);
