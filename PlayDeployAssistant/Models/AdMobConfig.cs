namespace PlayDeployAssistant.Models;

public class AdMobConfig
{
    public string AppId { get; set; } = "";
    public bool TestMode { get; set; } = true;
    public List<AdUnit> AdUnits { get; set; } = [];
}

public class AdUnit
{
    public string Type { get; set; } = "banner";
    public string UnitId { get; set; } = "";
}
