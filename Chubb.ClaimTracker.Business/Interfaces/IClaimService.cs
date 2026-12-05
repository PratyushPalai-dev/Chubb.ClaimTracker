using Chubb.ClaimTracker.Business.DTOs.Requests;
using Chubb.ClaimTracker.Business.DTOs.Responses;

namespace Chubb.ClaimTracker.Business.Interfaces
{
    public interface IClaimService
    {
        Task<ClaimResponse> GetClaimAsync(
            string claimId,
            CancellationToken cancellationToken = default);

        Task<ClaimResponse> UpdateClaimStatusAsync(
            string claimId,
            UpdateClaimStatusRequest request,
            string adjusterId,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<ClaimStatusHistoryResponse>>
            GetClaimHistoryAsync(
                string claimId,
                CancellationToken cancellationToken = default);

        Task<IReadOnlyList<NotificationResponse>>
            GetClaimNotificationsAsync(
                string claimId,
                CancellationToken cancellationToken = default);

        Task<CustomerClaimResponse> GetCustomerClaimAsync(
            string claimId,
            CancellationToken cancellationToken = default);
    }
}