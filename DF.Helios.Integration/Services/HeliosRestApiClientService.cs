using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using DF.Helios.Integration.BL;
using DF.Helios.Integration.Settings;
using Microsoft.Extensions.Logging;

namespace DF.Helios.Integration.Services
{
    public class HeliosRestApiClientService
    {
        private readonly HeliosApiSettings _settings;
        private readonly HttpClient _httpClient;
        private string? _bearerToken;
        private DateTime _tokenValidTill = DateTime.MinValue;
        private ILogger<HeliosRestApiClientService> _logger;

        public HeliosRestApiClientService(
            HeliosApiSettings settings,
            ILogger<HeliosRestApiClientService> logger
            )
        {
            _settings = settings;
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
        /// <param name="force">true if omit saved token</param>
        private async Task EnsureHttpConnection(bool force)
        {
            // Check if the bearer token is already set and not empty
            if (!force && !string.IsNullOrEmpty(_bearerToken) && DateTime.Now < this._tokenValidTill)
            {
                return;
            }

            bool needcall = true;
            int retrycounter = 0;
            while (needcall && retrycounter < 5)
            {
                try
                {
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

                    var responseBody = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(responseBody);
                    this._bearerToken = doc.RootElement.GetProperty("access_token").GetString();
                    this._tokenValidTill = DateTime.Now.AddMinutes(5);

                    _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _bearerToken);
                    needcall = false;
                }
                catch (HttpRequestException httpex)
                {
                    if (httpex.StatusCode == (HttpStatusCode)401)
                    {
                        retrycounter++;
                        this._logger.LogWarning($"Auth call failed with http 401 [{retrycounter} times]");
                        await Task.Delay(500);
                    }
                    else
                    {
                        throw new Exception($"Authorization failed with status code {httpex.StatusCode}");
                    }
                }
            }
            if (needcall)
            {
                throw new HeliosAuthException($"Helios Auth Failed {retrycounter}x times in row");
            }
        }

        /// <summary>
        /// Example method for calling a protected endpoint using Bearer token.
        /// </summary>
        /// <param name="endpoint">url to call</param>
        public async Task<TResponse> CallProtectedApiAsync<TResponse>(string endpoint)
        {
            await EnsureHttpConnection(false);

            int retrycounter = 0;
            HttpResponseMessage? response = null;

            while (retrycounter < 5)
            {
                try
                {
                    var realUrl = new Uri(_httpClient.BaseAddress, endpoint);
                    this._logger.LogInformation("Calling protected API endpoint: {realUrl}", realUrl);
                    response = await _httpClient.GetAsync(endpoint);
                    this._logger.LogDebug("call done");

                    response.EnsureSuccessStatusCode();

                    return await response.Content.ReadFromJsonAsync<TResponse>();
                }
                catch (HttpRequestException httpex)
                {
                    if (httpex.StatusCode == (HttpStatusCode)401)
                    {
                        retrycounter++;
                        this._logger.LogWarning($"Auth call failed with http 401 [{retrycounter} times]");
                        await Task.Delay(500);
                        await EnsureHttpConnection(true);
                    }
                    else
                    {
                        if (response != null)
                        {
                            throw new Exception($"Http Exception when calling Helios.GET {response.StatusCode}:{await response.Content.ReadAsStringAsync()}", httpex);
                        }
                        else
                        {
                            throw new Exception($"Http Exception when calling Helios.GET", httpex);
                        }

                    }
                }
            }
            throw new HeliosAuthException($"Helios Auth Failed {retrycounter}x times in row");
        }

        /// <summary>
        /// Example method for calling a protected endpoint using Bearer token - http post method.
        /// </summary>
        /// <param name="endpoint">url to call</param>
        /// <param name="payload">dto to transfer</param>
        public async Task<TResponse> PostToProtectedApiAsync<TRequest, TResponse>(string endpoint, TRequest payload)
        {
            await EnsureHttpConnection(false);

            int retrycounter = 0;
            HttpResponseMessage? response = null;

            while (retrycounter < 5)
            {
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
                    if (httpex.StatusCode == (HttpStatusCode)401)
                    {
                        retrycounter++;
                        this._logger.LogWarning($"Auth call failed with http 401 [{retrycounter} times]");
                        await Task.Delay(500);
                        await EnsureHttpConnection(true);
                    }
                    else
                    {
                        if (response != null)
                        {
                            throw new Exception($"Http Exception when calling Helios.POST {response.StatusCode}:{await response.Content.ReadAsStringAsync()}", httpex);
                        }
                        else
                        {
                            throw new Exception($"Http Exception when calling Helios.POST", httpex);
                        }
                    }
                }
            }
            throw new HeliosAuthException($"Helios Post call Failed {retrycounter}x times in row");
        }

        /// <summary>
        /// Example method for calling a protected endpoint using Bearer token - http put method.
        /// </summary>
        /// <param name="endpoint">url to call</param>
        /// <param name="payload">dto to transfer</param>
        public async Task<TResponse> PutToProtectedApiAsync<TRequest, TResponse>(string endpoint, TRequest payload)
        {
            HttpResponseMessage? response = null;
            int retrycounter = 0;

            while (retrycounter < 5)
            {
                try
                {
                    await EnsureHttpConnection(false);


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
                    if (httpex.StatusCode == (HttpStatusCode)401)
                    {
                        retrycounter++;
                        this._logger.LogWarning($"Auth call failed with http 401 [{retrycounter} times]");
                        await Task.Delay(500);
                        await EnsureHttpConnection(true);
                    }
                    else
                    {
                        if (response != null)
                        {
                            throw new Exception($"Http Exception when calling Helios.PUT {response.StatusCode}:{await response.Content.ReadAsStringAsync()}", httpex);
                        }
                        else
                        {
                            throw new Exception($"Http Exception when calling Helios.PUT", httpex);
                        }
                    }
                }
            }
            throw new HeliosAuthException($"Helios Put call Failed {retrycounter}x times in row");
        }
    }
}