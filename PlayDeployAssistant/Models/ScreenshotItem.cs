namespace PlayDeployAssistant.Models;

public record ScreenshotItem(int Index, string FilePath)
{
    public string FileName => System.IO.Path.GetFileName(FilePath);
}
