using Aadhaar.EKYC.Application.DTOs;
using Aadhaar.EKYC.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aadhaar.EKYC.Application.Interfaces
{
    public interface IBiometricEkycRepository
    {
        Task AddAsync(AadhaarBiometricRequest entity);

        Task SaveChangesAsync();


        //Task UpdateAsync(AadhaarBiometricRequest request);

        //Task <AadhaarOtpRequest?> GetByTransactionIdAsync(string transactionId);

    }
}
