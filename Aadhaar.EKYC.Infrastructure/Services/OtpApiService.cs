using Aadhaar.EKYC.Infrastructure.Options;
using System.Text;

namespace Aadhaar.EKYC.Infrastructure.Services
{
    public class OtpApiService
    {
        private readonly HttpClient _httpClient;
        private readonly UidaiOptions _options;

        public OtpApiService(HttpClient httpClient, UidaiOptions options)
        {
            _httpClient = httpClient;
            _options = options;
        }

        public async Task<string> sendToUidaiAsync(string signedXml, string routeKey, bool isKycRequest = false)
        {
            if (string.IsNullOrWhiteSpace(routeKey))
                throw new InvalidOperationException("RouteKey missing");

            string url = isKycRequest ? _options.UseProxyEndPoint : _options.DirectEndPoint;

            string cleanedXml = signedXml.Replace("\r", "").Replace("\n", "").Trim();

            var dict = new Dictionary<string, string>
            {
                { "eXml", routeKey + cleanedXml }
            };

            using var content = new FormUrlEncodedContent(dict);

            var response = await _httpClient.PostAsync(url, content);

            return await response.Content.ReadAsStringAsync();
        }
    }
}