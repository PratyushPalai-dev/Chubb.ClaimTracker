using Chubb.ClaimTracker.Business.DTOs.Responses;
using Chubb.ClaimTracker.Business.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Chubb.ClaimTracker.API.Controllers
{
    [ApiController]
    [Route("api/customer/claims")]
    public class CustomerClaimsController : ControllerBase
    {
        private readonly IClaimService _claimService;

        public CustomerClaimsController(
            IClaimService claimService)
        {
            _claimService = claimService;
        }

        [HttpGet("{claimId}")]
        [ResponseCache(
            NoStore = true,
            Location = ResponseCacheLocation.None)]
        [ProducesResponseType(
            typeof(CustomerClaimResponse),
            StatusCodes.Status200OK)]
        [ProducesResponseType(
            StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CustomerClaimResponse>>
            GetCustomerClaim(
                [FromRoute] string claimId,
                CancellationToken cancellationToken)
        {
            var response =
                await _claimService.GetCustomerClaimAsync(
                    claimId,
                    cancellationToken);

            return Ok(response);
        }
    }
}
