namespace PlayDeployAssistant.Models;

public class AppSettings
{
    public string OutputBaseDir { get; set; } = "";
    public string Language { get; set; } = "ko";
    public BuildSettings Build { get; set; } = new();
    public CaptureSettings Capture { get; set; } = new();
    public ClaudeApiSettings ClaudeApi { get; set; } = new();
    public AdMobSettings AdMob { get; set; } = new();
    public PlayStoreSettings PlayStore { get; set; } = new();
}

public class BuildSettings
{
    public string GradleTaskRelease { get; set; } = "assembleRelease";
    public string KeystorePath { get; set; } = "";
    public string KeyAlias { get; set; } = "";
    public string OutputDir { get; set; } = "";
}

public class CaptureSettings
{
    public string DeviceSerial { get; set; } = "";
    public int ScreenshotCount { get; set; } = 8;
    public List<string> Formats { get; set; } = ["phone_portrait", "tablet_landscape"];
}

public class ClaudeApiSettings
{
    public string ApiKey { get; set; } = "";
    public string Model { get; set; } = "claude-opus-4-5-20251101";
    public int MaxTokens { get; set; } = 4096;
    public string DescriptionLanguage { get; set; } = "ko";
}

public class AdMobSettings
{
    public string AppId { get; set; } = "";
    public bool TestMode { get; set; } = true;
    public List<AdUnitConfig> AdUnits { get; set; } = [];
}

public class AdUnitConfig
{
    public string Type { get; set; } = "";
    public string UnitId { get; set; } = "";
}

public class PlayStoreSettings
{
    public string ServiceAccountJsonPath { get; set; } = "";
    public string PackageName { get; set; } = "";
    public string DefaultTrack { get; set; } = "internal";
}
