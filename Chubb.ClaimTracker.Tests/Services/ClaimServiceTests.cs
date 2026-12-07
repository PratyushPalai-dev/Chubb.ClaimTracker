using Chubb.ClaimTracker.Business.DTOs.Requests;
using Chubb.ClaimTracker.Business.Exceptions;
using Chubb.ClaimTracker.Business.Services;
using Chubb.ClaimTracker.DataAccess.Entities;
using Chubb.ClaimTracker.DataAccess.Enums;
using Chubb.ClaimTracker.DataAccess.Interfaces;
using Chubb.ClaimTracker.DataAccess.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chubb.ClaimTracker.Tests.Services
{
    public class ClaimServiceTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IClaimRepository> _claimRepositoryMock;
        private readonly Mock<IClaimStatusHistoryRepository> _historyRepositoryMock;
        private readonly Mock<INotificationRepository> _notificationRepositoryMock;

        private readonly ClaimService _claimService;

        private const string ClaimId = "CLM-1001";
        private const string AdjusterId = "ADJ-001";

        public ClaimServiceTests()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();

            _claimRepositoryMock = new Mock<IClaimRepository>();

            _historyRepositoryMock =
                new Mock<IClaimStatusHistoryRepository>();

            _notificationRepositoryMock =
                new Mock<INotificationRepository>();

            _unitOfWorkMock
                .SetupGet(x => x.Claims)
                .Returns(_claimRepositoryMock.Object);

            _unitOfWorkMock
                .SetupGet(x => x.ClaimStatusHistory)
                .Returns(_historyRepositoryMock.Object);

            _unitOfWorkMock
                .SetupGet(x => x.Notifications)
                .Returns(_notificationRepositoryMock.Object);

            _unitOfWorkMock
                .Setup(x => x.SaveChangesAsync(
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            _claimService = new ClaimService(
                _unitOfWorkMock.Object);
        }

        private static Claim CreateClaim(
            ClaimStatus status = ClaimStatus.UnderAssessment)
        {
            return new Claim
            {
                ClaimId = ClaimId,
                CustomerName = "Priya N.",
                Email = "priya@example.com",
                PhoneNumber = "+12025550101",
                IsEmailOptedIn = true,
                IsSmsOptedIn = true,
                Status = status,
                CreatedAt = DateTime.UtcNow.AddDays(-1),
                UpdatedAt = DateTime.UtcNow.AddHours(-1),
                RowVersion = new byte[]
                {
                    0, 0, 0, 0, 0, 0, 0, 1
                }
            };
        }

        private static UpdateClaimStatusRequest CreateRequest(
            ClaimStatus newStatus,
            byte[] rowVersion,
            string? reason = null)
        {
            return new UpdateClaimStatusRequest
            {
                NewStatus = newStatus,
                RowVersion = rowVersion,
                Reason = reason
            };
        }

        private void SetupClaimForUpdate(Claim claim)
        {
            _claimRepositoryMock
                .Setup(x => x.GetByIdForUpdateAsync(
                    claim.ClaimId,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(claim);
        }

        private void VerifyNoChangesSaved()
        {
            _unitOfWorkMock.Verify(
                x => x.SaveChangesAsync(
                    It.IsAny<CancellationToken>()),
                Times.Never);

            _historyRepositoryMock.Verify(
                x => x.Add(It.IsAny<ClaimStatusHistory>()),
                Times.Never);

            _notificationRepositoryMock.Verify(
                x => x.Add(It.IsAny<Notification>()),
                Times.Never);
        }

        // TEST 1: Retrieve an existing claim

        [Fact]
        public async Task GetClaimAsync_ExistingClaim_ReturnsClaim()
        {
            // Arrange
            var claim = CreateClaim();

            _claimRepositoryMock
                .Setup(x => x.GetByIdAsync(
                    ClaimId,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(claim);

            // Act
            var result = await _claimService.GetClaimAsync(ClaimId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(ClaimId, result.ClaimId);
            Assert.Equal(claim.CustomerName, result.CustomerName);
            Assert.Equal(claim.Status, result.Status);
            Assert.Equal(claim.RowVersion, result.RowVersion);

            Assert.Contains(
                ClaimStatus.Approved,
                result.AllowedNextStatuses);
        }

        // TEST 2: Claim does not exist

        [Fact]
        public async Task GetClaimAsync_ClaimNotFound_ThrowsException()
        {
            // Arrange
            _claimRepositoryMock
                .Setup(x => x.GetByIdAsync(
                    ClaimId,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync((Claim?)null);

            // Act and Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(
                () => _claimService.GetClaimAsync(ClaimId));
        }

        // TEST 3: Valid status update

        [Fact]
        public async Task UpdateClaimStatusAsync_ValidTransition_UpdatesClaim()
        {
            // Arrange
            var claim = CreateClaim();

            SetupClaimForUpdate(claim);

            var request = CreateRequest(
                ClaimStatus.Approved,
                claim.RowVersion,
                "Assessment completed.");

            // Act
            var result = await _claimService.UpdateClaimStatusAsync(
                ClaimId,
                request,
                AdjusterId);

            // Assert
            Assert.Equal(ClaimStatus.Approved, result.Status);
            Assert.Equal(ClaimStatus.Approved, claim.Status);

            Assert.Contains(
                ClaimStatus.RepairInProgress,
                result.AllowedNextStatuses);

            Assert.Contains(
                ClaimStatus.Settled,
                result.AllowedNextStatuses);

            _claimRepositoryMock.Verify(
                x => x.SetOriginalRowVersion(
                    claim, request.RowVersion),
                Times.Once);

            _unitOfWorkMock.Verify(
                x => x.SaveChangesAsync(
                    It.IsAny<CancellationToken>()),
                Times.Once);
        }

        // TEST 4: Invalid status transition

        [Fact]
        public async Task UpdateClaimStatusAsync_InvalidTransition_ThrowsException()
        {
            // Arrange
            var claim = CreateClaim(ClaimStatus.Lodged);

            SetupClaimForUpdate(claim);

            var request = CreateRequest(
                ClaimStatus.Settled,
                claim.RowVersion);

            // Act and Assert
            await Assert.ThrowsAsync<BusinessValidationException>(
                () => _claimService.UpdateClaimStatusAsync(
                    ClaimId,
                    request,
                    AdjusterId));

            Assert.Equal(ClaimStatus.Lodged, claim.Status);

            VerifyNoChangesSaved();
        }

        // TEST 5: Stale RowVersion concurrency conflict

        [Fact]
        public async Task UpdateClaimStatusAsync_StaleRowVersion_ThrowsConcurrencyException()
        {
            // Arrange
            var claim = CreateClaim();

            SetupClaimForUpdate(claim);

            var staleRowVersion = new byte[]
            {
                0, 0, 0, 0, 0, 0, 0, 2
            };

            var request = CreateRequest(
                ClaimStatus.Approved,
                staleRowVersion);

            // Act and Assert
            await Assert.ThrowsAsync<ClaimConcurrencyException>(
                () => _claimService.UpdateClaimStatusAsync(
                    ClaimId,
                    request,
                    AdjusterId));

            Assert.Equal(
                ClaimStatus.UnderAssessment,
                claim.Status);

            VerifyNoChangesSaved();
        }

        // TEST 6: Database-level concurrency exception

        [Fact]
        public async Task UpdateClaimStatusAsync_DatabaseConcurrencyConflict_ThrowsClaimConcurrencyException()
        {
            // Arrange
            var claim = CreateClaim();

            SetupClaimForUpdate(claim);

            var request = CreateRequest(
                ClaimStatus.Approved,
                claim.RowVersion);

            _unitOfWorkMock
                .Setup(x => x.SaveChangesAsync(
                    It.IsAny<CancellationToken>()))
                .ThrowsAsync(new DbUpdateConcurrencyException());

            // Act and Assert
            await Assert.ThrowsAsync<ClaimConcurrencyException>(
                () => _claimService.UpdateClaimStatusAsync(
                    ClaimId,
                    request,
                    AdjusterId));

            _unitOfWorkMock.Verify(
                x => x.SaveChangesAsync(
                    It.IsAny<CancellationToken>()),
                Times.Once);
        }

        // TEST 7: Audit history creation

        [Fact]
        public async Task UpdateClaimStatusAsync_ValidTransition_CreatesAuditHistory()
        {
            // Arrange
            var claim = CreateClaim();

            SetupClaimForUpdate(claim);

            var request = CreateRequest(
                ClaimStatus.Approved,
                claim.RowVersion,
                "Assessment completed.");

            // Act
            await _claimService.UpdateClaimStatusAsync(
                ClaimId,
                request,
                AdjusterId);

            // Assert
            _historyRepositoryMock.Verify(
                x => x.Add(It.Is<ClaimStatusHistory>(history =>
                    history.ClaimId == ClaimId &&
                    history.FromStatus == ClaimStatus.UnderAssessment &&
                    history.ToStatus == ClaimStatus.Approved &&
                    history.ChangedBy == AdjusterId &&
                    history.Reason == "Assessment completed.")),
                Times.Once);
        }

        // TEST 8: Notification outbox creation

        [Fact]
        public async Task UpdateClaimStatusAsync_ApprovedClaim_CreatesNotifications()
        {
            // Arrange
            var claim = CreateClaim();

            SetupClaimForUpdate(claim);

            var request = CreateRequest(
                ClaimStatus.Approved,
                claim.RowVersion);

            // Act
            await _claimService.UpdateClaimStatusAsync(
                ClaimId,
                request,
                AdjusterId);

            // Assert
            _notificationRepositoryMock.Verify(
                x => x.Add(It.Is<Notification>(notification =>
                    notification.ClaimId == ClaimId &&
                    notification.Status == NotificationStatus.Pending &&
                    notification.TemplateName == "claim_approved")),
                Times.Exactly(2));

            _unitOfWorkMock.Verify(
                x => x.SaveChangesAsync(
                    It.IsAny<CancellationToken>()),
                Times.Once);
        }

        // TEST 9: Rejection without reason

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task UpdateClaimStatusAsync_RejectionWithoutReason_ThrowsException(
            string? reason)
        {
            // Arrange
            var claim = CreateClaim();

            SetupClaimForUpdate(claim);

            var request = CreateRequest(
                ClaimStatus.Rejected,
                claim.RowVersion,
                reason);

            // Act and Assert
            await Assert.ThrowsAsync<BusinessValidationException>(
                () => _claimService.UpdateClaimStatusAsync(
                    ClaimId,
                    request,
                    AdjusterId));

            VerifyNoChangesSaved();
        }

        // TEST 10: Awaiting documents without document details

        [Fact]
        public async Task UpdateClaimStatusAsync_MissingDocumentDetails_ThrowsException()
        {
            // Arrange
            var claim = CreateClaim();

            SetupClaimForUpdate(claim);

            var request = CreateRequest(
                ClaimStatus.AwaitingDocuments,
                claim.RowVersion);

            // Act and Assert
            await Assert.ThrowsAsync<BusinessValidationException>(
                () => _claimService.UpdateClaimStatusAsync(
                    ClaimId,
                    request,
                    AdjusterId));

            VerifyNoChangesSaved();
        }

        // TEST 11: Under Assessment requires no notification

        [Fact]
        public async Task UpdateClaimStatusAsync_UnderAssessment_DoesNotCreateNotification()
        {
            // Arrange
            var claim = CreateClaim(ClaimStatus.Lodged);

            SetupClaimForUpdate(claim);

            var request = CreateRequest(
                ClaimStatus.UnderAssessment,
                claim.RowVersion);

            // Act
            var result = await _claimService.UpdateClaimStatusAsync(
                ClaimId,
                request,
                AdjusterId);

            // Assert
            Assert.Equal(
                ClaimStatus.UnderAssessment,
                result.Status);

            _historyRepositoryMock.Verify(
                x => x.Add(It.IsAny<ClaimStatusHistory>()),
                Times.Once);

            _notificationRepositoryMock.Verify(
                x => x.Add(It.IsAny<Notification>()),
                Times.Never);

            _unitOfWorkMock.Verify(
                x => x.SaveChangesAsync(
                    It.IsAny<CancellationToken>()),
                Times.Once);
        }

        // TEST 12: Customer-facing claim status

        [Fact]
        public async Task GetCustomerClaimAsync_ApprovedClaim_ReturnsCustomerFriendlyStatus()
        {
            // Arrange
            var claim = CreateClaim(ClaimStatus.Approved);

            _claimRepositoryMock
                .Setup(x => x.GetByIdAsync(
                    ClaimId,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(claim);

            // Act
            var result = await _claimService
                .GetCustomerClaimAsync(ClaimId);

            // Assert
            Assert.Equal(ClaimId, result.ClaimId);
            Assert.Equal(ClaimStatus.Approved, result.Status);
            Assert.Equal("Claim Approved", result.StatusTitle);

            Assert.Equal(
                "Your claim has been approved.",
                result.StatusDescription);

            Assert.Equal(
                "Please wait for settlement or repair arrangements.",
                result.NextAction);
        }
    }
}
