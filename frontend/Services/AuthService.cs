using System;
using System.Net.Http.Json;
using System.Threading.Tasks;
using LendingSystem.Frontend.Models.Requests;
using LendingSystem.Frontend.Models.Responses;
using LendingSystem.Frontend.State;

namespace LendingSystem.Frontend.Services
{
    public sealed class AuthService
    {
        private readonly ApiClient _apiClient;
        private readonly AuthState _authState;

        public AuthService(ApiClient apiClient, AuthState authState)
        {
            _apiClient = apiClient;
            _authState = authState;
        }

        public async Task<string?> LoginAsync(string email, string password)
        {
            try
            {
                var request = new LoginRequest(email, password);
                var response = await _apiClient.PostAsJsonAsync("auth/login", request);

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
                    if (result != null)
                    {
                        _authState.Login(
                            result.Token,
                            result.UserId,
                            result.Role,
                            result.FullName,
                            result.Email,
                            result.Permissions,
                            result.DefaultLandingRoute,
                            result.Routes);
                        return null; // Retornar null indica éxito
                    }
                    return "No se pudo procesar la respuesta del servidor.";
                }
                else
                {
                    var errorData = await response.Content.ReadFromJsonAsync<ErrorResponse>();
                    return errorData?.Message ?? "Las credenciales son incorrectas.";
                }
            }
            catch (Exception)
            {
                return "No se pudo establecer conexión con el servidor backend.";
            }
        }

        public void Logout()
        {
            _authState.Logout();
        }
    }
}
