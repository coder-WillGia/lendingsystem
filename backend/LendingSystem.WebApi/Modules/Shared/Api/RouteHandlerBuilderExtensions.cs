using System.Linq;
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

        public static RouteHandlerBuilder RequireAnyPermission(this RouteHandlerBuilder builder, params string[] permissions)
        {
            return builder.RequireAuthorization(policy => policy.RequireAssertion(context =>
            {
                var userPermissions = context.User.FindAll("permissions").Select(c => c.Value);
                return permissions.Any(p => userPermissions.Contains(p));
            }));
        }
    }
}