using System;
using System.Collections.Generic;

namespace LendingSystem.Frontend.Models.Responses
{
    public sealed class RouteDto
    {
        public string Path      { get; set; } = string.Empty;
        public string Name      { get; set; } = string.Empty;
        public bool   IsLanding { get; set; }
    }

    public sealed class LoginResponse
    {
        public string        Token                { get; set; } = string.Empty;
        public string        FullName             { get; set; } = string.Empty;
        public string        Email                { get; set; } = string.Empty;
        public Guid          UserId               { get; set; }
        public Guid?         TenantId             { get; set; }
        public string        Role                 { get; set; } = string.Empty;
        public List<string>  Permissions          { get; set; } = new();
        public string        DefaultLandingRoute  { get; set; } = "/dashboard";
        public List<RouteDto> Routes              { get; set; } = new();
        public DateTime      ExpiresAt            { get; set; }
    }
}
