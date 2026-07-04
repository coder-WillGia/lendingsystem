using Microsoft.AspNetCore.Routing;

namespace LendingSystem.WebApi.Modules.Shared.Api
{
    public interface IEndpoint
    {
        void MapEndpoint(IEndpointRouteBuilder app);
    }
}