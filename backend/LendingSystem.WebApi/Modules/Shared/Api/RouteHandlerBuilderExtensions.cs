using LendingSystem.Infrastructure.Security;
using Microsoft.AspNetCore.Builder;

namespace Microsoft.AspNetCore.Builder
{
    public static class RouteHandlerBuilderExtensions
    {
        public static RouteHandlerBuilder RequirePermission(this RouteHandlerBuilder builder, string permission)
        {
            return builder.RequireAuthorization(policy => policy.AddRequirements(new PermissionRequirement(permission)));
        }
    }
}