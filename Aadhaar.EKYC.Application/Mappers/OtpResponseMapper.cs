using Aadhaar.EKYC.Application.DTOs.OTP;
using Aadhaar.EKYC.Domain.Entities;
using Aadhaar.EKYC.Domain.Enums;

namespace Aadhaar.EKYC.Application.Mappers
{
    public static class OtpResponseMapper
    {
        public static EkycOtpResponseDTO MapRequest(AadhaarOtpRequest entity)
        {
            return new EkycOtpResponseDTO
            {
                TransactionId = entity.TransactionId,
                Status = entity.Status,
                Message = entity.Status == OtpRequestStatus.Success
                    ? "OTP sent successfully"
                    : entity.ErrorMessage
            };
        }

        public static EkycVerifyOtpResponseDto MapVerify(
            string txnId,
            OtpGatewayResult result)
        {
            return new EkycVerifyOtpResponseDto
            {
                TransactionId = txnId,
                IsSuccess = result.IsSuccess,
                Message = result.IsSuccess ? "OTP verified successfully" : result.ErrorMessage,
                ErrorCode = result.ErrorCode,
                FullName = result.FullName,
                DateOfBirth = result.DateOfBirth,
                Gender = result.Gender,
                AadhaarNumber = result.AadhaarNumber,
                UIDToken = result.UIDToken,
                Phone = result.Phone,
                Email = result.Email,
                CareOfPerson = result.CareOfPerson,
                Landmark = result.Landmark,
                House = result.House,
                Street = result.Street,
                Locality = result.Locality,
                City = result.City,
                District = result.District,
                SubDistrict = result.SubDistrict,
                PostOfficeName = result.PostOfficeName,
                State = result.State,
                Country = result.Country,
                PinCode = result.PinCode,
                FullAddress = result.FullAddress,
                PhotoBase64 = result.PhotoBase64,
                AadhaarPrint = result.AadhaarPrint,
                TimeToLive = result.TimeToLive
            };
        }
    }
}