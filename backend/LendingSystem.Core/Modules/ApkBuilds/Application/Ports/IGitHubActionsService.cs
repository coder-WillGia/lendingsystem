using System.Threading;
using System.Threading.Tasks;

namespace LendingSystem.Core.Modules.ApkBuilds.Application.Ports
{
    public interface IGitHubActionsService
    {
        Task<bool> TriggerWorkflowAsync(
            string collectorId,
            string credential,
            string apiUrl,
            string appVersion,
            string buildNumber,
            CancellationToken ct
        );
    }
}
