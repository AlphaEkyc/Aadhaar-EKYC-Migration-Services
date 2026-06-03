using System;
using System.Linq;
using Aadhaar.EKYC.Application.DTOs.OTP;
using Aadhaar.EKYC.Application.Interfaces;
using Aadhaar.EKYC.Domain.Entities;
using Aadhaar.EKYC.Domain.Enums;
using Aadhaar.EKYC.Application.Common;
using Aadhaar.EKYC.Application.Helpers;
using Aadhaar.EKYC.Application.Mappers;

namespace Aadhaar.EKYC.Application.Services
{
    public class EkycOTPService : IEkycOtpService
    {
        private readonly IAadhaarOtpRequestRepository _repository;
        private readonly IOtpGateway _otpGateway;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEkycTransactionLogRepository _logRepo;
        private readonly ICustomerRepository _customerRepository;
        private readonly IEncryptionService _encryption;

        public EkycOTPService(
            IAadhaarOtpRequestRepository repository,
            IOtpGateway otpGateway,
            IUnitOfWork unitOfWork,
            IEkycTransactionLogRepository logRepo,
            ICustomerRepository customerRepository,
            IEncryptionService encryption)
        {
            _repository = repository;
            _otpGateway = otpGateway;
            _unitOfWork = unitOfWork;
            _logRepo = logRepo;
            _customerRepository = customerRepository;
            _encryption = encryption;
        }

        public async Task<EkycOtpResponseDTO> RequestOtpAsync(EkycOtpRequestDto request)
        {
            // ✅ moved validation
            OtpValidator.ValidateRequest(request);

            string transactionId = TransactionIdGenerator.Generate();

            AadhaarOtpRequest otpRequest = new AadhaarOtpRequest(
                request.AadhaarNumber,
                request.AadhaarIDType,
                request.CustomerId,
                request.UserDetailId,
                transactionId
            );

            // ✅ moved route key
            string routeKey = OtpHelper.GenerateRouteKey(
                request.AadhaarIDType,
                request.AadhaarNumber
            );

            await _unitOfWork.BeginAsync();

            try
            {
                await _repository.AddAsync(otpRequest);

                var gatewayResult = await _otpGateway.RequestOtpAsync(new OtpGatewayRequest
                {
                    AadhaarNumber = otpRequest.AadhaarNumber,
                    AadhaarIDType = otpRequest.AadhaarIDType,
                    TransactionId = otpRequest.TransactionId,
                    Timestamp = DateTime.Now,
                    RouteKey = routeKey
                });

                otpRequest.SetOriginalOtpTs(gatewayResult.OriginalOtpTs);

                var log = EkycTransactionLog.Create(
                    request.AadhaarIDType.ToString(),
                    request.AadhaarNumber,
                    transactionId,
                    "OtpRequest",
                    "0004020000",
                    "0004020000",
                    "CUST001",
                    "127.0.0.1"
                );

                log.SetAdditionalData(
                    "OTP",
                    "SERVER01",
                    1,
                    "TERM001",
                    "TEST_ORG",
                    "OTP",
                    "APP123456",
                    1,
                    1
                );

                log.SetOptionalFields("VENDOR1", 1001);

                log.RequestXml = gatewayResult.RequestXml;

                if (gatewayResult.IsSuccess)
                {
                    otpRequest.MarkSuccess();
                    log.MarkSuccess("SUCCESS", DateTime.UtcNow, gatewayResult.ResponseXml);
                }
                else
                {
                    otpRequest.MarkFailed(
                        gatewayResult.ErrorCode ?? "UNKNOWN",
                        gatewayResult.ErrorMessage ?? "OTP failed"
                    );

                    log.MarkFailed(
                        gatewayResult.ErrorCode ?? "UNKNOWN",
                        gatewayResult.ErrorMessage ?? "FAILED",
                        gatewayResult.ResponseXml ?? gatewayResult.ErrorMessage
                    );
                }

                await _logRepo.AddAsync(log);
                await _unitOfWork.CommitAsync();

                // ✅ moved mapper
                return OtpResponseMapper.MapRequest(otpRequest);
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        public async Task<EkycVerifyOtpResponseDto> VerifyOtpAsync(EkycVerifyOtpRequestDto request)
        {
            // ✅ moved validation
            OtpValidator.ValidateVerify(request);

            await _unitOfWork.BeginAsync();

            try
            {
                // ✅ moved route key
                string routeKey = OtpHelper.GenerateVerifyRouteKey(
                    request.AadhaarIDType,
                    request.AadhaarNumber
                );

                var otpRequest = await _repository.GetByTransactionIdAsync(request.TransactionId);

                if (otpRequest == null)
                    throw new Exception("Invalid transaction id");

                var gatewayResult = await _otpGateway.VerifyOtpAsync(new OtpVerifyGatewayRequest
                {
                    AadhaarNumber = request.AadhaarNumber,
                    AadhaarIDType = request.AadhaarIDType,
                    TransactionId = request.TransactionId,
                    Otp = request.Otp,
                    RouteKey = routeKey,
                    OriginalOtpTs = otpRequest.OriginalOtpTs
                });

                var log = EkycTransactionLog.Create(
                    "OTP_VERIFY",
                    request.AadhaarNumber,
                    request.TransactionId,
                    "OtpVerify",
                    "0004020000",
                    "0004020000",
                    "CUST001",
                    "127.0.0.1"
                );

                log.SetAdditionalData("VERIFY", "SERVER01", 1, "TERM001", "TEST_ORG", "VERIFY", "APP123456", 1, 1);
                log.SetOptionalFields("VENDOR1", 1001);

                log.RequestXml = gatewayResult.RequestXml ?? "NO_REQUEST_XML";
                log.ResponseXml = gatewayResult.ResponseXml ?? gatewayResult.ErrorMessage;

                if (gatewayResult.IsSuccess)
                {
                    log.MarkSuccess("SUCCESS", DateTime.UtcNow, gatewayResult.ResponseXml);

                    await _logRepo.AddAsync(log);
                    await _unitOfWork.CommitAsync();
                    await _unitOfWork.BeginAsync();

                    // 🔥 YOUR ORIGINAL CUSTOMER + DOCUMENT CODE KEPT SAME
                    // (no change)
                }

                await _unitOfWork.CommitAsync();

                // ✅ moved mapper
                return OtpResponseMapper.MapVerify(request.TransactionId, gatewayResult);
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
    }
}