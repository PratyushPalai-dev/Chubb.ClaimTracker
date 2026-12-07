using Chubb.ClaimTracker.Business.DTOs.Messaging;
using Chubb.ClaimTracker.Business.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace Chubb.ClaimTracker.Business.Clients
{

        public class MessagingVendorClient : IMessagingVendor
        {
            private readonly HttpClient _httpClient;

            public MessagingVendorClient(HttpClient httpClient)
            {
                _httpClient = httpClient;
            }

            public async Task<MessagingVendorResult> SendAsync(
                MessagingVendorRequest request,
                string idempotencyKey,
                CancellationToken cancellationToken = default)
            {
                using var httpRequest = new HttpRequestMessage(
                    HttpMethod.Post,
                    "messages");

                httpRequest.Headers.Add(
                    "Idempotency-Key",
                    idempotencyKey);

                httpRequest.Content = JsonContent.Create(request);

                using var response = await _httpClient.SendAsync(
                    httpRequest,
                    cancellationToken);

                if (response.StatusCode == HttpStatusCode.Accepted)
                {
                    var result = await response.Content
                        .ReadFromJsonAsync<MessagingVendorResponse>(
                            cancellationToken: cancellationToken);

                    if (string.IsNullOrWhiteSpace(result?.MessageId))
                    {
                        return new MessagingVendorResult
                        {
                            StatusCode = HttpStatusCode.BadGateway,
                            ErrorMessage =
                                "Vendor returned an invalid message ID."
                        };
                    }

                    return new MessagingVendorResult
                    {
                        StatusCode = response.StatusCode,
                        MessageId = result.MessageId
                    };
                }

                TimeSpan? retryAfter = null;

                if (response.Headers.RetryAfter?.Delta is TimeSpan delta)
                {
                    retryAfter = delta;
                }
                else if (response.Headers.RetryAfter?.Date
                         is DateTimeOffset retryDate)
                {
                    retryAfter = retryDate - DateTimeOffset.UtcNow;

                    if (retryAfter < TimeSpan.Zero)
                    {
                        retryAfter = TimeSpan.Zero;
                    }
                }

                return new MessagingVendorResult
                {
                    StatusCode = response.StatusCode,
                    RetryAfter = retryAfter,
                    ErrorMessage =
                        $"Vendor returned HTTP {(int)response.StatusCode}."
                };
            }
        }
    
}
