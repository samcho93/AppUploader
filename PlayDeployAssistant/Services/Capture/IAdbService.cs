namespace PlayDeployAssistant.Services.Capture;

public interface IAdbService
{
    Task<List<string>> GetDevicesAsync(CancellationToken ct = default);
    Task InstallApkAsync(string apkPath, string? serial = null, CancellationToken ct = default);
    Task LaunchAppAsync(string packageName, string activityName, string? serial = null, CancellationToken ct = default);
    Task<string> CaptureOnceAsync(string outputDir, int index, string? serial = null, CancellationToken ct = default);
}
