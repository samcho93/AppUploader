namespace PlayDeployAssistant.Services.ClaudeApi;

public interface IClaudeApiService
{
    Task<string> SendAsync(
        string systemPrompt,
        string userText,
        List<string>? imagePaths = null,
        CancellationToken ct = default);
}
