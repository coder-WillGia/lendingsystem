using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;
using LendingSystem.Frontend.State;
using Microsoft.AspNetCore.Http;

namespace LendingSystem.Frontend.Services
{
    public sealed class ApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly AuthState _authState;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public string BaseUrl => _httpClient.BaseAddress?.ToString() ?? string.Empty;

        public ApiClient(
            HttpClient httpClient, 
            AuthState authState, 
            IHttpContextAccessor httpContextAccessor)
        {
            _httpClient = httpClient;
            _authState = authState;
            _httpContextAccessor = httpContextAccessor;
        }

        private void AppendAuthHeaderAndCookies()
        {
            _httpClient.DefaultRequestHeaders.Authorization = null;

            var context = _httpContextAccessor.HttpContext;
            var cookieToken = context?.Request.Cookies["LendingSystem.Auth"];
            if (!string.IsNullOrWhiteSpace(cookieToken))
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", cookieToken);
                return;
            }

            if (_authState.IsAuthenticated && !string.IsNullOrEmpty(_authState.Token))
            {
                _httpClient.DefaultRequestHeaders.Authorization = 
                    new AuthenticationHeaderValue("Bearer", _authState.Token);
            }
        }

        public async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, bool skipAutomaticAuth = false)
        {
            if (!skipAutomaticAuth)
            {
                AppendAuthHeaderAndCookies();
            }

            return await _httpClient.SendAsync(request);
        }

        public async Task<HttpResponseMessage> GetAsync(string url)
        {
            AppendAuthHeaderAndCookies();
            return await _httpClient.GetAsync(url);
        }

        public async Task<HttpResponseMessage> PostAsJsonAsync<TValue>(string url, TValue value)
        {
            AppendAuthHeaderAndCookies();
            return await _httpClient.PostAsJsonAsync(url, value);
        }

        public async Task<HttpResponseMessage> PutAsJsonAsync<TValue>(string url, TValue value)
        {
            AppendAuthHeaderAndCookies();
            return await _httpClient.PutAsJsonAsync(url, value);
        }

        public async Task<HttpResponseMessage> DeleteAsync(string url)
        {
            AppendAuthHeaderAndCookies();
            return await _httpClient.DeleteAsync(url);
        }
    }
}
