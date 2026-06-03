using Aadhaar.EKYC.Application.Common;
using Aadhaar.EKYC.Application.DTOs;
using Aadhaar.EKYC.Application.DTOs.Biometric;
using Aadhaar.EKYC.Application.Interfaces;
using Aadhaar.EKYC.Domain.Entities;
using Aadhaar.EKYC.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
namespace Aadhaar.EKYC.Application.Services
{
    public sealed class BiometricEkycServices : IBiometricEkycService
    {
        private readonly IBiometricEkycRepository _repository;
        private readonly IBiometricGateway _biometricGateway;
        private readonly IEkycTransactionLogRepository _logRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEkycContext _context;

        public BiometricEkycServices(
     IBiometricEkycRepository repository,
     IBiometricGateway biometricGateway,
     IEkycTransactionLogRepository logRepo,
     IEkycContext context,
     IUnitOfWork unitOfWork)   // ✅ add this
        {
            _repository = repository;
            _biometricGateway = biometricGateway;
            _logRepo = logRepo;
            _context = context;
            _unitOfWork = unitOfWork;
        }

        public async Task<EkycBiometricResponseDto> ProcessAsync(EkycBiometricRequestDto request)
        {
            Gaurd.AgainstNull(request, nameof(request));
            Gaurd.AgainstNUllorEmpty(request.AadhaarNumber, nameof(request.AadhaarNumber));
            Gaurd.AgainstNUllorEmpty(request.CustomerId, nameof(request.CustomerId));

            //Gaurd.AgainstInvalid(
            //    !Enum.IsDefined(typeof(BiometricType), request.BiometricType),
            //    nameof(request.BiometricType));
            if (string.IsNullOrWhiteSpace(request.RdsId) ||
        string.IsNullOrWhiteSpace(request.RdsVersion) ||
        string.IsNullOrWhiteSpace(request.DpId) ||
        string.IsNullOrWhiteSpace(request.Dc) ||
        string.IsNullOrWhiteSpace(request.Mi) ||
        string.IsNullOrWhiteSpace(request.Mc) ||
        string.IsNullOrWhiteSpace(request.Ci))
            {
                throw new ArgumentException("Device metadata missing");
            }

            if (string.IsNullOrEmpty(request.EncryptedPid) ||
        string.IsNullOrEmpty(request.EncryptedSessionkey) ||
        string.IsNullOrEmpty(request.Hmac))
            {
                throw new ArgumentException("Biometric device data missing");
            }


            //string transactionId = Guid.NewGuid().ToString("N");
            string transactionId = TransactionIdGenerator.Generate();
            //string routeKey = "B" + request.AadhaarNumber.Substring(0, 2);
            if (request.AadhaarNumber.Length < 2)
                throw new ArgumentException("Invalid Aadhaar number");

            string routeKey = "B" + request.AadhaarNumber.Substring(0, 2);

            var log = EkycTransactionLog.Create(
       request.AadhaarIDType.ToString(),
       request.AadhaarNumber,
       transactionId,
       "BiometricEKYC",
       _context.KUACode,
       _context.SUBKUACode,
       request.CustomerId,
       request.IPAddress ?? "127.0.0.1"
   );

            log.SetAdditionalData(
        "BIOMETRIC",
        "SERVER01",
        1,
        "TERM001",
        "YOUR_ORG",
        "BIOMETRIC",
        transactionId,
        1,
        1
    );
            log.SetOptionalFields(
       vendorId: "VENDOR1",
       userDetailId: 1001
   //userDetailId: request.UserdetailId
   );




            AadhaarBiometricRequest entity =
      AadhaarBiometricRequest.Create(
          request.AadhaarNumber,
          request.AadhaarIDType,
          request.BiometricType,
          transactionId,

          request.RdsId!,
          request.RdsVersion!,
          request.DpId!,
          request.Dc!,
          request.Mi!,
          request.Mc!,
          request.Ci!,

          request.EncryptedPid!,
          request.EncryptedSessionkey!,
          request.Hmac!
      );


            BiometricGatewayRequest gatewayRequest =
           BiometricGatewayRequest.From(entity, request);

            gatewayRequest.RouteKey = routeKey;

            //BiometricGatewayResult gatewayResult =
            //    await _biometricGateway.sendAsync(gatewayRequest);
            BiometricGatewayResult gatewayResult;

            try
            {
                Console.WriteLine("Before Gateway Call");

                gatewayResult = await _biometricGateway.sendAsync(gatewayRequest);

                Console.WriteLine("After Gateway Call");
            }
            catch (Exception ex)
            {
                Console.WriteLine("GATEWAY ERROR: " + ex.Message);

                // 🔥 mark failure
                entity.MarkFailed("EXCEPTION", ex.Message);

                log.MarkFailed(
                    "EXCEPTION",
                    ex.Message,
                    null
                );

                // 🔥 SAVE EVEN IF FAILED
                await _unitOfWork.BeginAsync();

                await _repository.AddAsync(entity);
                await _logRepo.AddAsync(log);

                await _unitOfWork.CommitAsync();

                return new EkycBiometricResponseDto
                {
                    TransactionId = transactionId,
                    Status = "FAILED",
                    ErrorMessage = ex.Message
                };
            }

            log.RequestXml = gatewayResult.RequestXml;
            log.ResponseXml = gatewayResult.ResponseXml;

            if (gatewayResult.IsSuccess)
            {
                entity.MarkSuccess(
           gatewayResult.UidaiResponseCode,
           gatewayResult.UidaiResponseTimestamp);

                log.MarkSuccess(
                    gatewayResult.UidaiResponseCode ?? "SUCCESS",
                    gatewayResult.UidaiResponseTimestamp,
                    gatewayResult.ResponseXml
                );
            }
            else
            {
                entity.MarkFailed(
          gatewayResult.ErrorCode,
          gatewayResult.ErrorMessage);

                log.MarkFailed(
                    gatewayResult.ErrorCode ?? "UNKNOWN",
                    gatewayResult.ErrorMessage ?? "FAILED",
                    gatewayResult.ResponseXml
                );
            }

            await _unitOfWork.BeginAsync();

            await _repository.AddAsync(entity);
            await _logRepo.AddAsync(log);

            await _unitOfWork.CommitAsync();

            return new EkycBiometricResponseDto
            {
                TransactionId = transactionId,
                Status = entity.Status.ToString(),
                ErrorMessage = entity.ErrorMessage,
                Message = entity.Message
            };
        }
    }

}
