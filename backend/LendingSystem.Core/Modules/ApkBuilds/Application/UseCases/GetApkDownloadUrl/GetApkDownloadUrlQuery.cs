using System;
using MediatR;

namespace LendingSystem.Core.Modules.ApkBuilds.Application.UseCases.GetApkDownloadUrl
{
    public sealed record GetApkDownloadUrlQuery(
        Guid BuildId
    ) : IRequest<Result<string>>;
}
