using PlayDeployAssistant.Models;

namespace PlayDeployAssistant.Services.PlayStore;

public interface IPlayStoreService
{
    Task UploadReleaseAsync(
        string apkPath, StoreListing listing, List<string> screenshotPaths,
        string track = "internal", string language = "ko-KR",
        IProgress<string>? progress = null, CancellationToken ct = default);
}
