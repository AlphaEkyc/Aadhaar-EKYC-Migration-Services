//using Aadhaar.EKYC.Domain.Entities;
//using Microsoft.EntityFrameworkCore;

//namespace Aadhaar.EKYC.Infrastructure.Persistence
//{
//    public class EkycDbContext : DbContext
//    {
//        public EkycDbContext(DbContextOptions<EkycDbContext> options) : base(options) { }

//        public DbSet<AadhaarOtpRequest> AadhaarOtpRequests => Set<AadhaarOtpRequest>();
//        public DbSet<AadhaarBiometricRequest> AadhaarBiometricRequests => Set<AadhaarBiometricRequest>();
//        public DbSet<EkycTransactionLog> EkycTransactionLogs => Set<EkycTransactionLog>();

//        protected override void OnModelCreating(ModelBuilder modelBuilder)
//        {
//            modelBuilder.HasDefaultSchema("ekyc");
//            base.OnModelCreating(modelBuilder);

//            // ================= BIOMETRIC =================
//            modelBuilder.Entity<AadhaarBiometricRequest>(entity =>
//            {
//                entity.HasKey(e => e.Id);

//                entity.Property(e => e.AadhaarNumber).IsRequired();
//                entity.Property(e => e.TransactionId).IsRequired();
//                entity.Property(e => e.RequestedAtUtC).IsRequired();
//                entity.Property(e => e.EncryptedPid).IsRequired();
//                entity.Property(e => e.EncryptedSessionKey).IsRequired();
//                entity.Property(e => e.Hmac).IsRequired();
//                entity.Property(e => e.Status).IsRequired();
//                entity.Property(e => e.BiometricType).IsRequired();
//                entity.Property(e => e.aadhaarIDType).IsRequired();
//            });

//            // ================= EKYC LOG =================
//            modelBuilder.Entity<EkycTransactionLog>(entity =>
//            {
//                entity.ToTable("EkycTransactionLog");
//                entity.HasKey(e => e.Id);

//                // REQUIRED
//                entity.Property(e => e.AadhaarType).IsRequired();
//                entity.Property(e => e.AadhaarNo).IsRequired();
//                entity.Property(e => e.TransactionNo).IsRequired();
//                entity.Property(e => e.TransactionStatus).IsRequired();

//                entity.Property(e => e.CreatedDate)
//                      .HasColumnName("createdDate")
//                      .IsRequired();

//                // ✅ FIXED COLUMN MAPPING (IMPORTANT)
//                entity.Property(e => e.ApiName).HasColumnName("APIName");
//                entity.Property(e => e.AuaCode).HasColumnName("AUACode");
//                entity.Property(e => e.SubAuaCode).HasColumnName("SUBAUACode");
//                entity.Property(e => e.IsSuccess).HasColumnName("isSuccessed");

//                entity.Property(e => e.ApplicationTxnId).HasColumnName("ApplicationtxnId");
//                entity.Property(e => e.CreatedBy).HasColumnName("createdBy");
//                entity.Property(e => e.UpdatedBy).HasColumnName("updatedBy");
//                entity.Property(e => e.DeletedBy).HasColumnName("deletedBy");
//                entity.Property(e => e.UserId).HasColumnName("User_ID");

//                entity.Property(e => e.RequestXml).HasColumnName("requestxml");
//                entity.Property(e => e.ResponseXml).HasColumnName("responsexml");

//                entity.Property(e => e.IpAddress).HasColumnName("IPAddress");

//                // 🔥 MOST IMPORTANT FIX (your error)
//                entity.Property(e => e.CustomerId).HasColumnName("CBSCustomerID");

//                entity.Property(e => e.VendorId).HasColumnName("vendorId");

//                // OTHER FIELDS
//                entity.Property(e => e.TerminalId);
//                entity.Property(e => e.ErrorCode);
//                entity.Property(e => e.ErrorDescription);

//                entity.Property(e => e.UIDToken);
//                entity.Property(e => e.ReferenceKeyVault);
//                entity.Property(e => e.TransactionName);
//                entity.Property(e => e.ServerName);
//                entity.Property(e => e.TestOrPreproduction);
//                entity.Property(e => e.Exception);
//                entity.Property(e => e.ResponseCode);
//                entity.Property(e => e.ResponseTimestamp);
//                entity.Property(e => e.TimeToLive);
//                entity.Property(e => e.UserDetailId);
//                entity.Property(e => e.IsActive);
//                entity.Property(e => e.UpdatedDate);
//                entity.Property(e => e.DeletedDate);
//                entity.Property(e => e.OrganizationName);
//                entity.Property(e => e.FinacleUpdate);
//                entity.Property(e => e.TxnType);
//            });
//        }
//    }
//}

using Aadhaar.EKYC.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Aadhaar.EKYC.Infrastructure.Persistence
{
    public class EkycDbContext : DbContext
    {
        public EkycDbContext(DbContextOptions<EkycDbContext> options) : base(options) { }

        public DbSet<AadhaarOtpRequest> AadhaarOtpRequests => Set<AadhaarOtpRequest>();
        public DbSet<AadhaarBiometricRequest> AadhaarBiometricRequests => Set<AadhaarBiometricRequest>();
        public DbSet<EkycTransactionLog> EkycTransactionLogs => Set<EkycTransactionLog>();
        public DbSet<AdmCustomerManagement> AdmCustomerManagement { get; set; }

        public DbSet<AdmCustomerUploadDocuments> AdmCustomerUploadDocuments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("ekyc");

            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<AadhaarBiometricRequest>(entity =>
            {
                entity.ToTable("aadhaar_biometric_request", "ekyc");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedNever();
                entity.Property(e => e.AadhaarNumber).IsRequired();
                entity.Property(e => e.TransactionId).IsRequired();
                entity.Property(e => e.RequestedAtUtC).IsRequired();
                entity.Property(e => e.EncryptedPid).IsRequired();
                entity.Property(e => e.EncryptedSessionKey).IsRequired();
                entity.Property(e => e.Hmac).IsRequired();
                entity.Property(e => e.Status).IsRequired();
                entity.Property(e => e.BiometricType).IsRequired();
                entity.Property(e => e.aadhaarIDType).IsRequired();
            });


            modelBuilder.Entity<EkycTransactionLog>(entity =>
            {
                entity.ToTable("EkycTransactionLog");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.AadhaarType).HasMaxLength(10).IsRequired();
                entity.Property(e => e.AadhaarNo).HasMaxLength(12).IsRequired();
                entity.Property(e => e.TransactionNo).HasMaxLength(50).IsRequired();
                entity.Property(e => e.TransactionStatus).HasMaxLength(20).IsRequired();

                entity.Property(e => e.ApiName).HasColumnName("APIName");
                entity.Property(e => e.AuaCode).HasColumnName("AUACode");
                entity.Property(e => e.SubAuaCode).HasColumnName("SUBAUACode");

                entity.Property(e => e.CustomerId).HasColumnName("CBSCustomerID");
                entity.Property(e => e.IpAddress).HasColumnName("IPAddress");

                entity.Property(e => e.IsSuccess).HasColumnName("isSuccessed");

                entity.Property(e => e.RequestXml).HasColumnName("requestxml");
                entity.Property(e => e.ResponseXml).HasColumnName("responsexml");

                entity.Property(e => e.ApplicationTxnId).HasColumnName("ApplicationtxnId");

                entity.Property(e => e.UserId).HasColumnName("User_ID");
                entity.Property(e => e.VendorId).HasColumnName("vendorId");

                entity.Property(e => e.CreatedDate).HasColumnName("createdDate").IsRequired();
                entity.Property(e => e.UpdatedDate).HasColumnName("updatedDate");
                entity.Property(e => e.DeletedDate).HasColumnName("deletedDate");

                entity.Property(e => e.CreatedBy).HasColumnName("createdBy");
                entity.Property(e => e.UpdatedBy).HasColumnName("updatedBy");
                entity.Property(e => e.DeletedBy).HasColumnName("deletedBy");
                entity.Property(e => e.FinacleUpdate).HasColumnName("finacleUpdate");
                entity.Property(e => e.IsActive).HasColumnName("isActive");
                entity.Property(e => e.Id).HasColumnName("EkycTransactionLogId");

                entity.Property(e => e.TerminalId).HasMaxLength(200);
                entity.Property(e => e.ErrorCode).HasMaxLength(50);
                entity.Property(e => e.ErrorDescription).HasMaxLength(500);

                entity.Property(e => e.TransactionName).HasMaxLength(100);
                entity.Property(e => e.ServerName).HasMaxLength(100);

                entity.Property(e => e.OrganizationName).HasMaxLength(100);
                entity.Property(e => e.TxnType).HasMaxLength(255);

                entity.HasIndex(e => e.TransactionNo);
                entity.HasIndex(e => e.AadhaarNo);
            });
        }
    }
}
