using MediatR;

namespace LendingSystem.Core.Modules.CollectorAppCredentials.Application.UseCases.LoginApk
{
    public sealed record LoginApkCommand(
        string Credential,
        string? DeviceId,
        string? DeviceName
    ) : IRequest<Result<LoginApkResult>>;
}
