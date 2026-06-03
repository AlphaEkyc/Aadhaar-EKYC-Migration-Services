using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aadhaar.EKYC.Application.DTOs.OTP;
using Aadhaar.EKYC.Application.Interfaces;
using Aadhaar.EKYC.Domain.Entities;
using Aadhaar.EKYC.Domain.Enums;
using Aadhaar.EKYC.Application.Common;
using Microsoft.Extensions.Options;


namespace Aadhaar.EKYC.Application.Services
{
    public class EkycOTPService : IEkycOtpService
    {
        private readonly IAadhaarOtpRequestRepository _repository;
        private readonly IOtpGateway _otpGateway;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEkycTransactionLogRepository _logRepo;

        public EkycOTPService(
            IAadhaarOtpRequestRepository repository,
            IOtpGateway otpGateway,
            IUnitOfWork unitOfWork,
             IEkycTransactionLogRepository logRepo)
        {
            _repository = repository;
            _otpGateway = otpGateway;
            _unitOfWork = unitOfWork;
            _logRepo = logRepo;
        }
            public async Task<EkycOtpResponseDTO> RequestOtpAsync(EkycOtpRequestDto request)
            {
                Gaurd.AgainstNull(request, nameof(request));
                Gaurd.AgainstNUllorEmpty(request.AadhaarNumber, nameof(request.AadhaarNumber));
                Gaurd.AgainstNUllorEmpty(request.CustomerId, nameof(request.CustomerId));
         


                string transactionId = TransactionIdGenerator.Generate();

                AadhaarOtpRequest otpRequest = new AadhaarOtpRequest(request.AadhaarNumber, request.AadhaarIDType, request.CustomerId, request.UserDetailId,
                 transactionId);

                // await _repository.AddAsync(otpRequest);

                        string routeKey =
                           otpRequest.AadhaarIDType == AadhaarIDType.Aadhaar? otpRequest.AadhaarNumber.Substring(0, 2): "00";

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
                        RouteKey = "O" + routeKey
                    });

                    var log = EkycTransactionLog.Create(
                        request.AadhaarIDType.ToString(),
                        request.AadhaarNumber,
                        transactionId,
                        "OtpRequest",
                        "0004020000",
                        "0004020000",
                         "CUST001",                // CustomerId
                        "127.0.0.1"
                    );

                log.SetAdditionalData(
                      "OTP",                    // TransactionName
                    "SERVER01",               // ServerName
                         1,                      // TestOrPreproduction
                     "TERM001",                // TerminalId
                     "TEST_ORG",               // OrganizationName
                       "OTP",                    // TxnType
                     "APP123456",              // ApplicationTxnId
                         1,                 // CreatedBy (⚠️ change to long if DB bigint)
                         1                         // UserId
                         );

                log.SetOptionalFields(
                    vendorId: "VENDOR1",
                   userDetailId: 1001
                );

                // ✅ store request XML BEFORE saving
                log.RequestXml = gatewayResult.RequestXml;

                if (gatewayResult.IsSuccess)
                {
                    otpRequest.MarkSuccess();

                    log.MarkSuccess(
                    "SUCCESS",
                    DateTime.UtcNow,
                    gatewayResult.ResponseXml ?? gatewayResult.ErrorMessage
                    );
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

                return new EkycOtpResponseDTO
                {
                    TransactionId = otpRequest.TransactionId,
                    Status = otpRequest.Status,
                    Message = otpRequest.Status == OtpRequestStatus.Success
                        ? "OTP sent successfully"
                        : otpRequest.ErrorMessage
                };
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                Console.WriteLine(ex);
                throw;
            }
        }
    }
}
