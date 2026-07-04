using System;
using System.Collections.Generic;
using LendingSystem.Frontend.Models.Responses;

namespace LendingSystem.Frontend.State
{
    public sealed class AuthState
    {
        public bool              IsAuthenticated     { get; private set; }
        public string?           Token               { get; private set; }
        public string?           UserRole            { get; private set; }
        public Guid?             UserId              { get; private set; }
        public string?           FullName            { get; private set; }
        public string?           Email               { get; private set; }
        public List<string>      Permissions         { get; private set; } = new();
        public string            DefaultLandingRoute { get; private set; } = "/dashboard";
        public List<RouteDto>    Routes              { get; private set; } = new();

        public event Action? OnChange;

        public void Login(
            string token,
            Guid userId,
            string role,
            string fullName,
            string email,
            List<string> permissions,
            string defaultLandingRoute,
            List<RouteDto> routes)
        {
            Token               = token;
            UserId              = userId;
            UserRole            = role;
            FullName            = fullName;
            Email               = email;
            Permissions         = permissions         ?? new List<string>();
            DefaultLandingRoute = string.IsNullOrWhiteSpace(defaultLandingRoute)
                                    ? "/dashboard"
                                    : defaultLandingRoute;
            Routes              = routes              ?? new List<RouteDto>();
            IsAuthenticated     = true;
            NotifyStateChanged();
        }

        public bool HasPermission(string permissionCode)
            => Permissions.Contains(permissionCode);

        public void Logout()
        {
            Token               = null;
            UserId              = null;
            UserRole            = null;
            FullName            = null;
            Email               = null;
            Permissions         = new List<string>();
            DefaultLandingRoute = "/dashboard";
            Routes              = new List<RouteDto>();
            IsAuthenticated     = false;
            NotifyStateChanged();
        }

        private void NotifyStateChanged() => OnChange?.Invoke();
    }
}
