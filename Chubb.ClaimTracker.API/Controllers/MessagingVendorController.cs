using Chubb.ClaimTracker.Business.DTOs.Messaging;
using Chubb.ClaimTracker.Business.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace Chubb.ClaimTracker.API.Controllers
{
    [ApiController]
    [Route("messages")]
    public class MessagingVendorController : ControllerBase
    {
        private readonly IMessagingVendorStubService
            _messagingVendorStubService;

        private readonly IVendorRateLimiter _vendorRateLimiter;

        public MessagingVendorController(
            IMessagingVendorStubService messagingVendorStubService,
            IVendorRateLimiter vendorRateLimiter)
        {
            _messagingVendorStubService =
                messagingVendorStubService;

            _vendorRateLimiter = vendorRateLimiter;
        }

        [HttpPost]
        public async Task<IActionResult> SendMessage(
            [FromBody] MessagingVendorRequest request,
            [FromHeader(Name = "Idempotency-Key")]
            string idempotencyKey,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(idempotencyKey) ||
                idempotencyKey.Length > 100)
            {
                return BadRequest("Invalid Idempotency-Key.");
            }

            if (string.IsNullOrWhiteSpace(request.Recipient) ||
                string.IsNullOrWhiteSpace(request.Template) ||
                request.Payload.ValueKind == JsonValueKind.Undefined ||
                request.Payload.ValueKind == JsonValueKind.Null)
            {
                return BadRequest("Invalid messaging request.");
            }

            // Check rate limit
            if (!_vendorRateLimiter.TryAcquire(
                out int retryAfterSeconds))
            {
                Response.Headers["Retry-After"] =
                    retryAfterSeconds.ToString();

                return StatusCode(
                    StatusCodes.Status429TooManyRequests,
                    new
                    {
                        message = "Vendor rate limit exceeded."
                    });
            }

            // Simulate vendor response delay
            await Task.Delay(
                Random.Shared.Next(200, 3001),
                cancellationToken);

            var result = await _messagingVendorStubService
    .AcceptMessageAsync(
        idempotencyKey,
        cancellationToken);

            if (result.IsSuccess)
            {
                return Accepted(new MessagingVendorResponse
                {
                    MessageId = result.MessageId!
                });
            }

            return StatusCode(
                (int)result.StatusCode,
                new
                {
                    message = result.ErrorMessage
                });
        }
    }
}

