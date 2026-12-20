using System;
using System.Collections.Generic;
using System.Text;

namespace Claims.Application.Claims.Commands
{
    public record RejectClaimCommand(
    Guid ClaimId,
    Guid OfficerId,
    string Reason);
}
