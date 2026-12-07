using Chubb.ClaimTracker.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Chubb.ClaimTracker.DataAccess.SeedData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chubb.ClaimTracker.DataAccess.Context
{
    public class ClaimDbContext :DbContext
    {
        public ClaimDbContext(
           DbContextOptions<ClaimDbContext> options)
           : base(options)
        {
        }

        public DbSet<Claim> Claims { get; set; }

        public DbSet<ClaimStatusHistory> ClaimStatusHistories { get; set; }

        public DbSet<Notification> Notifications { get; set; }
        public DbSet<VendorMessageReceipt> VendorMessageReceipts
        { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(ClaimDbContext).Assembly);
            ClaimSeedData.Seed(modelBuilder);
        }
    }
}
