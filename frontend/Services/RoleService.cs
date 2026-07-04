using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Threading.Tasks;
using LendingSystem.Frontend.Models.Responses;

namespace LendingSystem.Frontend.Services
{
    public sealed class RoleService
    {
        private readonly ApiClient _apiClient;

        public RoleService(ApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public async Task<(List<AssignableRoleResponse>? Roles, string? Error)> GetAssignableRolesAsync()
        {
            try
            {
                var response = await _apiClient.GetAsync("api/v1/auth/assignable-roles");
                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadFromJsonAsync<List<AssignableRoleResponse>>();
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
    }
}
