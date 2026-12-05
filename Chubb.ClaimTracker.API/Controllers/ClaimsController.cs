using Chubb.ClaimTracker.Business.DTOs.Requests;
using Chubb.ClaimTracker.Business.DTOs.Responses;
using Chubb.ClaimTracker.Business.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Chubb.ClaimTracker.API.Controllers
{
    [ApiController]
    [Route("api/claims")]
    public class ClaimsController : ControllerBase
    {
        private readonly IClaimService _claimService;

        public ClaimsController(IClaimService claimService)
        {
            _claimService = claimService;
        }

        // 1. Get claim details
        [HttpGet("{claimId}")]
        [ProducesResponseType(
            typeof(ClaimResponse),
            StatusCodes.Status200OK)]
        [ProducesResponseType(
            StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ClaimResponse>> GetClaim(
            [FromRoute] string claimId,
            CancellationToken cancellationToken)
        {
            var response = await _claimService.GetClaimAsync(
                claimId, cancellationToken);

            return Ok(response);
        }

        // 2. Update claim status
        [HttpPut("{claimId}/status")]
        [ProducesResponseType(
            typeof(ClaimResponse),
            StatusCodes.Status200OK)]
        [ProducesResponseType(
            StatusCodes.Status400BadRequest)]
        [ProducesResponseType(
            StatusCodes.Status404NotFound)]
        [ProducesResponseType(
            StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ClaimResponse>>
            UpdateClaimStatus(
                [FromRoute] string claimId,
                [FromBody] UpdateClaimStatusRequest request,
                [FromHeader(Name = "X-Adjuster-Id")]
                string adjusterId,
                CancellationToken cancellationToken)
        {
            var response =
                await _claimService.UpdateClaimStatusAsync(
                    claimId,
                    request,
                    adjusterId,
                    cancellationToken);

            return Ok(response);
        }

        // 3. Get claim audit history
        [HttpGet("{claimId}/history")]
        [ProducesResponseType(
            typeof(IReadOnlyList<ClaimStatusHistoryResponse>),
            StatusCodes.Status200OK)]
        [ProducesResponseType(
            StatusCodes.Status404NotFound)]
        public async Task<ActionResult<
            IReadOnlyList<ClaimStatusHistoryResponse>>>
            GetClaimHistory(
                [FromRoute] string claimId,
                CancellationToken cancellationToken)
        {
            var response =
                await _claimService.GetClaimHistoryAsync(
                    claimId, cancellationToken);

            return Ok(response);
        }

        // 4. Get claim notifications
        [HttpGet("{claimId}/notifications")]
        [ProducesResponseType(
            typeof(IReadOnlyList<NotificationResponse>),
            StatusCodes.Status200OK)]
        [ProducesResponseType(
            StatusCodes.Status404NotFound)]
        public async Task<ActionResult<
            IReadOnlyList<NotificationResponse>>>
            GetClaimNotifications(
                [FromRoute] string claimId,
                CancellationToken cancellationToken)
        {
            var response =
                await _claimService.GetClaimNotificationsAsync(
                    claimId, cancellationToken);

            return Ok(response);
        }
    }
}
