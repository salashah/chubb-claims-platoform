using System.ComponentModel.DataAnnotations;

namespace Claims.Api.Contracts;

public record AssignClaimRequest([Required] Guid OfficerId);
