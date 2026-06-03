using Aadhaar.EKYC.Domain.Entities;

namespace Aadhaar.EKYC.Application.Interfaces
{
    public interface IAadhaarOtpRequestRepository
    {
        Task AddAsync(AadhaarOtpRequest request);
        Task UpdateAsync(AadhaarOtpRequest request);
        Task<AadhaarOtpRequest?> GetByTransactionIdAsync(string transactionId);
    }
}