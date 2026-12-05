using Chubb.ClaimTracker.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chubb.ClaimTracker.DataAccess.Configuration
{
    public class ClaimStatusHistoryConfiguration
       : IEntityTypeConfiguration<ClaimStatusHistory>
    {
        public void Configure(
            EntityTypeBuilder<ClaimStatusHistory> builder)
        {
            builder.ToTable("ClaimStatusHistory");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd();

            builder.Property(x => x.ClaimId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsRequired();

            builder.Property(x => x.FromStatus)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(x => x.ToStatus)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(x => x.ChangedBy)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.ChangedAt)
                .HasColumnType("datetime2")
                .IsRequired();

            builder.Property(x => x.Reason)
                .HasMaxLength(1000);

            builder.HasOne(x => x.Claim)
                .WithMany()
                .HasForeignKey(x => x.ClaimId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new
            {
                x.ClaimId,
                x.ChangedAt
            });
        }
    }
}
