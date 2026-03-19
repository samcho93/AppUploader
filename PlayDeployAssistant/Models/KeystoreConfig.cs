namespace PlayDeployAssistant.Models;

public class KeystoreConfig
{
    public string Path { get; set; } = "";
    public string Alias { get; set; } = "";
    public string StorePassword { get; set; } = "";
    public string KeyPassword { get; set; } = "";
}
