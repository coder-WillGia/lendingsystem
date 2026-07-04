using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Threading.Tasks;
using LendingSystem.Frontend.Models.Requests;
using LendingSystem.Frontend.Models.Responses;

namespace LendingSystem.Frontend.Services
{
    public sealed class SuperAdminTenantService
    {
        private readonly ApiClient _apiClient;

        public SuperAdminTenantService(ApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public async Task<(List<TenantWithAdminResponse>? Tenants, string? Error)> GetTenantsAsync()
        {
            try
            {
                var response = await _apiClient.GetAsync("api/v1/superadmin/tenants");
                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    return (null, "UNAUTHORIZED");
                }
                if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
                {
                    return (null, "FORBIDDEN");
                }

                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadFromJsonAsync<List<TenantWithAdminResponse>>();
                    return (data, null);
                }

                var errorData = await response.Content.ReadFromJsonAsync<ErrorResponse>();
                return (null, errorData?.Message ?? "Error en el servidor backend.");
            }
            catch (Exception)
            {
                return (null, "No se pudo establecer conexión con el servidor backend.");
            }
        }

        public async Task<(TenantDetailResponse? Tenant, string? Error)> GetTenantDetailAsync(Guid id)
        {
            try
            {
                var response = await _apiClient.GetAsync($"api/v1/superadmin/tenants/{id}");
                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    return (null, "UNAUTHORIZED");
                }
                if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
                {
                    return (null, "FORBIDDEN");
                }

                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadFromJsonAsync<TenantDetailResponse>();
                    return (data, null);
                }

                var errorData = await response.Content.ReadFromJsonAsync<ErrorResponse>();
                return (null, errorData?.Message ?? "Error en el servidor backend.");
            }
            catch (Exception)
            {
                return (null, "No se pudo establecer conexión con el servidor backend.");
            }
        }

        public async Task<string?> CreateTenantAsync(CreateTenantWithAdminRequest request)
        {
            try
            {
                var response = await _apiClient.PostAsJsonAsync("api/v1/superadmin/tenants", request);
                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    return "UNAUTHORIZED";
                }
                if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
                {
                    return "FORBIDDEN";
                }

                if (response.IsSuccessStatusCode)
                {
                    return null; // Null indicates success
                }

                var errorData = await response.Content.ReadFromJsonAsync<ErrorResponse>();
                return errorData?.Message ?? "Error en el servidor backend.";
            }
            catch (Exception)
            {
                return "No se pudo establecer conexión con el servidor backend.";
            }
        }

        public async Task<string?> AddAdminToTenantAsync(CreateTenantAdminRequest request)
        {
            try
            {
                var response = await _apiClient.PostAsJsonAsync("api/v1/platform/users", request);
                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    return "UNAUTHORIZED";
                }
                if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
                {
                    return "FORBIDDEN";
                }

                if (response.IsSuccessStatusCode)
                {
                    return null; // Null indicates success
                }

                var errorData = await response.Content.ReadFromJsonAsync<ErrorResponse>();
                return errorData?.Message ?? "Error en el servidor backend.";
            }
            catch (Exception)
            {
                return "No se pudo establecer conexión con el servidor backend.";
            }
    }
}
}
