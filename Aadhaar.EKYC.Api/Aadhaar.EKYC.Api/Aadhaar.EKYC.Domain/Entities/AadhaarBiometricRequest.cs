using Aadhaar.EKYC.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using System.Text;

namespace Aadhaar.EKYC.Domain.Entities
{
    [Table("aadhaar_biometric_request", Schema = "ekyc")]
    public class AadhaarBiometricRequest
    {
        public Guid Id { get; private set; }
       
        public string? AadhaarNumber { get; private set; }
    
        public BiometricType BiometricType { get; private set; }
     
        public AadhaarIDType aadhaarIDType { get; private set; }

        public BiometricStatus Status { get; private set; }


        public string? TransactionId { get; private set; }

        public DateTime? RequestedAtUtC { get; private set; }

        public string RdsId { get; private set; }

        public string RdsVersion { get; private set; }
        public string DeviceProviderId { get; private set; }
        public string DeviceCode { get; private set; }
        public string ModelId { get; private set; }
        public string MachineCode { get; private set; }

        public string CertificateIdentifier { get; private set; }


        public string EncryptedPid { get; private set; }
        public string EncryptedSessionKey { get; private set; }
        public string Hmac { get; private set; }


        public string? ErrorCode { get; private set; }

        public string? ErrorMessage { get; private set; }

        public string? Message { get; private set; }

        private AadhaarBiometricRequest()
        {

        }

        public static AadhaarBiometricRequest Create(
    string aadhaarNumber,
    AadhaarIDType aadhaarIDType,
    BiometricType biometricType,
    string transactionId,

    string rdsId,
    string rdsVersion,
    string deviceProviderId,
    string deviceCode,
    string modelId,
    string machineCode,
    string certificateIdentifier,

    string encryptedPid,
    string encryptedSessionKey,
    string hmac
)
        {
            return new AadhaarBiometricRequest
            {
                Id = Guid.NewGuid(),
                AadhaarNumber = aadhaarNumber,
                aadhaarIDType = aadhaarIDType,
                BiometricType = biometricType,
                TransactionId = transactionId,

                RequestedAtUtC = DateTime.UtcNow,
                Status = BiometricStatus.Intiated,
                RdsId = rdsId,
                RdsVersion = rdsVersion,
                DeviceProviderId = deviceProviderId,
                DeviceCode = deviceCode,
                ModelId = modelId,
                MachineCode = machineCode,
                CertificateIdentifier = certificateIdentifier,

                EncryptedPid = encryptedPid,
                EncryptedSessionKey = encryptedSessionKey,
                Hmac = hmac
            };
        }

        public void MarkSuccess(string responsecode , DateTime? responsetimestamp)
        {
            Status = BiometricStatus.Success;
            ErrorCode = responsecode;
            ErrorMessage = null;

        }

        public void MarkFailed(string code, string message)
        {
            Status = BiometricStatus.Failed;
            ErrorCode = code;
            ErrorMessage = message;
        }



    }
}
