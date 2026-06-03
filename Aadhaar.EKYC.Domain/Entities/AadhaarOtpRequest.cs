using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using Aadhaar.EKYC.Domain.Enums;
using System.Threading.Tasks;

namespace Aadhaar.EKYC.Domain.Entities
{

    [Table("aadhar_otp_Request", Schema = "ekyc")]
    public class AadhaarOtpRequest
    {
        [Key]
        public long Id { get; set; }

        [Required]
        [MaxLength(12)]
        public string AadhaarNumber { get; set; }

        [Required]
        public AadhaarIDType AadhaarIDType { get; set; }

        [Required]
        public string CustomerId { get; set; }
        public long UserDetailId { get; set; }

        [Required]
        [MaxLength(50)]
        public string TransactionId { get; set; }


        [Required]
        public DateTime RequestedAtUTC { get; set; }

        [Required]
        public OtpRequestStatus Status { get; set; }


        [MaxLength(20)]
        public string? ErrorCode { get; set; }

        [MaxLength(300)]
        public string? ErrorMessage { get; set; }

        public string? OriginalOtpTs { get; private set; }
        private AadhaarOtpRequest() { }

        public AadhaarOtpRequest(
            string aadhaarNumber,
            AadhaarIDType aadhaarIDType,
            string customerId,
             long userDetailId,
             string transactionId
            )
        {
            AadhaarNumber = aadhaarNumber;
            AadhaarIDType = aadhaarIDType;
            CustomerId = customerId;
            UserDetailId = userDetailId;
            TransactionId = transactionId;
            RequestedAtUTC = DateTime.UtcNow;
            Status = OtpRequestStatus.Failed;

        }

        public void MarkSuccess()
        {
            Status = OtpRequestStatus.Success;
            ErrorCode = null;
            ErrorMessage = null;
        }
        public void SetOriginalOtpTs(string ts)
        {
            OriginalOtpTs = ts;
        }
        public void MarkFailed(string errorcode, string errormessage)
        {
            Status = OtpRequestStatus.Failed;
            ErrorCode = errorcode;
            ErrorMessage = errormessage;
        }

       


    }
}
