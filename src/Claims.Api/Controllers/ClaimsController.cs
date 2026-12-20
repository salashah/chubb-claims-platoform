using Claims.Api.Contracts;
using Claims.Application.Claims.Commands;
using Claims.Application.Claims.Queries;
using Microsoft.AspNetCore.Mvc;

namespace Claims.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClaimsController : ControllerBase
{
    private readonly SubmitClaimHandler _submitClaimHandler;
    private readonly GetAllClaimsHandler _getAllClaimsHandler;
    private readonly GetClaimByIdHandler _getClaimByIdHandler;
    private readonly AssignClaimHandler _assignClaimHandler;
    private readonly ApproveClaimHandler _approveClaimHandler;
    private readonly RejectClaimHandler _rejectClaimHandler;

    public ClaimsController(SubmitClaimHandler submitClaimHandler, GetAllClaimsHandler getAllClaimsHandler, 
        GetClaimByIdHandler getClaimByIdHandler, AssignClaimHandler assignClaimHandler, ApproveClaimHandler approveClaimHandler, RejectClaimHandler rejectClaimHandler)
    {
        _submitClaimHandler = submitClaimHandler;
        _getAllClaimsHandler = getAllClaimsHandler;
        _getClaimByIdHandler = getClaimByIdHandler;
        _assignClaimHandler = assignClaimHandler;
        _approveClaimHandler = approveClaimHandler;
        _rejectClaimHandler = rejectClaimHandler;
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> SubmitClaim([FromBody] SubmitClaimRequest request, CancellationToken cancellationToken)
    {
        var command = new SubmitClaimCommand(
            request.ClaimantName,
            request.ClaimantEmail,
            request.MarketCode,
            request.PolicyNumber,
            request.ClaimType,
            request.Description,
            request.IncidentDate,
            request.EstimatedAmount,
            request.CurrencyCode
        );
        var claimId = await _submitClaimHandler.HandleAsync(command, cancellationToken);

        return Created($"/api/claims/{claimId}", new { id = claimId });
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllClaims(CancellationToken cancellationToken)
    {
        var result = await _getAllClaimsHandler.HandleAsync(new GetAllClaimsQuery(), cancellationToken);
        return Ok(result);
    }

    [HttpGet("{claimId:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetClaimById([FromRoute] Guid claimId, CancellationToken cancellationToken)
    {
        var result = await _getClaimByIdHandler.HandleAsync(new GetClaimByIdQuery(claimId), cancellationToken);
        if (result is null) return NotFound(new { message = "Claim not found." });
        return Ok(result);
    }


    [HttpPost("{id:guid}/assign")]
    public async Task<IActionResult> AssignClaim(Guid id, [FromBody] AssignClaimRequest request, CancellationToken cancellationToken)
    {
        try
        {
            await _assignClaimHandler.HandleAsync(new AssignClaimCommand(id, request.OfficerId), cancellationToken);

            return Ok(new
            {
                message = "Claim assigned successfully."
            });
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { message = "Claim not found." });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{id:guid}/approve")]
    public async Task<IActionResult> ApproveClaim(Guid id, [FromBody] ApproveClaimRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var command = new ApproveClaimCommand(
                id,
                request.OfficerId,
                request.ApprovedAmount,
                request.Notes);
            await _approveClaimHandler.Handle(
                command,
                cancellationToken);
            return Ok(new
            {
                message = "Claim approved successfully."
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{id:guid}/reject")]
    public async Task<IActionResult> RejectClaim( Guid id, [FromBody] RejectClaimRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var command = new RejectClaimCommand(
                id,
                request.OfficerId,
                request.Reason);

            await _rejectClaimHandler.Handle(
                command,
                cancellationToken);

            return Ok(new
            {
                message = "Claim rejected successfully."
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

}
