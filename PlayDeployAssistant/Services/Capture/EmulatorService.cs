using System.IO;
using PlayDeployAssistant.Infrastructure;

namespace PlayDeployAssistant.Services.Capture;

/// <summary>
/// Android 에뮬레이터 제어 서비스.
/// </summary>
public class EmulatorService
{
    private readonly ProcessRunner _runner;

    public EmulatorService(ProcessRunner runner)
    {
        _runner = runner;
    }

    private static string EmulatorPath
    {
        get
        {
            string androidHome = Environment.GetEnvironmentVariable("ANDROID_HOME") ?? "";
            return Path.Combine(androidHome, "emulator", "emulator.exe");
        }
    }

    public async Task<List<string>> ListAvdsAsync(CancellationToken ct = default)
    {
        var lines = new List<string>();
        await _runner.RunAsync(EmulatorPath, "-list-avds", ".", onOutput: lines.Add, ct: ct);
        return lines.Where(l => !string.IsNullOrWhiteSpace(l)).ToList();
    }

    public Task LaunchAvdAsync(string avdName, CancellationToken ct = default)
    {
        return _runner.RunAsync(EmulatorPath, $"-avd {avdName} -no-snapshot-load", ".", ct: ct);
    }
}
