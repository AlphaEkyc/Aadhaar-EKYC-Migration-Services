using Aadhaar.EKYC.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aadhaar.EKYC.Application.Interfaces
{
    public interface IAadhaarOtpRequestRepository
    {
        Task AddAsync(AadhaarOtpRequest request);
        Task UpdateAsync(AadhaarOtpRequest request);
        Task<AadhaarOtpRequest?> GetByTransactionIdAsync(string transactionId);




    }
}
