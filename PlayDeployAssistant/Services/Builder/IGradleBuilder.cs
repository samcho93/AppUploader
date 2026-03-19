using PlayDeployAssistant.Models;

namespace PlayDeployAssistant.Services.Builder;

public interface IGradleBuilder
{
    Task<BuildResult> BuildAsync(
        string projectPath,
        BuildConfig config,
        IProgress<string> progress,
        CancellationToken ct = default);
}
