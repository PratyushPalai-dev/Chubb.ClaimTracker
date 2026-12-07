using Chubb.ClaimTracker.Business.Rules;
using Chubb.ClaimTracker.DataAccess.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chubb.ClaimTracker.Tests.Rules
{
    public class ClaimStatusTransitionRulesTests
    {
        [Theory]
        [InlineData(ClaimStatus.Lodged, ClaimStatus.UnderAssessment)]
        [InlineData(ClaimStatus.Lodged, ClaimStatus.Rejected)]
        [InlineData(ClaimStatus.UnderAssessment, ClaimStatus.AwaitingDocuments)]
        [InlineData(ClaimStatus.UnderAssessment, ClaimStatus.Approved)]
        [InlineData(ClaimStatus.UnderAssessment, ClaimStatus.Rejected)]
        [InlineData(ClaimStatus.AwaitingDocuments, ClaimStatus.UnderAssessment)]
        [InlineData(ClaimStatus.Approved, ClaimStatus.RepairInProgress)]
        [InlineData(ClaimStatus.Approved, ClaimStatus.Settled)]
        [InlineData(ClaimStatus.RepairInProgress, ClaimStatus.Settled)]
        public void IsValidTransition_ValidTransition_ReturnsTrue(
            ClaimStatus currentStatus,
            ClaimStatus newStatus)
        {
            // Act
            var result = ClaimStatusTransitionRules
                .IsValidTransition(currentStatus, newStatus);

            // Assert
            Assert.True(result);
        }

        [Theory]
        [InlineData(ClaimStatus.Lodged, ClaimStatus.Approved)]
        [InlineData(ClaimStatus.Lodged, ClaimStatus.Settled)]
        [InlineData(ClaimStatus.UnderAssessment, ClaimStatus.Lodged)]
        [InlineData(ClaimStatus.Approved, ClaimStatus.Lodged)]
        [InlineData(ClaimStatus.Settled, ClaimStatus.UnderAssessment)]
        [InlineData(ClaimStatus.Rejected, ClaimStatus.Approved)]
        [InlineData(ClaimStatus.Approved, ClaimStatus.Approved)]
        public void IsValidTransition_InvalidTransition_ReturnsFalse(
            ClaimStatus currentStatus,
            ClaimStatus newStatus)
        {
            // Act
            var result = ClaimStatusTransitionRules
                .IsValidTransition(currentStatus, newStatus);

            // Assert
            Assert.False(result);
        }

        [Theory]
        [InlineData(ClaimStatus.Settled)]
        [InlineData(ClaimStatus.Rejected)]
        public void GetAllowedNextStatuses_TerminalStatus_ReturnsEmpty(
            ClaimStatus status)
        {
            // Act
            var result = ClaimStatusTransitionRules
                .GetAllowedNextStatuses(status);

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public void GetAllowedNextStatuses_Approved_ReturnsCorrectStatuses()
        {
            // Act
            var result = ClaimStatusTransitionRules
                .GetAllowedNextStatuses(ClaimStatus.Approved);

            // Assert
            Assert.Equal(2, result.Count());
            Assert.Contains(ClaimStatus.RepairInProgress, result);
            Assert.Contains(ClaimStatus.Settled, result);
        }
    }
}
