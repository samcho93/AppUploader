using PlayDeployAssistant.Models;

namespace PlayDeployAssistant.Services.AdMob;

public interface IAdMobService
{
    Task InjectAsync(string projectPath, AdMobConfig config, CancellationToken ct = default);
    string GetKotlinSnippet(string adType, string unitId);
}
