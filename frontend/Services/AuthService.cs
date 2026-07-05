using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;
using LendingSystem.Frontend.Models.Responses;
using LendingSystem.Frontend.State;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Http;

namespace LendingSystem.Frontend.Services
{
    public sealed class AuthService
    {
        private readonly ApiClient _apiClient;
        private readonly AuthState _authState;
        private readonly NavigationManager _navigation;
        private readonly PersistentComponentState _persistentState;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuthService(
            ApiClient apiClient, 
            AuthState authState, 
            NavigationManager navigation,
            PersistentComponentState persistentState,
            IHttpContextAccessor httpContextAccessor)
        {
            _apiClient = apiClient;
            _authState = authState;
            _navigation = navigation;
            _persistentState = persistentState;
            _httpContextAccessor = httpContextAccessor;
        }

        /// <summary>
        /// Rebuilds the UI session from the secure auth cookie and /auth/me.
        /// The JWT never goes to browser storage or to JavaScript.
        /// </summary>
        public async Task<bool> InitializeSessionAsync()
        {
            if (_persistentState.TryTakeFromJson<MeResponse>("session_state", out var restoredProfile))
            {
                if (restoredProfile != null)
                {
                    _authState.Login(
                        token:               restoredProfile.Token
                                             ?? _httpContextAccessor.HttpContext?.Request.Cookies["LendingSystem.Auth"]
                                             ?? string.Empty,
                        userId:              restoredProfile.UserId,
                        role:                restoredProfile.Role,
                        fullName:            restoredProfile.FullName,
                        email:               restoredProfile.Email,
                        permissions:         restoredProfile.Permissions,
                        defaultLandingRoute: restoredProfile.DefaultLandingRoute,
                        routes:              restoredProfile.Routes
                    );
                    return true;
                }
            }

            var context = _httpContextAccessor.HttpContext;
            var token = context?.Request.Cookies["LendingSystem.Auth"];
            if (!string.IsNullOrWhiteSpace(token))
            {
                try
                {
                    using var request = new HttpRequestMessage(HttpMethod.Get, "auth/me");
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    var response = await _apiClient.SendAsync(request, skipAutomaticAuth: true);

                    if (!response.IsSuccessStatusCode)
                    {
                        _authState.Logout();
                        return false;
                    }

                    var me = await response.Content.ReadFromJsonAsync<MeResponse>();
                    if (me == null)
                    {
                        _authState.Logout();
                        return false;
                    }

                    _authState.Login(
                        token:               token,
                        userId:              me.UserId,
                        role:                me.Role,
                        fullName:            me.FullName,
                        email:               me.Email,
                        permissions:         me.Permissions,
                        defaultLandingRoute: me.DefaultLandingRoute,
                        routes:              me.Routes
                    );

                    _persistentState.RegisterOnPersisting(() =>
                    {
                        _persistentState.PersistAsJson("session_state", me with { Token = null });
                        return Task.CompletedTask;
                    });

                    return true;
                }
                catch
                {
                    _authState.Logout();
                    return false;
                }
            }

            _authState.Logout();
            return false;
        }

        public async Task<string?> LoginAsync(string email, string password)
        {
            await Task.CompletedTask;
            return "El login ahora debe enviarse como POST real del navegador para que la cookie segura llegue al cliente.";
        }

        public Task Logout()
        {
            _authState.Logout();
            _navigation.NavigateTo("/bff/logout", forceLoad: true);
            return Task.CompletedTask;
        }

        private sealed record MeResponse(
            Guid UserId,
            string FullName,
            string Email,
            Guid? TenantId,
            string Role,
            string? Token,
            System.Collections.Generic.List<string> Permissions,
            string DefaultLandingRoute,
            System.Collections.Generic.List<LendingSystem.Frontend.Models.Responses.RouteDto> Routes
        );
    }
}
