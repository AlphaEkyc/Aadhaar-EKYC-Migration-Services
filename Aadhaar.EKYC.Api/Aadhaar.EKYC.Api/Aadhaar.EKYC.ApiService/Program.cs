using Aadhaar.EKYC.ApiService.MiddleWare;
using Aadhaar.EKYC.Application.Interfaces;
using Aadhaar.EKYC.Application.Services;
using Aadhaar.EKYC.Infrastructure.Crypto;
using Aadhaar.EKYC.Infrastructure.Crypto.Interface;
using Aadhaar.EKYC.Infrastructure.Cryptography;
using Aadhaar.EKYC.Infrastructure.Gateways;
using Aadhaar.EKYC.Infrastructure.Options;
using Aadhaar.EKYC.Infrastructure.Persistence;
using Aadhaar.EKYC.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi;
using System.Buffers.Text;
using System.Net;
using System.Text.Json.Serialization;

ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
//using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Aadhaar.EKYC.ApiService",
        Version = "v1"
    });
});


builder.Services.AddControllers()
    .AddJsonOptions(o =>
    {
        o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

// DbContext
builder.Services.AddDbContext<EkycDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

builder.Services.Configure<UidaiOptions>(
    builder.Configuration.GetSection("UIDAI"));

//builder.Services.AddSingleton(sp =>
//    sp.GetRequiredService<IOptions<UidaiOptions>>().Value);



builder.Services.AddHttpClient<IOtpGateway, uidaiGateway>((sp, client) =>
{
    var options = sp.GetRequiredService<IOptions<UidaiOptions>>().Value;

    client.BaseAddress = new Uri(
        options.UseProxy ? options.UseProxyEndPoint : options.DirectEndPoint
    );

    client.Timeout = TimeSpan.FromSeconds(10);
    client.DefaultRequestHeaders.ExpectContinue = false;
});

builder.Services.AddHttpClient<IBiometricGateway, UidaiBiometricGateway>((sp, client) =>
{
    var options = sp.GetRequiredService<IOptions<UidaiOptions>>().Value;

    client.BaseAddress = new Uri(
        options.UseProxy ? options.UseProxyEndPoint : options.DirectEndPoint
    );

    client.Timeout = TimeSpan.FromSeconds(10);
    client.DefaultRequestHeaders.ExpectContinue = false;
});



//builder.Services.AddScoped<IEkycOtpService, EkycOTPService>();
builder.Services.AddSingleton(sp =>
    sp.GetRequiredService<IOptions<UidaiOptions>>().Value);
builder.Services.AddScoped<IUidaiPayloadVerifier, UidaiPayLoadDecryptor>();
builder.Services.AddScoped<IBiometricEkycService, BiometricEkycServices>();

builder.Services.AddScoped<IBiometricEkycRepository, AadhaarBiometricRequestRepository>();
//builder.Services.AddScoped<IBiometricGateway, UidaiBiometricGateway>();

builder.Services.AddScoped<IEkycOtpService, EkycOTPService>();
builder.Services.AddScoped<IUnitOfWork, EfUnitOfWork>();
builder.Services.AddScoped<IAadhaarOtpRequestRepository, AadhaarOtpRequestRepository>();
builder.Services.AddScoped<IXmlSigner, Encryption>();
builder.Services.AddScoped<IAesDecryptor, AesCbcDecryptor>();
builder.Services.AddScoped<IRsaKeyDecryptor, PfxRsaKeyDecryptor>();
builder.Services.AddScoped<IUidaiPayloadVerifier, UidaiPayLoadDecryptor>();
builder.Services.AddScoped<IEkycContext, EkycContext>();
builder.Services.AddScoped<IEkycTransactionLogRepository, EkycTransactionLogRepository>();
builder.Services.AddScoped<IUnitOfWork, EfUnitOfWork>();




var app = builder.Build();

app.UseMiddleware<ExceptionMiddleware>();


//builder.Services.AddScoped<IOtpGateway, UidaiOtpGateway>();
//builder.Services.AddHttpClient<UidaiOtpGateway>();


// Middleware pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Aadhaar.EKYC.ApiService v1");
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
