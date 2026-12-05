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

        public class NotificationConfiguration: IEntityTypeConfiguration<Notification>
        {
            public void Configure(EntityTypeBuilder<Notification> builder)
            {
                builder.ToTable("Notifications");

                builder.HasKey(x => x.Id);

                builder.Property(x => x.Id)
                    .ValueGeneratedOnAdd();

                builder.Property(x => x.ClaimId)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .IsRequired();

                builder.Property(x => x.Recipient)
                    .HasMaxLength(254);

                builder.Property(x => x.Channel)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                builder.Property(x => x.TemplateName)
                    .HasMaxLength(100)
                    .IsRequired();

                builder.Property(x => x.Payload)
                    .HasColumnType("nvarchar(max)")
                    .IsRequired();

                builder.Property(x => x.Status)
                    .HasConversion<int>()
                    .IsRequired();

                builder.Property(x => x.IdempotencyKey)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .IsRequired();

                builder.Property(x => x.RetryCount)
                    .HasDefaultValue(0)
                    .IsRequired();

                builder.Property(x => x.CreatedAt)
                    .HasColumnType("datetime2")
                    .IsRequired();

                builder.Property(x => x.FirstAttemptAt)
                    .HasColumnType("datetime2");

                builder.Property(x => x.LastAttemptAt)
                    .HasColumnType("datetime2");

                builder.Property(x => x.NextRetryAt)
                    .HasColumnType("datetime2");

                builder.Property(x => x.SentAt)
                    .HasColumnType("datetime2");

                builder.Property(x => x.VendorMessageId)
                    .HasMaxLength(100);

                builder.Property(x => x.FailureReason)
                    .HasMaxLength(1000);

                builder.HasOne(x => x.Claim)
                    .WithMany()
                    .HasForeignKey(x => x.ClaimId)
                    .OnDelete(DeleteBehavior.Restrict);

                builder.HasOne(x => x.ClaimStatusHistory)
                    .WithMany()
                    .HasForeignKey(x => x.ClaimStatusHistoryId)
                    .OnDelete(DeleteBehavior.Restrict);

                builder.HasIndex(x => x.IdempotencyKey)
                    .IsUnique();

                builder.HasIndex(x => new
                {
                    x.Status,
                    x.NextRetryAt
                });

                builder.HasIndex(x => new
                {
                    x.ClaimId,
                    x.CreatedAt
                });
            }
        }
    
}
