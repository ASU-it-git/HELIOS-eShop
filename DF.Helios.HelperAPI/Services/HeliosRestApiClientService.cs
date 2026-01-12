using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using DF.Helios.HelperAPI.Settings;
using Microsoft.Extensions.Options;

namespace DF.Helios.HelperAPI.Services
{
    public class HeliosRestApiClientService
    {
        private readonly HeliosApiSettings _settings;
        private readonly HttpClient _httpClient;
        private string _bearerToken;
        private DateTime _tokenValidTill = DateTime.MinValue;
        private ILogger<HeliosRestApiClientService> _logger;

        public HeliosRestApiClientService(
            IOptions<HeliosApiSettings> settings,
            ILogger<HeliosRestApiClientService> logger
            )
        {
            _settings = settings.Value;
            _logger = logger;

            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
            };

            _httpClient = new HttpClient(handler);
            _httpClient.BaseAddress = new Uri(_settings.BaseUrl);
        }

        /// <summary>
        /// Ensures HTTP connection and obtains Bearer token using username and password.
        /// </summary>
        private async Task EnsureHttpConnection()
        {
            // Check if the bearer token is already set and not empty
            if (!string.IsNullOrEmpty(_bearerToken) && DateTime.Now < this._tokenValidTill)
            {
                return;
            }

            /*var formData = new[]
            {
                new KeyValuePair<string, string>("grant_type", "password"),
                new KeyValuePair<string, string>("username", _settings.UserName),
                new KeyValuePair<string, string>("password", _settings.Password)
            };

            var content = new FormUrlEncodedContent(formData);
            content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/x-www-form-urlencoded");

            var fullTokenUrl = new Uri(_httpClient.BaseAddress, _settings.TokenEndpoint);
            Console.WriteLine($"Token URL: {fullTokenUrl}");

            var response = await _httpClient.PostAsync(_settings.TokenEndpoint, content);

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Failed to obtain token: {response.StatusCode}");
            }
*/
            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
            };
            var client = new HttpClient(handler);
            var request = new HttpRequestMessage(HttpMethod.Post, "https://localhost:4443/oauth/token");
            var collection = new List<KeyValuePair<string, string>>();
            collection.Add(new("username", "api"));
            collection.Add(new("password", "RákosníčeK2025*rÁk"));
            collection.Add(new("grant_type", "password"));
            var content = new FormUrlEncodedContent(collection);
            request.Content = content;
            var response = await client.SendAsync(request);
            response.EnsureSuccessStatusCode();
            Console.WriteLine(await response.Content.ReadAsStringAsync());


            var responseBody = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(responseBody);
            this._bearerToken = doc.RootElement.GetProperty("access_token").GetString();
            this._tokenValidTill = DateTime.Now.AddMinutes(5);

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _bearerToken);
        }

        /// <summary>
        /// Example method for calling a protected endpoint using Bearer token.
        /// </summary>
        /// <param name="endpoint">url to call</param>
        public async Task<TResponse> CallProtectedApiAsync<TResponse>(string endpoint)
        {
            await EnsureHttpConnection();

            var realUrl = new Uri(_httpClient.BaseAddress, endpoint);
            this._logger.LogInformation("Calling protected API endpoint: {realUrl}", realUrl);
            var response = await _httpClient.GetAsync(endpoint);
            this._logger.LogDebug("call done");

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<TResponse>();
        }

        /// <summary>
        /// Example method for calling a protected endpoint using Bearer token - http post method.
        /// </summary>
        /// <param name="endpoint">url to call</param>
        /// <param name="payload">dto to transfer</param>
        public async Task<TResponse> PostToProtectedApiAsync<TRequest, TResponse>(string endpoint, TRequest payload)
        {
            await EnsureHttpConnection();

            HttpResponseMessage? response = null;
            try
            {
                var realUrl = new Uri(_httpClient.BaseAddress, endpoint);
                this._logger.LogInformation("Calling (http post) protected API endpoint: {realUrl}", realUrl);
                using (StringContent payloadContent = new StringContent(System.Text.Json.JsonSerializer.Serialize(payload), new MediaTypeHeaderValue("application/json")))
                {
                    this._logger.LogInformation($"posting:{System.Text.Json.JsonSerializer.Serialize(payload)}");
                    response = await _httpClient.PostAsync(endpoint, payloadContent);
                }
                this._logger.LogDebug("call done");

                response.EnsureSuccessStatusCode();

                return await response.Content.ReadFromJsonAsync<TResponse>();
            }
            catch (HttpRequestException httpex)
            {
                if (response == null) { throw; }
                throw new Exception($"Http Exception {response.StatusCode}:{await response.Content.ReadAsStringAsync()}", httpex);
            }
        }

        /// <summary>
        /// Example method for calling a protected endpoint using Bearer token - http put method.
        /// </summary>
        /// <param name="endpoint">url to call</param>
        /// <param name="payload">dto to transfer</param>
        public async Task<TResponse> PutToProtectedApiAsync<TRequest, TResponse>(string endpoint, TRequest payload)
        {
            HttpResponseMessage? response = null;
            try
            {
                await EnsureHttpConnection();


                var realUrl = new Uri(_httpClient.BaseAddress, endpoint);
                this._logger.LogInformation("Calling (http post) protected API endpoint: {realUrl}", realUrl);
                using (StringContent payloadContent = new StringContent(System.Text.Json.JsonSerializer.Serialize(payload), new MediaTypeHeaderValue("application/json")))
                {
                    this._logger.LogInformation($"puting:{System.Text.Json.JsonSerializer.Serialize(payload)}");
                    response = await _httpClient.PutAsync(endpoint, payloadContent);
                }
                this._logger.LogDebug("call done");

                response.EnsureSuccessStatusCode();

                return await response.Content.ReadFromJsonAsync<TResponse>();
            }
            catch (HttpRequestException httpex)
            {
                if (response == null) { throw; }
                throw new Exception($"Http Exception {response.StatusCode}:{await response.Content.ReadAsStringAsync()}", httpex);
            }
        }
    }
}