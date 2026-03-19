using System.IO;
using Microsoft.Extensions.Logging;
using PlayDeployAssistant.Infrastructure;
using PlayDeployAssistant.Models;

namespace PlayDeployAssistant.Services.Builder;

/// <summary>
/// APK에 V2 서명을 적용하는 서비스.
/// </summary>
public class ApkSignerService
{
    private readonly ProcessRunner _runner;
    private readonly ILogger<ApkSignerService> _logger;

    public ApkSignerService(ProcessRunner runner, ILogger<ApkSignerService> logger)
    {
        _runner = runner;
        _logger = logger;
    }

    public async Task<string> SignApkAsync(
        string apkPath, KeystoreConfig ks, CancellationToken ct = default)
    {
        string apksigner = FindApkSigner();

        string args = $"sign --ks \"{ks.Path}\" --ks-key-alias {ks.Alias} " +
                      $"--ks-pass pass:{ks.StorePassword} " +
                      $"--key-pass pass:{ks.KeyPassword} \"{apkPath}\"";

        int exitCode = await _runner.RunAsync(
            apksigner, args,
            Path.GetDirectoryName(apkPath)!,
            onError: line => _logger.LogWarning("{Error}", line),
            ct: ct);

        if (exitCode != 0)
            throw new InvalidOperationException($"APK 서명 실패 (exit {exitCode})");

        return apkPath;
    }

    private static string FindApkSigner()
    {
        string androidHome = Environment.GetEnvironmentVariable("ANDROID_HOME")
            ?? throw new InvalidOperationException("ANDROID_HOME 환경변수가 설정되지 않았습니다.");

        string buildToolsDir = Path.Combine(androidHome, "build-tools");
        if (!Directory.Exists(buildToolsDir))
            throw new DirectoryNotFoundException($"build-tools 디렉터리를 찾을 수 없습니다: {buildToolsDir}");

        string? latestVersion = Directory.GetDirectories(buildToolsDir)
            .OrderByDescending(d => d)
            .FirstOrDefault();

        if (latestVersion == null)
            throw new InvalidOperationException("설치된 Android Build Tools를 찾을 수 없습니다.");

        string apksigner = Path.Combine(latestVersion, "apksigner.bat");
        if (!File.Exists(apksigner))
            apksigner = Path.Combine(latestVersion, "apksigner");

        return apksigner;
    }
}
