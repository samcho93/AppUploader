namespace PlayDeployAssistant.Models;

public class AppProject
{
    public string Name { get; set; } = "";
    public string PackageName { get; set; } = "";
    public string ProjectPath { get; set; } = "";
    public string? ActivityName { get; set; }
    public string? VersionName { get; set; }
    public int? VersionCode { get; set; }
}
