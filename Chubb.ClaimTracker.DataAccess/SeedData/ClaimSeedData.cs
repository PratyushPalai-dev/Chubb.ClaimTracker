using Chubb.ClaimTracker.DataAccess.Entities;
using Chubb.ClaimTracker.DataAccess.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chubb.ClaimTracker.DataAccess.SeedData
{
    public static class ClaimSeedData
    {
        public static void Seed(ModelBuilder modelBuilder)
        {
            var seedDate = new DateTime(
                2026, 12, 1, 9, 0, 0, DateTimeKind.Utc);

            modelBuilder.Entity<Claim>().HasData(
                new
                {
                    ClaimId = "CLM-1001",
                    CustomerName = "Priya N.",
                    Email = "priya@example.com",
                    PhoneNumber = "+12025550101",
                    IsEmailOptedIn = true,
                    IsSmsOptedIn = true,
                    Status = ClaimStatus.Lodged,
                    CreatedAt = seedDate,
                    UpdatedAt = seedDate
                },
                new
                {
                    ClaimId = "CLM-1002",
                    CustomerName = "Marcus T.",
                    Email = "marcus@example.com",
                    IsEmailOptedIn = true,
                    IsSmsOptedIn = false,
                    Status = ClaimStatus.UnderAssessment,
                    CreatedAt = seedDate,
                    UpdatedAt = seedDate
                },
                new
                {
                    ClaimId = "CLM-1003",
                    CustomerName = "Elena R.",
                    IsEmailOptedIn = false,
                    IsSmsOptedIn = false,
                    Status = ClaimStatus.AwaitingDocuments,
                    CreatedAt = seedDate,
                    UpdatedAt = seedDate
                }
            );
        }
    }
}
