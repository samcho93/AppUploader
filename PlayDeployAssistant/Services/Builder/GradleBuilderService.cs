using System.IO;
using System.Runtime.InteropServices;
using Microsoft.Extensions.Logging;
using PlayDeployAssistant.Infrastructure;
using PlayDeployAssistant.Models;

namespace PlayDeployAssistant.Services.Builder;

/// <summary>
/// Android 프로젝트를 Gradle로 빌드하고 APK/AAB를 생성하는 서비스.
/// </summary>
public class GradleBuilderService : IGradleBuilder
{
    private readonly ProcessRunner _runner;
    private readonly ILogger<GradleBuilderService> _logger;

    public GradleBuilderService(ProcessRunner runner, ILogger<GradleBuilderService> logger)
    {
        _runner = runner;
        _logger = logger;
    }

    public async Task<BuildResult> BuildAsync(
        string projectPath,
        BuildConfig config,
        IProgress<string> progress,
        CancellationToken ct = default)
    {
        string gradlew = RuntimeInformation.IsOSPlatform(OSPlatform.Windows)
            ? Path.Combine(projectPath, "gradlew.bat")
            : Path.Combine(projectPath, "gradlew");

        if (!File.Exists(gradlew))
            return BuildResult.Failed($"Gradle 래퍼를 찾을 수 없습니다: {gradlew}");

        progress.Report($"빌드 시작: {config.GradleTask}");

        int exitCode = await _runner.RunAsync(
            gradlew, config.GradleTask,
            workingDir: projectPath,
            onOutput: line => progress.Report(line),
            onError: line => _logger.LogWarning("{Error}", line),
            ct: ct);

        if (exitCode != 0)
            return BuildResult.Failed($"Gradle 빌드 실패 (exit {exitCode})");

        string? apkPath = FindBuildOutput(projectPath, config.GradleTask);
        if (apkPath == null)
            return BuildResult.Failed("빌드 결과물을 찾을 수 없습니다.");

        progress.Report($"빌드 완료: {apkPath}");
        return BuildResult.Success(apkPath);
    }

    private static string? FindBuildOutput(string projectPath, string gradleTask)
    {
        string outputDir = gradleTask.Contains("bundle", StringComparison.OrdinalIgnoreCase)
            ? Path.Combine(projectPath, "app", "build", "outputs", "bundle", "release")
            : Path.Combine(projectPath, "app", "build", "outputs", "apk", "release");

        if (!Directory.Exists(outputDir))
            return null;

        string ext = gradleTask.Contains("bundle", StringComparison.OrdinalIgnoreCase)
            ? "*.aab" : "*.apk";

        return Directory.GetFiles(outputDir, ext)
            .OrderByDescending(File.GetLastWriteTime)
            .FirstOrDefault();
    }
}
