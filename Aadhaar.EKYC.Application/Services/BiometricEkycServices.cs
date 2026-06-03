using Aadhaar.EKYC.Application.Common;
using Aadhaar.EKYC.Application.DTOs;
using Aadhaar.EKYC.Application.DTOs.Biometric;
using Aadhaar.EKYC.Application.Interfaces;
using Aadhaar.EKYC.Application.Helpers;
using Aadhaar.EKYC.Application.Mappers;
using Aadhaar.EKYC.Domain.Entities;
using System;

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
            IUnitOfWork unitOfWork)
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

            // ✅ Validation moved
            BiometricValidator.Validate(request);

            // ✅ Transaction + RouteKey moved
            string transactionId = BiometricTransactionHelper.GenerateTransactionId();
            string routeKey = BiometricTransactionHelper.GenerateRouteKey(request.AadhaarNumber);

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

            BiometricGatewayResult gatewayResult;

            try
            {
                gatewayResult = await _biometricGateway.sendAsync(gatewayRequest);
            }
            catch (Exception ex)
            {
               entity.MarkFailed("EXCEPTION", ex.Message);

                log.MarkFailed("EXCEPTION", ex.Message, null);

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
                string errorMessage = gatewayResult.ErrorMessage;

                // 🔥 HANDLE FINGERPRINT MISMATCH HERE
                if (gatewayResult.ErrorCode == "300")
                {
                    errorMessage = "Fingerprint not matched";
                }

                entity.MarkFailed(
                    gatewayResult.ErrorCode,
                    errorMessage
                );

                log.MarkFailed(
                    gatewayResult.ErrorCode ?? "UNKNOWN",
                    errorMessage,
                    gatewayResult.ResponseXml
                );
            }

            await _unitOfWork.BeginAsync();
            await _repository.AddAsync(entity);
            await _logRepo.AddAsync(log);
            await _unitOfWork.CommitAsync();

            // ✅ Response mapping moved
            return BiometricResponseMapper.Map(
                gatewayResult,
                transactionId,
                entity.Status.ToString(),
                entity.ErrorMessage
            );
        }
    }
}