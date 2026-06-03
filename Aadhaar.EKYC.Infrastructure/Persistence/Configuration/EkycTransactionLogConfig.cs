using Aadhaar.EKYC.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aadhaar.EKYC.Infrastructure.Persistence.Configuration
{
    public sealed class EkycTransactionLogConfig
     : IEntityTypeConfiguration<EkycTransactionLog>
    {
        public void Configure(EntityTypeBuilder<EkycTransactionLog> builder)
        {
            builder.ToTable("ekyc_transaction_log", "ekyc");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.AadhaarType)
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(x => x.AadhaarNo)
                .HasMaxLength(12)
                .IsRequired();

            builder.Property(x => x.TransactionNo)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.TransactionStatus)
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(x => x.ApiName)
                .HasMaxLength(50);

            builder.Property(x => x.CreatedDate)
                .IsRequired();
        }
    }

}
