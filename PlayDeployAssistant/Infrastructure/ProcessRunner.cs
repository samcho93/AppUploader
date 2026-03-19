using System.Diagnostics;

namespace PlayDeployAssistant.Infrastructure;

/// <summary>
/// Gradle, ADB, apksigner 등 외부 프로세스를 비동기로 실행하고
/// stdout/stderr 스트림을 실시간 콜백으로 반환하는 공통 유틸.
/// </summary>
public sealed class ProcessRunner
{
    public async Task<int> RunAsync(
        string fileName,
        string arguments,
        string workingDir,
        Action<string>? onOutput = null,
        Action<string>? onError = null,
        CancellationToken ct = default)
    {
        var psi = new ProcessStartInfo
        {
            FileName = fileName,
            Arguments = arguments,
            WorkingDirectory = workingDir,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
        };

        using var process = new Process { StartInfo = psi };
        var tcsExit = new TaskCompletionSource<int>();

        process.OutputDataReceived += (_, e) => { if (e.Data != null) onOutput?.Invoke(e.Data); };
        process.ErrorDataReceived += (_, e) => { if (e.Data != null) onError?.Invoke(e.Data); };

        process.Start();
        process.BeginOutputReadLine();
        process.BeginErrorReadLine();

        await process.WaitForExitAsync(ct);
        return process.ExitCode;
    }

    public async Task<string> RunAndCaptureAsync(
        string fileName,
        string arguments,
        string workingDir,
        CancellationToken ct = default)
    {
        var output = new List<string>();
        await RunAsync(fileName, arguments, workingDir, onOutput: output.Add, ct: ct);
        return string.Join(Environment.NewLine, output);
    }
}
