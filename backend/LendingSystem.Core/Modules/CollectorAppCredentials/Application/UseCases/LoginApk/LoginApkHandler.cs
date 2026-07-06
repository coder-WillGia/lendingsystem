using System.Threading;
using System.Threading.Tasks;
using MediatR;
using LendingSystem.Core.Modules.CollectorAppCredentials.Application.Services;

namespace LendingSystem.Core.Modules.CollectorAppCredentials.Application.UseCases.LoginApk
{
    public sealed class LoginApkHandler : IRequestHandler<LoginApkCommand, Result<LoginApkResult>>
    {
        private readonly ILoginApkService _loginApkService;

        public LoginApkHandler(ILoginApkService loginApkService)
        {
            _loginApkService = loginApkService;
        }

        public async Task<Result<LoginApkResult>> Handle(LoginApkCommand request, CancellationToken cancellationToken)
        {
            return await _loginApkService.LoginApkAsync(request, cancellationToken);
        }
    }
}
