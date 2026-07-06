using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.CollectorAppCredentials.Application.UseCases;
using LendingSystem.Core.Modules.CollectorAppCredentials.Application.UseCases.LoginApk;

namespace LendingSystem.Core.Modules.CollectorAppCredentials.Application.Services
{
    public interface ILoginApkService
    {
        Task<Result<LoginApkResult>> LoginApkAsync(
            LoginApkCommand command,
            CancellationToken ct
        );
    }
}
