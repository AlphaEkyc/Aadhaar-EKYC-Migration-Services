
using Aadhaar.EKYC.ApiService.MiddleWare;
using Aadhaar.EKYC.Application.Interfaces;
using Aadhaar.EKYC.Application.Services;
using Aadhaar.EKYC.Infrastructure.Crypto;
using Aadhaar.EKYC.Infrastructure.Crypto.Interface;
using Aadhaar.EKYC.Infrastructure.Cryptography;
using Aadhaar.EKYC.Infrastructure.Gateways;
using Aadhaar.EKYC.Infrastructure.Options;
using Aadhaar.EKYC.Infrastructure.Parsers;
using Aadhaar.EKYC.Infrastructure.Persistence;
using Aadhaar.EKYC.Infrastructure.Repositories;
using Aadhaar.EKYC.Infrastructure.Builders;
using Aadhaar.EKYC.Infrastructure.Services;

using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Text.Json.Serialization;

ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

var builder = WebApplication.CreateBuilder(args);

//
// Controllers
//
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp",
        policy =>
        {
            policy.WithOrigins("http://localhost:5173")
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});


builder.Services.AddControllers()
.AddJsonOptions(o =>
{
    o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

//
// Swagger
//
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//
// Database
//
builder.Services.AddDbContext<EkycDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
);

//
// UIDAI Config
//
builder.Services.Configure<UidaiOptions>(
    builder.Configuration.GetSection("UIDAI")
);

//
// XML Signer
//
builder.Services.AddSingleton<IXmlSigner, XmlSigner>();

//
// ✅ FIXED: OTP Gateway (REMOVED HttpClient)
//
builder.Services.AddScoped<IOtpGateway, uidaiGateway>();

//
// ✅ Biometric Gateway
//
builder.Services.AddScoped<IBiometricGateway, UidaiBiometricGateway>();

//
// ✅ Split Services - OTP
//
builder.Services.AddScoped<OtpXmlBuilder>();
builder.Services.AddScoped<OtpAuthXmlBuilder>();
builder.Services.AddScoped<OtpEncryptionService>();
builder.Services.AddScoped<OtpResponseParser>();

//
// ✅ Split Services - Biometric
//
builder.Services.AddScoped<AuthXmlBuilder>();
builder.Services.AddScoped<KycXmlBuilder>();
builder.Services.AddScoped<UidaiResponseParser>();
builder.Services.AddScoped<PidDataParser>();

//
// ✅ Common Services
//
builder.Services.AddScoped<XmlSigningService>();

//
// ✅ HttpClient ONLY where needed
//
builder.Services.AddHttpClient<OtpApiService>();
builder.Services.AddHttpClient<UidaiApiService>();

//
// Application Services
//
builder.Services.AddScoped<IEkycOtpService, EkycOTPService>();
builder.Services.AddScoped<IUnitOfWork, EfUnitOfWork>();
builder.Services.AddScoped<IAadhaarOtpRequestRepository, AadhaarOtpRequestRepository>();
builder.Services.AddScoped<IEkycTransactionLogRepository, EkycTransactionLogRepository>();
builder.Services.AddScoped<IEncryptionService, HybridEncryptionService>();
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<IEkycContext, EkycContext>();

//
// Biometric Services
//
builder.Services.AddScoped<IBiometricEkycService, BiometricEkycServices>();
builder.Services.AddScoped<IBiometricEkycRepository, AadhaarBiometricRequestRepository>();

//
// Crypto Services
//
builder.Services.AddScoped<IAesDecryptor, AesCbcDecryptor>();
builder.Services.AddScoped<IRsaKeyDecryptor, PfxRsaKeyDecryptor>();
builder.Services.AddScoped<IUidaiPayloadVerifier, UidaiPayLoadDecryptor>();

//
// Optional: direct access to UidaiOptions
//
builder.Services.AddScoped(sp =>
    sp.GetRequiredService<
        Microsoft.Extensions.Options.IOptions<UidaiOptions>>().Value
);

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

var app = builder.Build();


app.UseMiddleware<ExceptionMiddleware>();

//
// Swagger
//
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//
// Pipeline
//

app.UseCors("AllowReactApp");
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();