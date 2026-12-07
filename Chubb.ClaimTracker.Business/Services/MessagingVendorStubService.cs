using Chubb.ClaimTracker.Business.DTOs.Messaging;
using Chubb.ClaimTracker.Business.Interfaces;
using Chubb.ClaimTracker.DataAccess.Entities;
using Chubb.ClaimTracker.DataAccess.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Chubb.ClaimTracker.Business.Services
{
    public class MessagingVendorStubService
       : IMessagingVendorStubService
    {
        private readonly IUnitOfWork _unitOfWork;

        private static readonly SemaphoreSlim _semaphore
            = new SemaphoreSlim(1, 1);

        public MessagingVendorStubService(
            IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<MessagingVendorResult>
            AcceptMessageAsync(
                string idempotencyKey,
                CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);

            try
            {
                var currentTime = DateTime.UtcNow;

                var existingReceipt =
                    await _unitOfWork.VendorMessageReceipts
                        .GetByIdempotencyKeyAsync(
                            idempotencyKey,
                            cancellationToken);

                // Return previously accepted message
                if (existingReceipt != null &&
                    existingReceipt.ExpiresAt > currentTime)
                {
                    return new MessagingVendorResult
                    {
                        StatusCode = HttpStatusCode.Accepted,
                        MessageId = existingReceipt.MessageId
                    };
                }

                // Simulate 20% failure for new acceptance
                if (Random.Shared.Next(1, 6) == 1)
                {
                    return new MessagingVendorResult
                    {
                        StatusCode =
                            HttpStatusCode.ServiceUnavailable,

                        ErrorMessage =
                            "Messaging vendor is temporarily unavailable."
                    };
                }

                var messageId = Guid.NewGuid().ToString();

                if (existingReceipt == null)
                {
                    var receipt = new VendorMessageReceipt
                    {
                        IdempotencyKey = idempotencyKey,
                        MessageId = messageId,
                        CreatedAt = currentTime,
                        ExpiresAt = currentTime.AddHours(24)
                    };

                    _unitOfWork.VendorMessageReceipts.Add(receipt);
                }
                else
                {
                    existingReceipt.MessageId = messageId;
                    existingReceipt.CreatedAt = currentTime;
                    existingReceipt.ExpiresAt =
                        currentTime.AddHours(24);
                }

                await _unitOfWork.SaveChangesAsync(
                    cancellationToken);

                return new MessagingVendorResult
                {
                    StatusCode = HttpStatusCode.Accepted,
                    MessageId = messageId
                };
            }
            finally
            {
                _semaphore.Release();
            }
        }
    }
}
