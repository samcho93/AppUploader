using System.IO;
using PlayDeployAssistant.Infrastructure;

namespace PlayDeployAssistant.Services.Capture;

/// <summary>
/// ADB를 사용해 연결된 Android 디바이스/에뮬레이터를 제어하는 서비스.
/// </summary>
public class AdbService : IAdbService
{
    private readonly ProcessRunner _runner;

    public AdbService(ProcessRunner runner)
    {
        _runner = runner;
    }

    private static string AdbPath
    {
        get
        {
            string androidHome = Environment.GetEnvironmentVariable("ANDROID_HOME")
                ?? Environment.GetEnvironmentVariable("ANDROID_SDK_ROOT")
                ?? "";
            return Path.Combine(androidHome, "platform-tools", "adb.exe");
        }
    }

    public async Task<List<string>> GetDevicesAsync(CancellationToken ct = default)
    {
        var lines = new List<string>();
        await _runner.RunAsync(AdbPath, "devices", ".", onOutput: lines.Add, ct: ct);
        return lines
            .Skip(1)
            .Where(l => l.Contains("\tdevice"))
            .Select(l => l.Split('\t')[0].Trim())
            .ToList();
    }

    public Task InstallApkAsync(string apkPath, string? serial = null, CancellationToken ct = default)
    {
        string serialFlag = serial != null ? $"-s {serial} " : "";
        return _runner.RunAsync(AdbPath, $"{serialFlag}install -r \"{apkPath}\"", ".", ct: ct);
    }

    public Task LaunchAppAsync(string packageName, string activityName,
        string? serial = null, CancellationToken ct = default)
    {
        string serialFlag = serial != null ? $"-s {serial} " : "";
        return _runner.RunAsync(AdbPath,
            $"{serialFlag}shell am start -n {packageName}/{activityName}", ".", ct: ct);
    }

    public async Task<string> CaptureOnceAsync(
        string outputDir, int index, string? serial = null, CancellationToken ct = default)
    {
        Directory.CreateDirectory(outputDir);
        string serialFlag = serial != null ? $"-s {serial} " : "";
        string devicePath = $"/sdcard/ss_{index:D2}.png";
        string localPath = Path.Combine(outputDir, $"screenshot_{index:D2}.png");

        await _runner.RunAsync(AdbPath,
            $"{serialFlag}shell screencap -p {devicePath}", ".", ct: ct);

        await _runner.RunAsync(AdbPath,
            $"{serialFlag}pull {devicePath} \"{localPath}\"", ".", ct: ct);

        return localPath;
    }

    public static readonly Dictionary<string, (int w, int h)> PlayStoreSizes = new()
    {
        ["phone_portrait"] = (1080, 1920),
        ["phone_landscape"] = (1920, 1080),
        ["tablet_7_portrait"] = (1200, 1920),
        ["tablet_10_landscape"] = (1920, 1200),
    };
}
