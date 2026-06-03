using System;
using System.Linq;

namespace Aadhaar.EKYC.Domain.Entities
{
    public class EkycTransactionLog
    {
        public long Id { get; private set; }

        public string AadhaarType { get; private set; }
        public string AadhaarNo { get; private set; }

        public string TransactionNo { get; private set; }
        public DateTime TransactionDate { get; private set; }

        public string TransactionStatus { get; private set; }
        public bool IsSuccess { get; private set; }

        public string? ErrorCode { get; private set; }
        public string? ErrorDescription { get; private set; }

        public string ApiName { get; private set; }
        public string AuaCode { get; private set; }
        public string SubAuaCode { get; private set; }
        public string TerminalId { get; private set; }

        public string CustomerId { get; private set; }
        public string IpAddress { get; private set; }

        public DateTime CreatedDate { get; private set; }

        public string? RequestXml { get; set; }
        public string? ResponseXml { get; set; }

        public string? UIDToken { get; private set; }
        public string? ReferenceKeyVault { get; private set; }

        public string? TransactionName { get; private set; }
        public string? ServerName { get; private set; }
        public int? TestOrPreproduction { get; private set; }

        public string? Exception { get; private set; }

        public string? ResponseCode { get; private set; }
        public DateTime? ResponseTimestamp { get; private set; }
        public long? TimeToLive { get; private set; }

        public string? VendorId { get; private set; }

        public long? UserDetailId { get; private set; }

        public bool IsActive { get; private set; }

        public long? CreatedBy { get; private set; }
        public long? UpdatedBy { get; private set; }
        public DateTime? UpdatedDate { get; private set; }

        public long? DeletedBy { get; private set; }
        public DateTime? DeletedDate { get; private set; }

        public string? ApplicationTxnId { get; private set; }

        public string? OrganizationName { get; private set; }

        public bool? FinacleUpdate { get; private set; } = null;

        public string? TxnType { get; private set; }

        public long? UserId { get; private set; }

        public EkycTransactionLog() { }

        // ✅ CREATE METHOD
        public static EkycTransactionLog Create(
            string aadhaarType,
            string aadhaarNo,
            string transactionNo,
            string apiName,
            string auaCode,
            string subAuaCode,
            string customerId,
            string ipAddress)
        {
            if (string.IsNullOrWhiteSpace(aadhaarType))
                throw new ArgumentException("AadhaarType is required");

            if (string.IsNullOrWhiteSpace(aadhaarNo) ||
                aadhaarNo.Length != 12 ||
                !aadhaarNo.All(char.IsDigit))
                throw new ArgumentException("AadhaarNo must be 12 digits");

            if (string.IsNullOrWhiteSpace(transactionNo))
                throw new ArgumentException("TransactionNo is required");

            return new EkycTransactionLog
            {
                AadhaarType = aadhaarType,
                AadhaarNo = aadhaarNo,
                TransactionNo = transactionNo,
                ApiName = apiName,
                AuaCode = auaCode,
                SubAuaCode = subAuaCode,
                CustomerId = customerId,
                IpAddress = ipAddress,

                TransactionDate = DateTime.UtcNow,
                CreatedDate = DateTime.UtcNow,
                TransactionStatus = "INITIATED",
                IsSuccess = false,
                IsActive = true
            };
        }

        public void MarkSuccess(string responseCode, DateTime? responseTimestamp, string? responseXml = null)
        {
            TransactionStatus = "SUCCESS";
            IsSuccess = true;

            ResponseCode = responseCode;
            ResponseTimestamp = responseTimestamp;
            ResponseXml = responseXml;

            ErrorCode = null;
            ErrorDescription = null;
        }

        public void MarkFailed(string errorCode, string errorDescription, string? responseXml = null)
        {
            TransactionStatus = "FAILED";
            IsSuccess = false;

            ErrorCode = errorCode;
            ErrorDescription = errorDescription;
            ResponseXml = responseXml;
        }

        public void SetAdditionalData(
            string transactionName,
            string serverName,
            int environment,
            string terminalId,
            string organizationName,
            string txnType,
            string applicationTxnId,
            long createdBy,
            long userId)
        {
            TransactionName = transactionName;
            ServerName = serverName;
            TestOrPreproduction = environment;
            TerminalId = terminalId;
            OrganizationName = organizationName;
            TxnType = txnType;
            ApplicationTxnId = applicationTxnId;
            CreatedBy = createdBy;
            UserId = userId;
        }

        public void SetOptionalFields(string? vendorId = null, long? userDetailId = null)
        {
            VendorId = vendorId;
            UserDetailId = userDetailId;
        }

        // ✅ NEW METHOD (IMPORTANT)
        public void UpdateAudit(long updatedBy)
        {
            UpdatedBy = updatedBy;
            UpdatedDate = DateTime.UtcNow;
        }
    }
}