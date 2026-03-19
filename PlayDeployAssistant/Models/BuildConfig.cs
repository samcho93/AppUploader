namespace PlayDeployAssistant.Models;

public class BuildConfig
{
    public string GradleTask { get; set; } = "assembleRelease";
    public string? OutputDir { get; set; }
}

public class BuildResult
{
    public bool IsSuccess { get; set; }
    public string? ApkPath { get; set; }
    public string? ErrorMessage { get; set; }

    public static BuildResult Success(string? apkPath) => new()
    {
        IsSuccess = true,
        ApkPath = apkPath
    };

    public static BuildResult Failed(string error) => new()
    {
        IsSuccess = false,
        ErrorMessage = error
    };
}
