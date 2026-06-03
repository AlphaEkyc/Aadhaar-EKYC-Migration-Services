using Aadhaar.EKYC.Application.DTOs.Biometric;

namespace Aadhaar.EKYC.Application.Mappers
{
    public static class BiometricResponseMapper
    {
        public static EkycBiometricResponseDto Map(
            BiometricGatewayResult gatewayResult,
            string transactionId,
            string status,
            string errorMessage)
        {
            return new EkycBiometricResponseDto
            {
                TransactionId = transactionId,
                Status = status,
                AadhaarNumber = gatewayResult.AadhaarNumber,
                Message = gatewayResult.IsSuccess ? "Biometric Verified SuccessFully" : gatewayResult.ErrorMessage,
                Name = gatewayResult.Name,
                Dob = gatewayResult.Dob,
                Gender = gatewayResult.Gender,
                Phone = gatewayResult.Phone,
                Email = gatewayResult.Email,
                CareOfPerson = gatewayResult.CareOfPerson,
                Landmark = gatewayResult.Landmark,
                House = gatewayResult.House,
                Street = gatewayResult.Street,
                Locality = gatewayResult.Locality,
                City = gatewayResult.City,
                District = gatewayResult.District,
                SubDistrict = gatewayResult.SubDistrict,
                PostOfficeName = gatewayResult.PostOfficeName,
                State = gatewayResult.State,
                Country = gatewayResult.Country,
                PinCode = gatewayResult.PinCode,
                FullAddress = gatewayResult.FullAddress,
                PhotoBase64 = gatewayResult.PhotoBase64,
                AadhaarPrint = gatewayResult.AadhaarPrint,
                TimeToLive = gatewayResult.TimeToLive,
                ErrorMessage = errorMessage,
            };
        }
    }
}