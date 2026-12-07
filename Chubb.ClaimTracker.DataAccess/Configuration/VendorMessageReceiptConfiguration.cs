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
    public class VendorMessageReceiptConfiguration : IEntityTypeConfiguration<VendorMessageReceipt>
    {
        public void Configure(EntityTypeBuilder<VendorMessageReceipt> builder)
        {
            builder.ToTable("VendorMessageReceipts");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd();

            builder.Property(x => x.IdempotencyKey)
                .IsRequired()
                .HasMaxLength(100)
                .IsUnicode(false);

            builder.Property(x => x.MessageId)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.CreatedAt)
                .IsRequired();

            builder.Property(x => x.ExpiresAt)
                .IsRequired();

            builder.HasIndex(x => x.IdempotencyKey)
                .IsUnique();

            builder.HasIndex(x => x.ExpiresAt);
        }
    }
}
