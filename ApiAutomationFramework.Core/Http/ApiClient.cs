namespace ApiAutomationFramework.Core.Http
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Linq;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Text;
    using System.Threading.Tasks;
    using ApiAutomationFramework.Core.Configuration;
    using ApiAutomationFramework.Core.Configuration.Models;
    using ApiAutomationFramework.Core.Utilities.Logging;
    using Newtonsoft.Json;

    public class ApiClient : IDisposable
    {
        private readonly HttpClient _httpClient;
        private readonly EnvironmentConfig _config;
        private string _authToken;

        public ApiClient()
        {
            _config = ConfigManager.Instance.GetCurrentEnvironment();
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri(_config.BaseUrl),
                Timeout = TimeSpan.FromSeconds(_config.Timeout)
            };

            SetupAuthentication().Wait();
        }

        private async Task SetupAuthentication()
        {
            if (_config.Auth == null) return;

            switch (_config.Auth.Type?.ToLower())
            {
                case "basic":
                    var credentials = Convert.ToBase64String(
                        Encoding.ASCII.GetBytes($"{_config.Auth.Username}:{_config.Auth.Password}"));
                    _httpClient.DefaultRequestHeaders.Authorization =
                        new AuthenticationHeaderValue("Basic", credentials);
                    break;

                case "bearer":
                    _authToken = await GetOAuthToken();
                    _httpClient.DefaultRequestHeaders.Authorization =
                        new AuthenticationHeaderValue("Bearer", _authToken);
                    break;

                case "apikey":
                    _httpClient.DefaultRequestHeaders.Add("X-API-Key", _config.Auth.ApiKey);
                    break;
            }
        }

        private async Task<string> GetOAuthToken()
        {
            using var tokenClient = new HttpClient();
            var content = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("grant_type", "client_credentials"),
                new KeyValuePair<string, string>("client_id", _config.Auth.ClientId),
                new KeyValuePair<string, string>("client_secret", _config.Auth.ClientSecret)
            });

            var response = await tokenClient.PostAsync(_config.Auth.TokenEndpoint, content);
            var responseBody = await response.Content.ReadAsStringAsync();
            var tokenResponse = JsonConvert.DeserializeObject<dynamic>(responseBody);
            return tokenResponse.access_token;
        }

        public async Task<ApiResponse> SendAsync(ApiRequest request)
        {
            HttpRequestMessage httpRequest = null;
            HttpResponseMessage httpResponse = null;
            string requestBody = null;
            string responseBody = null;
            var stopwatch = Stopwatch.StartNew();

            try
            {
                httpRequest = request.Build();

                if (request.Body != null)
                {
                    requestBody = JsonConvert.SerializeObject(request.Body, Formatting.Indented);
                }

                LogManager.LogRequest(httpRequest, requestBody);

                httpResponse = await _httpClient.SendAsync(httpRequest);
                responseBody = await httpResponse.Content.ReadAsStringAsync();
                stopwatch.Stop();

                LogManager.LogResponse(httpResponse, responseBody);

                return new ApiResponse
                {
                    StatusCode = httpResponse.StatusCode,
                    Headers = httpResponse.Headers.ToDictionary(h => h.Key, h => h.Value.FirstOrDefault()),
                    Body = responseBody,
                    IsSuccess = httpResponse.IsSuccessStatusCode,
                    ResponseTimeMs = stopwatch.ElapsedMilliseconds
                };
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                LogManager.LogError($"API request failed: {ex.Message}", ex);
                throw new ApiException("API request failed", ex, httpResponse);
            }
        }

        public void Dispose()
        {
            _httpClient?.Dispose();
        }
    }
}
