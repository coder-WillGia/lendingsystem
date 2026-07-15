using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using LendingSystem.WebApi.Modules.Auth.Api;
using LendingSystem.WebApi.Modules.Customers.Api;
using LendingSystem.WebApi.Modules.Loans.Api;
using LendingSystem.WebApi.Modules.Payments.Api;
using LendingSystem.WebApi.Modules.Users.Api;
using LendingSystem.WebApi.Modules.CollectorAppCredentials.Api;
using LendingSystem.WebApi.Modules.Collectors.Api;
using LendingSystem.WebApi.Modules.LauncherSecrets.Api;
using LendingSystem.WebApi.Modules.ApkBuilds.Api;
using LendingSystem.WebApi.Modules.Geocoding.Api;
using LendingSystem.WebApi.Modules.Dashboard.Api;
using LendingSystem.WebApi.Modules.CashBox.Api;

namespace LendingSystem.WebApi.Modules.Shared.Api
{
    public static class EndpointExtensions
    {
        public static IEndpointRouteBuilder MapEndpoints(this IEndpointRouteBuilder app)
        {
            app.MapAuthModuleEndpoints();
            app.MapCustomersModuleEndpoints();
            app.MapLoansModuleEndpoints();
            app.MapPaymentsModuleEndpoints();
            app.MapUsersModuleEndpoints();
            app.MapCollectorAppCredentialsEndpoints();
            app.MapCollectorsEndpoints();
            app.MapLauncherSecretsEndpoints();
            app.MapApkBuildsEndpoints();
            app.MapGeocodingModuleEndpoints();
            app.MapDashboardModuleEndpoints();
            app.MapCashBoxModuleEndpoints();

            return app;
        }

        private static IEndpointRouteBuilder MapCollectorAppCredentialsEndpoints(this IEndpointRouteBuilder app)
        {
            new GenerateCollectorAppCredentialEndpoint().MapEndpoint(app);
            new LoginApkEndpoint().MapEndpoint(app);
            new RevokeCollectorAppCredentialEndpoint().MapEndpoint(app);
            new RestoreCollectorAppCredentialEndpoint().MapEndpoint(app);
            return app;
        }

        private static IEndpointRouteBuilder MapCollectorsEndpoints(this IEndpointRouteBuilder app)
        {
            new CreateCollectorEndpoint().MapEndpoint(app);
            new GetCollectorsEndpoint().MapEndpoint(app);
            new GetCollectorDetailEndpoint().MapEndpoint(app);
            new UpdateCollectorEndpoint().MapEndpoint(app);
            new DeleteCollectorEndpoint().MapEndpoint(app);
            return app;
        }

        private static IEndpointRouteBuilder MapLauncherSecretsEndpoints(this IEndpointRouteBuilder app)
        {
            new GetLauncherSecretEndpoint().MapEndpoint(app);
            new UpsertLauncherSecretEndpoint().MapEndpoint(app);
            new VerifyLauncherSecretEndpoint().MapEndpoint(app);
            return app;
        }

        private static IEndpointRouteBuilder MapApkBuildsEndpoints(this IEndpointRouteBuilder app)
        {
            new RequestApkBuildEndpoint().MapEndpoint(app);
            new CompleteApkBuildWebhookEndpoint().MapEndpoint(app);
            new DownloadApkEndpoint().MapEndpoint(app);
            new GetActiveApkEndpoint().MapEndpoint(app);
            new GetApkBuildHistoryEndpoint().MapEndpoint(app);
            return app;
        }
    }
}

