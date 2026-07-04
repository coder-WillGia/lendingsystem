using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;
using LendingSystem.Frontend.State;

namespace LendingSystem.Frontend.Services
{
    public sealed class ApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly AuthState _authState;

        public ApiClient(HttpClient httpClient, AuthState authState)
        {
            _httpClient = httpClient;
            _authState = authState;
        }

        private void AppendAuthHeader()
        {
            if (_authState.IsAuthenticated && !string.IsNullOrEmpty(_authState.Token))
            {
                _httpClient.DefaultRequestHeaders.Authorization = 
                    new AuthenticationHeaderValue("Bearer", _authState.Token);
            }
            else
            {
                _httpClient.DefaultRequestHeaders.Authorization = null;
            }
        }

        public async Task<HttpResponseMessage> GetAsync(string url)
        {
            AppendAuthHeader();
            return await _httpClient.GetAsync(url);
        }

        public async Task<HttpResponseMessage> PostAsJsonAsync<TValue>(string url, TValue value)
        {
            AppendAuthHeader();
            return await _httpClient.PostAsJsonAsync(url, value);
        }

        public async Task<HttpResponseMessage> PutAsJsonAsync<TValue>(string url, TValue value)
        {
            AppendAuthHeader();
            return await _httpClient.PutAsJsonAsync(url, value);
        }

        public async Task<HttpResponseMessage> DeleteAsync(string url)
        {
            AppendAuthHeader();
            return await _httpClient.DeleteAsync(url);
        }
    }
}
