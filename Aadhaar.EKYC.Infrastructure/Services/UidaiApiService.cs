using Aadhaar.EKYC.Infrastructure.Options;
using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Aadhaar.EKYC.Infrastructure.Services
{
    public class UidaiApiService
    {
        private readonly HttpClient _httpClient;
        private readonly UidaiOptions _options;

        public UidaiApiService(HttpClient httpClient, UidaiOptions options)
        {
            _httpClient = httpClient;
            _options = options;
        }

        public async Task<string> SendAsyncUidai(string signedXml, string routeKey)
        {
            if (string.IsNullOrWhiteSpace(routeKey))
                throw new InvalidOperationException("RouteKey missing for biometric eKYC");

            string postData =
                "eXml=" + Uri.EscapeDataString(routeKey + signedXml);

            using var content = new StringContent(
                postData,
                Encoding.UTF8,
                "application/x-www-form-urlencoded"
            );

            string url = _options.UseProxyEndPoint;

            Console.WriteLine("===== NSDL BIOMETRIC REQUEST =====");
            Console.WriteLine("URL: " + url);
            Console.WriteLine("RouteKey: " + routeKey);
            Console.WriteLine("Payload Length: " + postData.Length);
            Console.WriteLine("===== END REQUEST =====");

            HttpResponseMessage response = await _httpClient.PostAsync(url, content);
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadAsStringAsync();
        }
    }
}